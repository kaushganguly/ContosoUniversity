using System;
using MSMQ.Messaging;
using System.Threading;
using ContosoUniversity.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    // NOTE: System.Messaging (MSMQ) is only available on Windows, via the Microsoft.Windows.Compatibility package.
    // Migrating this queue to Azure Service Bus is a recommended future improvement to make the
    // application cross-platform.
    public class NotificationService : IDisposable
    {
        private readonly string _queuePath;
        private readonly Lazy<MessageQueue> _lazyQueue;

        public NotificationService(IConfiguration configuration)
        {
            // Get queue path from configuration or use default
            _queuePath = configuration["NotificationQueuePath"] ?? @".\Private$\ContosoUniversityNotifications";

            // The queue is created/opened on first use so the application can still start where MSMQ is unavailable
            _lazyQueue = new Lazy<MessageQueue>(CreateQueue, LazyThreadSafetyMode.PublicationOnly);
        }

        private MessageQueue _queue => _lazyQueue.Value;

        private MessageQueue CreateQueue()
        {
            MessageQueue queue;

            // Ensure the queue exists
            if (!MessageQueue.Exists(_queuePath))
            {
                queue = MessageQueue.Create(_queuePath);
                queue.SetPermissions("Everyone", MessageQueueAccessRights.FullControl);
            }
            else
            {
                queue = new MessageQueue(_queuePath);
            }

            // Configure queue formatter
            queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(string) });
            return queue;
        }

        public void SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            SendNotification(entityType, entityId, null, operation, userName);
        }

        public void SendNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
        {
            try
            {
                var notification = new Notification
                {
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                var jsonMessage = JsonConvert.SerializeObject(notification);
                var message = new Message(jsonMessage)
                {
                    Label = $"{entityType} {operation}",
                    Priority = MessagePriority.Normal
                };

                _queue.Send(message);
            }
            catch (Exception ex)
            {
                // Log error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        public Notification ReceiveNotification()
        {
            try
            {
                var message = _queue.Receive(TimeSpan.FromSeconds(1));
                var jsonContent = message.Body.ToString();
                return JsonConvert.DeserializeObject<Notification>(jsonContent);
            }
            catch (MessageQueueException ex) when (ex.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
            {
                // No messages available
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to receive notification: {ex.Message}");
                return null;
            }
        }

        public void MarkAsRead(int notificationId)
        {
            // In a real implementation, you might want to store notifications in database as well
            // for persistence and tracking read status
        }

        private string GenerateMessage(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName) 
                ? $"{entityType} '{entityDisplayName}'" 
                : $"{entityType} (ID: {entityId})";

            switch (operation)
            {
                case EntityOperation.CREATE:
                    return $"New {displayText} has been created";
                case EntityOperation.UPDATE:
                    return $"{displayText} has been updated";
                case EntityOperation.DELETE:
                    return $"{displayText} has been deleted";
                default:
                    return $"{displayText} operation: {operation}";
            }
        }

        public void Dispose()
        {
            if (_lazyQueue.IsValueCreated)
            {
                _lazyQueue.Value.Dispose();
            }
        }
    }
}

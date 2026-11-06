using System;
using Microsoft.Extensions.Options;
using MSMQ.Messaging;
using ContosoUniversity.Models;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    public class NotificationService : IDisposable
    {
        private readonly string _queuePath;
        private readonly MessageQueue? _queue;

        public NotificationService(IOptions<NotificationQueueOptions> options)
        {
            // Get queue path from configuration (appsettings.json) or use default
            _queuePath = options.Value.QueuePath;

            try
            {
                // Ensure the queue exists
                if (!MessageQueue.Exists(_queuePath))
                {
                    _queue = MessageQueue.Create(_queuePath);
                    _queue.SetPermissions("Everyone", MessageQueueAccessRights.FullControl);
                }
                else
                {
                    _queue = new MessageQueue(_queuePath);
                }

                // Configure queue formatter
                _queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(string) });
            }
            catch (Exception ex)
            {
                // MSMQ is a Windows-only OS feature. On platforms where it isn't available
                // (e.g. Linux), queue initialization fails; notifications become a no-op
                // rather than crashing the application.
                _queue = null;
                System.Diagnostics.Debug.WriteLine($"Notification queue unavailable: {ex.Message}");
            }
        }

        public void SendNotification(string entityType, string entityId, EntityOperation operation, string? userName = null)
        {
            SendNotification(entityType, entityId, null, operation, userName);
        }

        public void SendNotification(string entityType, string entityId, string? entityDisplayName, EntityOperation operation, string? userName = null)
        {
            if (_queue == null)
            {
                return;
            }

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

        public Notification? ReceiveNotification()
        {
            if (_queue == null)
            {
                return null;
            }

            try
            {
                var message = _queue.Receive(TimeSpan.FromSeconds(1));
                var jsonContent = message.Body?.ToString();
                return jsonContent == null ? null : JsonConvert.DeserializeObject<Notification>(jsonContent);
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

        private static string GenerateMessage(string entityType, string entityId, string? entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName)
                ? $"{entityType} '{entityDisplayName}'"
                : $"{entityType} (ID: {entityId})";

            return operation switch
            {
                EntityOperation.CREATE => $"New {displayText} has been created",
                EntityOperation.UPDATE => $"{displayText} has been updated",
                EntityOperation.DELETE => $"{displayText} has been deleted",
                _ => $"{displayText} operation: {operation}",
            };
        }

        public void Dispose()
        {
            _queue?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}

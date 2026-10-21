using System;
using MSMQ.Messaging;
using ContosoUniversity.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Sends/receives entity-change notifications via MSMQ (now backed by the MSMQ.Messaging NuGet
    /// package instead of the Windows-only System.Messaging assembly - see
    /// assessment.md / migrating-to-msmq-messaging skill for the migration rationale).
    ///
    /// MSMQ itself is still a Windows-only runtime dependency. This service is registered as a
    /// DI Singleton (one queue connection for the app's lifetime, replacing the previous
    /// per-controller-instantiation pattern) and defensively guards all queue access so that the
    /// application can still start and serve requests on hosts where MSMQ is not installed/available
    /// (e.g. Linux, or Windows hosts without the MSMQ feature) - notifications are simply dropped in
    /// that case rather than crashing the app.
    /// </summary>
    public class NotificationService : IDisposable
    {
        private readonly string _queuePath;
        private readonly MessageQueue _queue;

        public NotificationService(IOptions<MessageQueueOptions> options)
        {
            _queuePath = options?.Value?.QueuePath ?? @".\Private$\ContosoUniversityNotifications";

            try
            {
                if (!MessageQueue.Exists(_queuePath))
                {
                    _queue = MessageQueue.Create(_queuePath);
                    _queue.SetPermissions("Everyone", MessageQueueAccessRights.FullControl);
                }
                else
                {
                    _queue = new MessageQueue(_queuePath);
                }

                _queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(string) });
            }
            catch (Exception ex)
            {
                // MSMQ is unavailable on this host (e.g. non-Windows, or MSMQ feature not installed).
                // Leave _queue null; all public members below no-op gracefully in that case.
                _queue = null;
                System.Diagnostics.Debug.WriteLine($"MSMQ queue unavailable, notifications disabled: {ex.Message}");
            }
        }

        public void SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            SendNotification(entityType, entityId, null, operation, userName);
        }

        public void SendNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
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

        public Notification ReceiveNotification()
        {
            if (_queue == null)
            {
                return null;
            }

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
            _queue?.Dispose();
        }
    }
}

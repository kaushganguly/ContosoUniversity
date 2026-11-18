using System;
using ContosoUniversity.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using MSMQ.Messaging;

namespace ContosoUniversity.Services
{
    public class NotificationQueueOptions
    {
        public string Path { get; set; } = @".\Private$\ContosoUniversityNotifications";
    }

    public class NotificationService : IDisposable
    {
        private readonly string _queuePath;
        private readonly ILogger<NotificationService> _logger;
        private MessageQueue? _queue;

        public NotificationService(IOptions<NotificationQueueOptions> options, ILogger<NotificationService> logger)
        {
            _logger = logger;
            _queuePath = options.Value.Path;

            // MSMQ is a Windows-only OS feature. On platforms where it is unavailable
            // (e.g. Linux containers/CI), degrade gracefully instead of failing startup.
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
                _queue = null;
                _logger.LogWarning(ex, "MSMQ is unavailable; notifications will be disabled.");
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
                _logger.LogWarning(ex, "Failed to send notification.");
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
                var jsonContent = message.Body.ToString();
                return JsonConvert.DeserializeObject<Notification>(jsonContent ?? string.Empty);
            }
            catch (MessageQueueException ex) when (ex.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
            {
                // No messages available
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to receive notification.");
                return null;
            }
        }

        public void MarkAsRead(int notificationId)
        {
            // In a real implementation, you might want to store notifications in database as well
            // for persistence and tracking read status
        }

        private string GenerateMessage(string entityType, string entityId, string? entityDisplayName, EntityOperation operation)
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
            GC.SuppressFinalize(this);
        }
    }
}

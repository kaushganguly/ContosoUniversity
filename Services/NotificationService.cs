using System;
using System.Collections.Concurrent;
using ContosoUniversity.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    // NOTE: The original implementation used Windows-only MSMQ (System.Messaging) to deliver
    // entity-change notifications via a "Private$\..." queue. System.Messaging has no .NET
    // (Core/5+) equivalent and is not available on .NET 10 or on non-Windows hosts, so a full
    // MSMQ -> ASP.NET Core migration is out of scope for this in-place web framework upgrade
    // (see .github/skills/migrate-msmq-to-azure-service-bus for a follow-up migration path,
    // e.g. to Azure Service Bus).
    //
    // To keep the public surface area and behavior of the notification feature working end to
    // end (NotificationsController polls this service), MSMQ has been replaced here with a
    // simple in-process, in-memory queue plus structured logging. This preserves compile-time
    // compatibility and runtime behavior for a single-instance deployment, but it is NOT durable
    // across process restarts and does NOT work across multiple server instances. Replace this
    // stub with a real message broker (e.g. Azure Service Bus) before using this in production.
    public class NotificationService
    {
        private readonly string _queuePath;
        private readonly ILogger<NotificationService> _logger;
        private readonly ConcurrentQueue<Notification> _queue = new ConcurrentQueue<Notification>();

        public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
        {
            _logger = logger;

            // Retained for informational/logging purposes only; no real MSMQ queue is created.
            _queuePath = configuration["NotificationQueuePath"] ?? @".\Private$\ContosoUniversityNotifications";

            _logger.LogInformation(
                "NotificationService started using an in-memory stub (MSMQ is unavailable on .NET 10). " +
                "Configured (unused) queue path: {QueuePath}", _queuePath);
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

                // Serialized with Newtonsoft.Json to mirror the original wire format; the value is
                // only used for logging here since there is no real queue transport anymore.
                var jsonMessage = JsonConvert.SerializeObject(notification);
                _logger.LogDebug("Notification enqueued: {JsonMessage}", jsonMessage);

                _queue.Enqueue(notification);
            }
            catch (Exception ex)
            {
                // Log error but don't break the main operation
                _logger.LogError(ex, "Failed to send notification: {Message}", ex.Message);
            }
        }

        public Notification ReceiveNotification()
        {
            try
            {
                return _queue.TryDequeue(out var notification) ? notification : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to receive notification: {Message}", ex.Message);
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
            // No unmanaged resources to release in the in-memory stub implementation.
        }
    }
}

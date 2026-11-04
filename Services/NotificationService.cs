using System;
using System.Collections.Concurrent;
using ContosoUniversity.Models;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// In-process notification queue.
    ///
    /// MIGRATION NOTE: The original implementation used MSMQ (System.Messaging), which is a
    /// Windows-only technology with no .NET Core/.NET equivalent and no supported NuGet package.
    /// Since this upgrade targets a cross-platform .NET 10 runtime, MSMQ was replaced with an
    /// in-memory, thread-safe queue (ConcurrentQueue&lt;T&gt;) that preserves the exact public API
    /// surface (SendNotification/ReceiveNotification/MarkAsRead) used by BaseController and
    /// NotificationsController. This is a pragmatic, same-process substitute: it keeps the
    /// existing notification behavior (same-process producer/consumer, no persistence across app
    /// restarts) without requiring an external message broker. If durable/distributed delivery is
    /// required in the future, replace this with a real broker (e.g. Azure Service Bus, RabbitMQ).
    /// </summary>
    public class NotificationService : IDisposable
    {
        private readonly ConcurrentQueue<Notification> _queue = new ConcurrentQueue<Notification>();
        private int _nextId = 1;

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
                    Id = System.Threading.Interlocked.Increment(ref _nextId),
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                _queue.Enqueue(notification);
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
                return _queue.TryDequeue(out var notification) ? notification : null;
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
            // Nothing to dispose - in-memory queue has no unmanaged resources.
        }
    }
}

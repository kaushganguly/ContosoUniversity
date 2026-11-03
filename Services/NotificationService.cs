using System;
using System.Collections.Concurrent;
using ContosoUniversity.Models;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Delivers entity-change notifications to subscribers (e.g. the admin dashboard).
    /// </summary>
    /// <remarks>
    /// The original implementation used MSMQ (<c>System.Messaging</c>) as the transport.
    /// <c>System.Messaging</c> is a Windows-only API with no .NET (Core) equivalent, so as part
    /// of the migration to net10.0 (which must build and run cross-platform) the transport was
    /// replaced with an in-process, thread-safe <see cref="ConcurrentQueue{T}"/>. The public
    /// surface (<see cref="SendNotification(string, string, EntityOperation, string)"/>,
    /// <see cref="ReceiveNotification"/>, <see cref="MarkAsRead"/>, <see cref="Dispose"/>) is
    /// unchanged, so callers (controllers, views) require no further changes.
    /// Registered as a singleton in <c>Program.cs</c> so the queue is shared across requests,
    /// matching the original MSMQ queue's process-wide visibility.
    /// </remarks>
    public class NotificationService : IDisposable
    {
        private readonly ConcurrentQueue<string> _queue = new ConcurrentQueue<string>();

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
                _queue.Enqueue(jsonMessage);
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
                if (_queue.TryDequeue(out var jsonContent))
                {
                    return JsonConvert.DeserializeObject<Notification>(jsonContent);
                }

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
            // ConcurrentQueue requires no disposal; kept for API compatibility with callers
            // that still call notificationService.Dispose().
        }
    }
}

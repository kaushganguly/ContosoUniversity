using System;
using System.Collections.Concurrent;
using ContosoUniversity.Models;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Delivers entity-change notifications to the admin notification dashboard.
    /// </summary>
    /// <remarks>
    /// The original implementation used MSMQ (<c>System.Messaging</c>) as the
    /// underlying transport. MSMQ is a Windows-only technology with no supported
    /// package for modern, cross-platform .NET, so as part of the ASP.NET Core
    /// migration this was replaced with an in-process <see cref="ConcurrentQueue{T}"/>.
    /// The public API (<see cref="SendNotification"/>/<see cref="ReceiveNotification"/>/
    /// <see cref="MarkAsRead"/>) is preserved so callers (<c>BaseController</c>,
    /// <c>NotificationsController</c>) did not need to change. This service is
    /// registered as a singleton in <c>Program.cs</c> so the queue persists across
    /// requests for the lifetime of the application. Unlike MSMQ, notifications are
    /// not persisted across application restarts and are not shared across multiple
    /// instances of the app — acceptable for this admin-dashboard use case, but worth
    /// revisiting if durable or multi-instance delivery is required later.
    /// </remarks>
    public class NotificationService : IDisposable
    {
        private readonly ConcurrentQueue<string> _queue = new();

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
            // No unmanaged resources to release with the in-memory queue.
            GC.SuppressFinalize(this);
        }
    }
}

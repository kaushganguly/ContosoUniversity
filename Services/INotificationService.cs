using ContosoUniversity.Models;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Cross-platform, in-process notification queue. Replaces the legacy MSMQ
    /// (System.Messaging) implementation, which was Windows-only and has no
    /// equivalent on .NET 10 / Linux.
    /// </summary>
    public interface INotificationService
    {
        void SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null);

        void SendNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null);

        Notification ReceiveNotification();

        void MarkAsRead(int notificationId);
    }
}

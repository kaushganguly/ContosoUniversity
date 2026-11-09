namespace ContosoUniversity.Services
{
    /// <summary>
    /// Options bound from the "MessageQueue" section of appsettings.json, replacing the old
    /// Web.config appSettings key "NotificationQueuePath".
    /// </summary>
    public class MessageQueueOptions
    {
        public string QueuePath { get; set; } = @".\Private$\ContosoUniversityNotifications";
    }
}

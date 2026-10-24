namespace ContosoUniversity.Services
{
    /// <summary>
    /// Replaces the Web.config appSettings key "NotificationQueuePath" previously read via
    /// ConfigurationManager.AppSettings inside NotificationService's constructor.
    /// </summary>
    public class MessageQueueOptions
    {
        public string QueuePath { get; set; } = @".\Private$\ContosoUniversityNotifications";
    }
}

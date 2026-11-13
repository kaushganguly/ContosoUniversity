namespace ContosoUniversity.Services
{
    /// <summary>
    /// Queue configuration bound from the "MessageQueue" section of appsettings.json
    /// (replaces the classic Web.config appSettings["NotificationQueuePath"] + ConfigurationManager usage).
    /// </summary>
    public class MessageQueueOptions
    {
        public string QueuePath { get; set; } = @".\Private$\ContosoUniversityNotifications";
    }
}

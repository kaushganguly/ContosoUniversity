namespace ContosoUniversity.Services
{
    /// <summary>
    /// Configuration options for the MSMQ-backed notification queue.
    /// Bound from the "MessageQueue" section of appsettings.json.
    /// </summary>
    public class MessageQueueOptions
    {
        public string QueuePath { get; set; } = @".\Private$\ContosoUniversityNotifications";
    }
}

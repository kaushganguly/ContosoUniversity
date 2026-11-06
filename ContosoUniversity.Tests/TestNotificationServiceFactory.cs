using Microsoft.Extensions.Options;
using ContosoUniversity.Services;

namespace ContosoUniversity.Tests;

public static class TestNotificationServiceFactory
{
    /// <summary>
    /// Creates a NotificationService backed by MSMQ configuration. On platforms without
    /// MSMQ (e.g. Linux), the service degrades gracefully to a no-op queue, which is
    /// exactly the behavior these tests exercise.
    /// </summary>
    public static NotificationService Create()
    {
        var options = Options.Create(new NotificationQueueOptions
        {
            QueuePath = @".\Private$\ContosoUniversityTests"
        });

        return new NotificationService(options);
    }
}

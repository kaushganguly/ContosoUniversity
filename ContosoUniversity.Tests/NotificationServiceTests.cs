using ContosoUniversity.Models;
using Xunit;

namespace ContosoUniversity.Tests;

public class NotificationServiceTests
{
    [Fact]
    public void SendNotification_DoesNotThrow_WhenQueueUnavailable()
    {
        var service = TestNotificationServiceFactory.Create();

        var exception = Record.Exception(() =>
            service.SendNotification("Student", "1", "Jane Doe", EntityOperation.CREATE, "System"));

        Assert.Null(exception);
    }

    [Fact]
    public void ReceiveNotification_ReturnsNull_WhenQueueUnavailable()
    {
        var service = TestNotificationServiceFactory.Create();

        var result = service.ReceiveNotification();

        Assert.Null(result);
    }

    [Fact]
    public void MarkAsRead_DoesNotThrow()
    {
        var service = TestNotificationServiceFactory.Create();

        var exception = Record.Exception(() => service.MarkAsRead(1));

        Assert.Null(exception);
    }

    [Fact]
    public void Dispose_DoesNotThrow()
    {
        var service = TestNotificationServiceFactory.Create();

        var exception = Record.Exception(() => service.Dispose());

        Assert.Null(exception);
    }
}

using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Xunit;

namespace ContosoUniversity.Tests.Services
{
    public class NotificationServiceTests
    {
        [Fact]
        public void ReceiveNotification_WhenQueueEmpty_ReturnsNull()
        {
            using var service = new NotificationService();

            var result = service.ReceiveNotification();

            Assert.Null(result);
        }

        [Fact]
        public void SendNotification_ThenReceive_ReturnsSameEntityInFifoOrder()
        {
            using var service = new NotificationService();

            service.SendNotification("Student", "1", "Alice", EntityOperation.CREATE, "tester");
            service.SendNotification("Student", "2", "Bob", EntityOperation.UPDATE, "tester");

            var first = service.ReceiveNotification();
            var second = service.ReceiveNotification();
            var third = service.ReceiveNotification();

            Assert.NotNull(first);
            Assert.Equal("Student", first!.EntityType);
            Assert.Equal("1", first.EntityId);
            Assert.Equal("CREATE", first.Operation);
            Assert.Contains("Alice", first.Message);
            Assert.False(first.IsRead);

            Assert.NotNull(second);
            Assert.Equal("2", second!.EntityId);
            Assert.Equal("UPDATE", second.Operation);

            Assert.Null(third);
        }

        [Fact]
        public void SendNotification_WithoutDisplayName_UsesEntityIdInMessage()
        {
            using var service = new NotificationService();

            service.SendNotification("Department", "42", EntityOperation.DELETE, "tester");

            var notification = service.ReceiveNotification();

            Assert.NotNull(notification);
            Assert.Contains("42", notification!.Message);
            Assert.Contains("deleted", notification.Message);
        }

        [Fact]
        public void MarkAsRead_DoesNotThrow()
        {
            using var service = new NotificationService();

            var exception = Record.Exception(() => service.MarkAsRead(1));

            Assert.Null(exception);
        }
    }
}

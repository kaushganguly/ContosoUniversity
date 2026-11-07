using System.Linq;
using ContosoUniversity.Controllers;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContosoUniversity.Tests.Controllers
{
    public class DepartmentsControllerTests
    {
        private static SchoolContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new SchoolContext(options);
        }

        [Fact]
        public void Index_ReturnsViewWithAllDepartments()
        {
            using var context = CreateContext(nameof(Index_ReturnsViewWithAllDepartments));
            context.Departments.Add(new Department { Name = "Mathematics", Budget = 100000, StartDate = System.DateTime.Parse("2007-09-01") });
            context.SaveChanges();

            using var notificationService = new NotificationService();
            var controller = new DepartmentsController(context, notificationService);

            var result = controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<System.Collections.Generic.List<Department>>(viewResult.Model);
            Assert.Single(model);
        }

        [Fact]
        public void Create_Post_WithValidDepartment_AddsDepartmentAndSendsNotification()
        {
            using var context = CreateContext(nameof(Create_Post_WithValidDepartment_AddsDepartmentAndSendsNotification));
            using var notificationService = new NotificationService();
            var controller = new DepartmentsController(context, notificationService);

            var department = new Department { Name = "Physics", Budget = 50000, StartDate = System.DateTime.Parse("2015-01-01") };

            var result = controller.Create(department);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(1, context.Departments.Count());

            var notification = notificationService.ReceiveNotification();
            Assert.NotNull(notification);
            Assert.Equal("Department", notification!.EntityType);
            Assert.Equal("CREATE", notification.Operation);
        }

        [Fact]
        public void Details_WithUnknownId_ReturnsNotFound()
        {
            using var context = CreateContext(nameof(Details_WithUnknownId_ReturnsNotFound));
            using var notificationService = new NotificationService();
            var controller = new DepartmentsController(context, notificationService);

            var result = controller.Details(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}

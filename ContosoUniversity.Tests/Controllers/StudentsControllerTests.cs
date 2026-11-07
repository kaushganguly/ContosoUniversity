using System;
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
    public class StudentsControllerTests
    {
        private static SchoolContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new SchoolContext(options);
        }

        [Fact]
        public void Index_ReturnsViewWithPaginatedStudents()
        {
            using var context = CreateContext(nameof(Index_ReturnsViewWithPaginatedStudents));
            context.Students.Add(new Student { LastName = "Alexander", FirstMidName = "Carson", EnrollmentDate = DateTime.Parse("2010-09-01") });
            context.SaveChanges();

            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var result = controller.Index(null, null, null, null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<PaginatedList<Student>>(viewResult.Model);
            Assert.Single(model);
        }

        [Fact]
        public void Details_WithNullId_ReturnsBadRequest()
        {
            using var context = CreateContext(nameof(Details_WithNullId_ReturnsBadRequest));
            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var result = controller.Details(null);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public void Details_WithUnknownId_ReturnsNotFound()
        {
            using var context = CreateContext(nameof(Details_WithUnknownId_ReturnsNotFound));
            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var result = controller.Details(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_Post_WithValidStudent_AddsStudentAndRedirects()
        {
            using var context = CreateContext(nameof(Create_Post_WithValidStudent_AddsStudentAndRedirects));
            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var student = new Student
            {
                LastName = "Norman",
                FirstMidName = "Laura",
                EnrollmentDate = DateTime.Parse("2013-09-01")
            };

            var result = controller.Create(student);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(1, context.Students.Count());

            var notification = notificationService.ReceiveNotification();
            Assert.NotNull(notification);
            Assert.Equal("Student", notification!.EntityType);
            Assert.Equal("CREATE", notification.Operation);
        }

        [Fact]
        public void Create_Post_WithInvalidEnrollmentDate_ReturnsViewWithModelError()
        {
            using var context = CreateContext(nameof(Create_Post_WithInvalidEnrollmentDate_ReturnsViewWithModelError));
            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var student = new Student
            {
                LastName = "Invalid",
                FirstMidName = "Date",
                EnrollmentDate = default
            };

            var result = controller.Create(student);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.Equal(0, context.Students.Count());
        }

        [Fact]
        public void DeleteConfirmed_RemovesStudentAndSendsNotification()
        {
            using var context = CreateContext(nameof(DeleteConfirmed_RemovesStudentAndSendsNotification));
            var student = new Student { LastName = "Li", FirstMidName = "Yan", EnrollmentDate = DateTime.Parse("2012-09-01") };
            context.Students.Add(student);
            context.SaveChanges();

            using var notificationService = new NotificationService();
            var controller = new StudentsController(context, notificationService);

            var result = controller.DeleteConfirmed(student.ID);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(0, context.Students.Count());

            var notification = notificationService.ReceiveNotification();
            Assert.NotNull(notification);
            Assert.Equal("DELETE", notification!.Operation);
        }
    }
}

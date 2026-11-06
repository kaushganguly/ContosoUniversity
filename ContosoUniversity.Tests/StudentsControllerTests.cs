using System.Linq;
using ContosoUniversity.Controllers;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ContosoUniversity.Tests;

public class StudentsControllerTests
{
    [Fact]
    public void Index_ReturnsViewWithAllStudents()
    {
        using var db = TestDbContextFactory.Create();
        db.Students.Add(new Student { LastName = "Alexander", FirstMidName = "Carson", EnrollmentDate = System.DateTime.Now });
        db.Students.Add(new Student { LastName = "Alonso", FirstMidName = "Meredith", EnrollmentDate = System.DateTime.Now });
        db.SaveChanges();

        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        var result = Assert.IsType<ViewResult>(controller.Index(null!, null!, null!, null));
        var model = Assert.IsAssignableFrom<PaginatedList<Student>>(result.Model);

        Assert.Equal(2, model.Count);
    }

    [Fact]
    public void Index_FiltersBySearchString()
    {
        using var db = TestDbContextFactory.Create();
        db.Students.Add(new Student { LastName = "Alexander", FirstMidName = "Carson", EnrollmentDate = System.DateTime.Now });
        db.Students.Add(new Student { LastName = "Barzdukas", FirstMidName = "Gytis", EnrollmentDate = System.DateTime.Now });
        db.SaveChanges();

        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        var result = Assert.IsType<ViewResult>(controller.Index(null!, null!, "Alexander", null));
        var model = Assert.IsAssignableFrom<PaginatedList<Student>>(result.Model);

        Assert.Single(model);
        Assert.Equal("Alexander", model.Single().LastName);
    }

    [Fact]
    public void Details_ReturnsBadRequest_WhenIdIsNull()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        var result = controller.Details(null);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Details_Throws_WhenStudentDoesNotExist()
    {
        // Documents pre-existing behavior carried over from the original MVC 5 controller,
        // which uses Single() (not SingleOrDefault()) and therefore throws rather than
        // returning a 404 when no matching student is found.
        using var db = TestDbContextFactory.Create();
        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        Assert.Throws<InvalidOperationException>(() => controller.Details(999));
    }

    [Fact]
    public void Details_ReturnsStudent_WhenFound()
    {
        using var db = TestDbContextFactory.Create();
        var student = new Student { LastName = "Olivetto", FirstMidName = "Nino", EnrollmentDate = System.DateTime.Now };
        db.Students.Add(student);
        db.SaveChanges();

        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        var result = Assert.IsType<ViewResult>(controller.Details(student.ID));
        var model = Assert.IsType<Student>(result.Model);

        Assert.Equal("Olivetto", model.LastName);
    }

    [Fact]
    public void DeleteConfirmed_RemovesStudent()
    {
        using var db = TestDbContextFactory.Create();
        var student = new Student { LastName = "ToDelete", FirstMidName = "Test", EnrollmentDate = System.DateTime.Now };
        db.Students.Add(student);
        db.SaveChanges();

        var controller = new StudentsController(db, TestNotificationServiceFactory.Create());

        controller.DeleteConfirmed(student.ID);

        Assert.Empty(db.Students.Where(s => s.ID == student.ID));
    }
}

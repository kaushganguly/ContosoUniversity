using System;
using ContosoUniversity.Controllers;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ContosoUniversity.Tests;

public class DepartmentsControllerTests
{
    [Fact]
    public void Index_ReturnsAllDepartments()
    {
        using var db = TestDbContextFactory.Create();
        db.Departments.Add(new Department { Name = "English", Budget = 100000, StartDate = DateTime.Now });
        db.Departments.Add(new Department { Name = "Mathematics", Budget = 200000, StartDate = DateTime.Now });
        db.SaveChanges();

        var controller = new DepartmentsController(db, TestNotificationServiceFactory.Create());

        var result = Assert.IsType<ViewResult>(controller.Index());
        var model = Assert.IsAssignableFrom<System.Collections.Generic.IEnumerable<Department>>(result.Model);

        Assert.Equal(2, System.Linq.Enumerable.Count(model));
    }

    [Fact]
    public void Details_ReturnsBadRequest_WhenIdIsNull()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new DepartmentsController(db, TestNotificationServiceFactory.Create());

        var result = controller.Details(null);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Details_ReturnsNotFound_WhenDepartmentDoesNotExist()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new DepartmentsController(db, TestNotificationServiceFactory.Create());

        var result = controller.Details(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Create_AddsDepartment_WhenModelIsValid()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new DepartmentsController(db, TestNotificationServiceFactory.Create());
        var department = new Department { Name = "History", Budget = 50000, StartDate = DateTime.Now };

        var result = controller.Create(department);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.Departments);
    }

    [Fact]
    public void DeleteConfirmed_RemovesDepartment()
    {
        using var db = TestDbContextFactory.Create();
        var department = new Department { Name = "ToDelete", Budget = 1, StartDate = DateTime.Now };
        db.Departments.Add(department);
        db.SaveChanges();

        var controller = new DepartmentsController(db, TestNotificationServiceFactory.Create());

        controller.DeleteConfirmed(department.DepartmentID);

        Assert.Empty(db.Departments);
    }
}

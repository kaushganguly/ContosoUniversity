using ContosoUniversity.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ContosoUniversity.Tests;

public class HomeControllerTests
{
    [Fact]
    public void Index_ReturnsView()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new HomeController(db, TestNotificationServiceFactory.Create());

        var result = controller.Index();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void Contact_ReturnsView()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new HomeController(db, TestNotificationServiceFactory.Create());

        var result = controller.Contact();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void Error_ReturnsViewWithErrorViewModel()
    {
        using var db = TestDbContextFactory.Create();
        var controller = new HomeController(db, TestNotificationServiceFactory.Create());
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext()
        };

        var result = Assert.IsType<ViewResult>(controller.Error());

        Assert.IsType<ContosoUniversity.Models.ErrorViewModel>(result.Model);
    }
}

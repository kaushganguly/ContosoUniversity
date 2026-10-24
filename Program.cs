using ContosoUniversity.Data;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// MVC with views (replaces System.Web.Mvc controller/view engine registration).
// The JSON PropertyNamingPolicy is explicitly set to null (i.e. preserve original C# casing)
// to match the legacy ASP.NET MVC 5 JavaScriptSerializer behavior relied upon by the existing
// Scripts/notifications.js client, which reads PascalCase fields (Operation, CreatedAt,
// Message, CreatedBy) from the JSON returned by NotificationsController.GetNotifications().
// ASP.NET Core's default System.Text.Json camelCase policy would otherwise break that client.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Replaces SchoolContextFactory.Create()/ConfigurationManager-based construction with DI.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Replaces NotificationService's own ConfigurationManager.AppSettings lookup with the Options pattern.
builder.Services.Configure<MessageQueueOptions>(builder.Configuration.GetSection("MessageQueue"));
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

// Replaces Global.asax.cs Application_Start -> InitializeDatabase().
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    DbInitializer.Initialize(context);
}

// Replaces FilterConfig's single registered filter (HandleErrorAttribute) with the standard
// ASP.NET Core exception-handling middleware pointed at the existing Home/Error view.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// Serves wwwroot/Content and wwwroot/Scripts (moved from the project root), replacing
// BundleConfig's bundling/minification of the same files. Bundling/minification itself has
// no ASP.NET Core equivalent and is intentionally dropped; views now reference the files directly.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Replaces App_Start/RouteConfig.cs MapRoute("Default", ...). The IgnoreRoute for *.axd handlers
// has no ASP.NET Core equivalent/need (no System.Web handler infrastructure exists to ignore).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

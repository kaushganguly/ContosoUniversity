using ContosoUniversity.Data;
using ContosoUniversity.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Configuration-bound options for the MSMQ-backed notification service.
builder.Services.Configure<MessageQueueOptions>(
    builder.Configuration.GetSection("MessageQueue"));

// SchoolContext is registered Scoped (EF Core default via AddDbContext) - one instance per request.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// NotificationService wraps a single MSMQ queue connection and is shared app-wide.
// It defends against hosts where MSMQ is unavailable (e.g. non-Windows, no MSMQ feature installed)
// so the application can still start and serve requests.
builder.Services.AddSingleton<NotificationService>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // Preserve the existing PascalCase JSON property names expected by Scripts/notifications.js
        // (NotificationsController.GetNotifications / MarkAsRead responses are internal-only AJAX
        // endpoints with no documented external/OData contract - see assessment.md wire-contract review).
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Initialize/seed the database at startup (replaces Global.asax Application_Start logic).
// Defensive: if no database server is reachable (e.g. LocalDB is unavailable on this host,
// or SQL Server isn't provisioned yet), log and continue starting the app rather than crashing,
// so non-database-dependent routes can still be served.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    try
    {
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var startupLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        startupLogger.LogWarning(ex, "Database initialization failed; continuing startup without a seeded database.");
    }
}

app.Run();

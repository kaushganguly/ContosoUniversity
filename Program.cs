using Azure.Identity;
using Azure.Messaging.ServiceBus;
using ContosoUniversity.Data;
using ContosoUniversity.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Preserve the original wire contract: System.Web.Mvc's JsonResult (JavaScriptSerializer)
// serialized C# property names as-is (PascalCase), which notifications.js depends on.
// System.Text.Json defaults to camelCase, so the naming policy is reset to match.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Azure Service Bus client (replaces MSMQ / System.Messaging.MessageQueue, which has no
// supported equivalent on .NET 10 / ASP.NET Core). Authenticates via Managed Identity in
// Azure and via the local developer's credentials (DefaultAzureCredential chain) locally.
var serviceBusNamespace = builder.Configuration["ServiceBus:Namespace"];
if (!string.IsNullOrWhiteSpace(serviceBusNamespace))
{
    builder.Services.AddSingleton(_ =>
        new ServiceBusClient(serviceBusNamespace, new DefaultAzureCredential()));
}
else
{
    // No namespace configured (e.g. local/offline dev or build-only environments).
    // Register a client pointed at a placeholder namespace so DI composition succeeds;
    // sending/receiving will only be exercised once "ServiceBus:Namespace" is set to a
    // real <namespace>.servicebus.windows.net value.
    builder.Services.AddSingleton(_ =>
        new ServiceBusClient("placeholder.servicebus.windows.net", new DefaultAzureCredential()));
}

builder.Services.AddScoped<NotificationService>();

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

// Equivalent of the original Global.asax Application_Start -> InitializeDatabase().
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    DbInitializer.Initialize(context);
}

app.Run();

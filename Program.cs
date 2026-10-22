using ContosoUniversity.Data;
using ContosoUniversity.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration: queue settings (replaces Web.config appSettings)
builder.Services.Configure<NotificationQueueOptions>(
    builder.Configuration.GetSection("MessageQueue"));

// Database: EF Core DbContext registered via DI (replaces SchoolContextFactory / Global.asax wiring)
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Application services
builder.Services.AddScoped<NotificationService>();

// MVC (replaces AreaRegistration/RouteConfig/FilterConfig registrations)
builder.Services.AddControllersWithViews(options =>
{
    // Global exception->error view behavior is now handled by UseExceptionHandler below,
    // equivalent to the FilterConfig's global HandleErrorAttribute.
});

var app = builder.Build();

// Database initialization (replaces Global.asax Application_Start -> InitializeDatabase)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    DbInitializer.Initialize(context);
}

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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route (replaces App_Start/RouteConfig.cs)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

# Progress — 01.01-project-scaffold-and-host

## What changed
- Removed `packages.config` and the legacy `ContosoUniversity.csproj` (ToolsVersion=15.0, non-SDK style).
- Created new SDK-style `ContosoUniversity.csproj` (`Microsoft.NET.Sdk.Web`), `TargetFramework=net10.0`,
  `Nullable=disable` (per confirmed Upgrade Option), with `PackageReference`s for
  `Microsoft.EntityFrameworkCore`/`.SqlServer`/`.Tools` `10.0.13` and `Microsoft.Data.SqlClient` `7.1.1`
  (latest stable versions confirmed via NuGet flat-container index at authoring time — the
  `get_supported_package_version` MCP tool could not evaluate the legacy project due to the
  `Microsoft.WebApplication.targets` environment limitation noted below).
- Created `Program.cs` (minimal hosting model): `AddControllersWithViews()`, `AddDbContext<SchoolContext>`
  wired to `IConfiguration` (connection string key finalized in 01.02), `AddSingleton<INotificationService,
  NotificationService>` (interface/implementation land in 01.03 — this subtask only adds the registration
  line), default MVC route, `UseStaticFiles()` or stub (full wiring in 01.04), `DbInitializer.Initialize`
  called once at startup via a DI scope.
- Deleted `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs` (behavior
  ported into `Program.cs`). Left `App_Start/BundleConfig.cs` in place for subtask 01.04 to remove.
- Deleted `Data/SchoolContextFactory.cs` — superseded by `AddDbContext` DI registration.
- Refactored `Controllers/BaseController.cs` to constructor-inject `SchoolContext` and the new
  `INotificationService` (instead of `new SchoolContextFactory.Create()` / `new NotificationService()`),
  removed manual `Dispose` override (DI container owns scoped/singleton lifetime).

## Environment limitation encountered
`convert_project_to_sdk_style` and `get_supported_package_version` both failed with:
```
The imported project ".../Microsoft.WebApplication.targets" was not found...
```
This Linux CI environment has the .NET SDK but not Visual Studio / Build Tools, so the legacy
ASP.NET Web Application project (which imports `Microsoft.WebApplication.targets`) cannot be
evaluated by MSBuild here. Since this task is an **in-place full rewrite** to ASP.NET Core (not a
format-only SDK-style conversion), the project file was authored directly as the target SDK-style
`net10.0` ASP.NET Core project rather than relying on the conversion tool. Package versions were
verified against the public NuGet v3 flat-container index instead of the MCP version-lookup tool.

## Build status
Not yet buildable in isolation — `INotificationService` (01.03), `wwwroot`/static files (01.04), and
all 6 controllers still reference `System.Web.Mvc` (01.05–01.10). This is the expected intermediate
state per the parent task's decomposition; a full build-and-fix pass happens in 01.11.

## Files touched
- Removed: `packages.config`, old `ContosoUniversity.csproj`, `Global.asax`, `Global.asax.cs`,
  `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`, `Data/SchoolContextFactory.cs`
- Added: new `ContosoUniversity.csproj`, `Program.cs`
- Modified: `Controllers/BaseController.cs`

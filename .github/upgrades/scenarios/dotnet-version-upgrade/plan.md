# Upgrade Plan: ContosoUniversity → .NET 10.0

## Strategy: All-at-Once

Single project in solution (`ContosoUniversity.csproj`) — simplified plan, single task,
no phasing per the All-at-Once strategy for single-project repos.

## Assessment Summary

`generate_dotnet_upgrade_assessment` / `get_dotnet_upgrade_options` / `convert_project_to_sdk_style`
could not evaluate `ContosoUniversity.csproj` on this Linux host: the legacy project imports
`Microsoft.WebApplication.targets`, which ships only with Visual Studio on Windows and has no
NuGet/cross-platform equivalent. `assessment.md` in this folder is consequently empty (0 projects
analyzed). A manual source-level assessment was performed instead:

- **Project type**: Legacy (non-SDK-style) ASP.NET MVC 5 web application project,
  `TargetFrameworkVersion=v4.8`, packages via `packages.config`.
- **Already-modern dependencies in place**: EF Core 3.1.32 (not EF6), Microsoft.Data.SqlClient
  2.1.4 (not System.Data.SqlClient) — both need upgrading to net10.0-compatible versions, but no
  ORM/driver *family* migration is required, just version bumps.
- **System.Web surface to remove**: `System.Web.Mvc` (Controllers, BaseController), `System.Web.Optimization`
  (BundleConfig + Razor `@Scripts.Render`/`@Styles.Render`), `System.Web.Routing` (RouteConfig),
  `HttpApplication`/`Global.asax`, `HttpPostedFileBase` (Courses file upload),
  `Server.MapPath`/`ConfigurationManager` (Web.config), `System.Web.Mvc.HandleErrorInfo` (Error view).
- **Windows-only / incompatible package**: `System.Messaging` (MSMQ) in
  `Services/NotificationService.cs` — no .NET Core replacement exists; needs an in-process
  substitute to keep the app cross-platform and buildable/testable on Linux CI.
- **Views**: ~24 `.cshtml` files use classic `HtmlHelper` syntax (`Html.BeginForm`, `EditorFor`,
  `ValidationSummary`, `ActionLink`, `DisplayFor`, etc.) — these are available in ASP.NET Core MVC
  with compatible signatures, so most views port with minimal changes (mainly removing
  `@Scripts.Render`/`@Styles.Render` and adding `_ViewImports.cshtml`).
- **Models**: POCO classes with standard DataAnnotations — fully compatible with EF Core and
  ASP.NET Core model binding as-is.
- **No test project** exists in the repository.

## Upgrade Options

- **Target Framework**: net10.0 (user-specified)
- **Project style**: Convert to SDK-style (`Microsoft.NET.Sdk.Web`) — required, user-specified
- **Package management**: `PackageReference` (replacing `packages.config`)
- **Web stack**: ASP.NET Core MVC (replacing ASP.NET MVC 5 / System.Web) — user-specified
- **Configuration**: `appsettings.json` (replacing `Web.config`) — user-specified

## Tasks

### 001-upgrade-dotnet-to-net10: Upgrade ContosoUniversity from .NET Framework 4.8 to .NET 10.0

Convert `ContosoUniversity.csproj` to SDK-style (`Microsoft.NET.Sdk.Web`) targeting `net10.0`,
replacing `packages.config` with `PackageReference` for all dependencies (EF Core 3.1.32 → latest
9.x/10.x-compatible EF Core, Microsoft.Data.SqlClient → latest, Newtonsoft.Json → latest, etc.).
Migrate the web stack from ASP.NET MVC 5 (System.Web) to ASP.NET Core MVC: replace
`Global.asax`/`HttpApplication` with `Program.cs` minimal hosting, replace `App_Start/RouteConfig.cs`
with endpoint routing, drop `App_Start/BundleConfig.cs` (System.Web.Optimization has no Core
equivalent — switch to static `<script>`/`<link>` tags), update all 6 controllers
(`BaseController`, `Home`, `Students`, `Courses`, `Departments`, `Instructors`, `Notifications`)
to `Microsoft.AspNetCore.Mvc.Controller`/`IActionResult`, convert `Courses` file upload from
`HttpPostedFileBase`/`Server.MapPath` to `IFormFile`/`IWebHostEnvironment`, and update all Razor
views (remove `@Scripts.Render`/`@Styles.Render`, add `_ViewImports.cshtml`/`_ViewStart.cshtml`
Core equivalents, replace `System.Web.Mvc.HandleErrorInfo` in `Views/Shared/Error.cshtml`).
Replace `Web.config` connection strings/appSettings with `appsettings.json` bound via
`IConfiguration`. Replace the MSMQ-based `NotificationService` (`System.Messaging`, Windows-only,
no .NET Core equivalent) with an in-process `ConcurrentQueue<Notification>` implementation that
preserves its existing public API. Resolve all remaining System.Web/EF6/legacy API compatibility
issues surfaced during build.

**Done when**: `dotnet build` succeeds for the solution with zero errors and zero warnings in
modified projects, and `dotnet test` succeeds (no test projects exist, so this passes vacuously).

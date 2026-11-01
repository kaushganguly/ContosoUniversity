# Upgrade Plan — ContosoUniversity to .NET 10.0

## Upgrade Options

### Strategy
- Upgrade Strategy: **All-at-Once** — single project (1 total), no dependency graph to manage.

### Project Structure
- Project Approach: **In-place rewrite** — small web project (7 controllers, ~3.5k LOC), low complexity (no auth, no session state, no custom HttpModules/Handlers, conventional routing only).

### Compatibility
- Unsupported Packages: **Resolve Inline** — MVC5/System.Web-only packages are dropped as part of the architecture change; EF Core/SqlClient upgraded to current compatible versions.
- Unsupported API Handling: **Fix Inline** — small app, no large batch of complex API changes expected.
- System.Web Adapters: **Direct Migration to ASP.NET Core APIs** — small project, in-place approach, no `HttpContext.Current` usage found.

### Modernization
- Assembly Binding Redirects: **Remove Binding Redirects** — standard VS-generated redirects; SDK-style projects auto-manage assembly resolution.
- Nullable Reference Types: **Leave Disabled** — not explicitly requested; keep scope focused on the framework/stack migration.

### Reliability
- Test Coverage: **Skip** — user explicitly requested `generateNewUnitTests=false`. No existing test project in the solution.

### Selected Strategy
**All-At-Once** — 1 project, .NET Framework 4.8 ASP.NET MVC 5, upgraded to .NET 10.0 ASP.NET Core MVC in a single pass.
**Rationale**: Single project solution, no dependency graph to manage — per the .NET Framework migration override rule (single project ⇒ All-at-Once).

## Project List
- `ContosoUniversity.csproj` (ASP.NET MVC 5 web application, .NET Framework 4.8, `packages.config`) → ASP.NET Core MVC, SDK-style, `net10.0`

## Tasks

### 01-project-and-host-migration: Convert ContosoUniversity to SDK-style ASP.NET Core MVC on net10.0

Rewrite the single `ContosoUniversity.csproj` in-place from the legacy ASP.NET MVC 5 / `System.Web` project format to an SDK-style ASP.NET Core MVC project targeting `net10.0`. This covers: SDK-style project file conversion (removing `packages.config`, `ToolsVersion`, `Microsoft.WebApplication.targets`, and all `System.Web`-era MSBuild imports); replacing `Global.asax`/`Application_Start` with a minimal `Program.cs` host; migrating `Web.config` `<appSettings>`/`<connectionStrings>` to `appsettings.json` bound through `IConfiguration`; converting `RouteConfig.cs` conventional routing to `MapControllerRoute` endpoint routing; converting `BundleConfig.cs`/`FilterConfig.cs` registrations to ASP.NET Core equivalents (static files/wwwroot, global exception-handling middleware); migrating all 7 controllers (`BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`) from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`; migrating all Razor views (removing `@Scripts.Render`/`@Styles.Render`, adding `_ViewImports.cshtml`, verifying `_ViewStart.cshtml`, moving `Content/`/`Scripts/` assets to `wwwroot/`); upgrading NuGet dependencies (`Microsoft.EntityFrameworkCore*` 3.1.32 → current net10-compatible EF Core, `Microsoft.Data.SqlClient` → current version, `Newtonsoft.Json`, dropping MVC5-only packages with no Core equivalent such as `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization`, `WebGrease`, `Antlr`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.jQuery.Unobtrusive.Validation`, `Microsoft.Web.Infrastructure`, `NETStandard.Library`); and migrating `NotificationService`'s `System.Messaging` (MSMQ) usage to the `MSMQ.Messaging` package for .NET-compatible MSMQ access (Windows-only, acceptable since this is a direct in-place API swap with no architecture change).

**Known risks / research starting points**: `SchoolContext` (EF Core 3.1 Code-First, already no EDMX — straightforward version bump), `SchoolContextFactory` design-time factory usage, `DbInitializer` seeding invoked from `Application_Start` (needs to move to `Program.cs` startup), `NotificationsController` JSON endpoints (`JsonResult` + `JsonRequestBehavior.AllowGet` → `IActionResult`/`Ok()`), assembly binding redirects in `Web.config` (removed — SDK-style auto-manages), no authentication/session/custom middleware present (simplifies DI and pipeline migration). Load `migrating-aspnet-framework-to-core` (orchestrator), `migrating-mvc-routing`, `migrating-mvc-razor-views`, `migrating-mvc-controllers`, and `migrating-to-msmq-messaging` satellites as needed during execution.

**Done when**: Project is SDK-style, targets `net10.0`, builds with 0 errors and 0 warnings using `dotnet build`, all controllers/views/configuration use ASP.NET Core APIs with no remaining `System.Web` references, and the app starts and serves the home page.

### 02-final-validation: Validate the upgraded solution end-to-end

Run a full solution build, verify there are no remaining `System.Web`/legacy MVC5 references anywhere in the codebase (`dotnet list package` and source search), confirm EF Core migrations/model work against the configured connection string, and record any deferred recommendations (e.g., items not in scope such as adding authentication, or future nullable-reference-types adoption) in `progress-details.md`.

**Done when**: `dotnet build` succeeds with 0 errors/warnings for the whole solution, no `System.Web` references remain, and the application runs successfully (manual smoke verification of startup + a representative page/controller).

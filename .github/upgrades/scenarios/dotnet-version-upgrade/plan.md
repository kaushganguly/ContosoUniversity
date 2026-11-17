# .NET Upgrade Plan — ContosoUniversity

## Summary

| Item | Value |
|------|-------|
| Solution | ContosoUniversity.sln |
| Projects | 1 (ContosoUniversity.csproj) |
| Source Framework | .NET Framework 4.8 (net48), non-SDK-style, ASP.NET MVC 5 |
| Target Framework | net10.0 |
| Project Kind | ASP.NET Core MVC web application (Microsoft.NET.Sdk.Web) |

### Selected Strategy
**All-At-Once** — Single project, .NET Framework detected → fixed strategy per framework-migration planning rules (no dependency graph to manage).

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, no dependency graph |
| Project Approach (Web Projects) | In-place rewrite | Small project (7 controllers, 3.4k LOC), task explicitly requires full ASP.NET Core MVC migration |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Low `HttpContext.Current` usage (1 occurrence), in-place approach confirmed |
| Unsupported Packages | Resolve Inline | 1 incompatible package (Microsoft.AspNet.Web.Optimization) |
| Assembly Binding Redirects | Remove Binding Redirects | Standard VS boilerplate, no real version conflicts |
| Nullable Reference Types | Enable | Small, low-complexity codebase (≤5,000 LOC, 1 project) |
| Test Coverage | Skip | User success criteria sets generateNewUnitTests=false; no test project exists in solution |

## Projects in Scope

- **ContosoUniversity** (`ContosoUniversity.csproj`) — ASP.NET MVC 5 web application (`System.Web.Mvc`, `System.Web.Optimization`, `System.Web.Razor`), EF Core 3.1.32, `Microsoft.Data.SqlClient` 2.1.4 (has a known CVE — fixed by upgrade to 7.1.2), Newtonsoft.Json, `System.Messaging` (MSMQ) in `Services/NotificationService.cs`.

## Tasks

### 01-sdk-style-conversion
Convert `ContosoUniversity.csproj` from the legacy non-SDK-style project format to SDK-style, migrating `packages.config` to `PackageReference`. Stays on `net48` — this is a structural change only, not a TFM/API change. Use `convert_project_to_sdk_style`.

**Done when**: Project file is SDK-style, `packages.config` removed, project still builds against `net48` (legacy `System.Web.Mvc` references preserved for now).

### 02-aspnetcore-migration
Upgrade the project's target framework to `net10.0` and migrate from ASP.NET MVC 5 (`System.Web.Mvc`) to ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`). This is the core task and covers:
- Project file: `Sdk="Microsoft.NET.Sdk.Web"`, `TargetFramework=net10.0`, `Nullable=enable`, remove binding redirects.
- NuGet packages: EF Core 3.1.32 → 10.0.x, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.2 (fixes CVE), Newtonsoft.Json → 13.0.4, remove packages whose functionality is now part of the framework reference (Microsoft.AspNet.Mvc/Razor/WebPages, Microsoft.Web.Infrastructure, NETStandard.Library, System.Buffers, System.Memory, etc.), replace `Microsoft.AspNet.Web.Optimization` with native `<script>`/`<link>` tags + `wwwroot` static files.
- Hosting model: `Global.asax`/`Global.asax.cs` → `Program.cs` (minimal hosting, `WebApplication.CreateBuilder`).
- Routing: `App_Start/RouteConfig.cs` (`RouteCollection`) → `MapControllerRoute` in `Program.cs`. #skill:migrating-mvc-routing
- Filters/pipeline: `App_Start/FilterConfig.cs` → `Program.cs`/middleware. #skill:migrating-mvc-http-pipeline
- Configuration: `Web.config` (`appSettings`, `connectionStrings`) → `appsettings.json` + `IConfiguration`/options pattern; replace `ConfigurationManager.AppSettings`/`ConnectionStrings` usages in `Data/SchoolContextFactory.cs` and `Services/NotificationService.cs`.
- Data access: register `SchoolContext` via `AddDbContext` + DI instead of the static `SchoolContextFactory`; move `DbInitializer.Initialize` call from `Global.asax.cs Application_Start` to `Program.cs` startup.
- Messaging: `Services/NotificationService.cs` uses `System.Messaging` (MSMQ), which has no supported .NET Core package and is Windows-only. #skill:migrating-to-msmq-messaging — isolate this from controller migration (MUST, per breakdown hint `system-messaging-replacement`).
- Controllers (7: `BaseController`, `HomeController`, `StudentsController`, `CoursesController`, `InstructorsController`, `DepartmentsController`, `NotificationsController`): migrate from `System.Web.Mvc.Controller` to `Microsoft.AspNetCore.Mvc.Controller`, fix `ActionResult`/`JsonResult` differences, `ModelState`, DI constructor injection in place of `new NotificationService()`/`SchoolContextFactory.Create()`. #skill:migrating-mvc-model-binding #skill:migrating-mvc-validation — each controller is its own subtask (MUST, >5 controllers).
- Views (19 `.cshtml` + `_Layout.cshtml` + `_ViewStart.cshtml`): update `@model`/`Html` helpers for ASP.NET Core Razor, replace `@Scripts.Render`/`@Styles.Render` bundling references with direct `<script>`/`<link>` tags against `wwwroot`.
- Static assets: move `Content/` and `Scripts/` under `wwwroot/`, configure `UseStaticFiles()`.
- C# language version: apply any safe modern syntax enabled by the TFM bump. #skill:modernizing-csharp-version

**Done when**: Whole-solution build succeeds with 0 errors and 0 warnings on `net10.0`; no `System.Web.*` or `System.Messaging` references remain; application starts under the ASP.NET Core hosting model; existing (if any) automated tests pass.

### 03-validate-and-finalize
Final whole-solution validation pass: confirm no remaining `System.Web`/legacy package references, confirm `Microsoft.Data.SqlClient` is at a non-vulnerable version (security compliance), confirm binding redirects removed from the final project output, confirm build is warning-free, and record any post-upgrade recommendations (e.g., MSMQ replacement is in-process only — a durable broker such as Azure Service Bus should be considered for production, matching the `migrate-msmq-to-azure-service-bus` skill available in this repo, but is out of scope for this upgrade since no production queue infrastructure is provisioned here).

**Done when**: `dotnet build` (or equivalent) succeeds with 0 errors/0 warnings; security compliance check passes (no known-vulnerable package versions in use); all success criteria satisfied.

# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

### Selected Strategy
**All-At-Once** — Single project (`ContosoUniversity.csproj`) upgraded in one pass.
**Rationale**: 1 project total, targeting .NET Framework — per Framework-migration planning
rules, single-project Framework solutions always use All-at-Once (Bottom-Up only applies at
2+ projects).

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project in the solution (fixed) |
| Project Approach (Web Projects) | In-place rewrite | Small web project (6 controllers, ~1,930 LOC), 0 `HttpContext.Current` usages |
| Unsupported Packages | Resolve Inline | ≤3 packages without a known replacement |
| Unsupported API Handling | Fix Inline | Only one complex change (MSMQ replacement), below defer threshold |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small in-place project, no `HttpContext.Current` usage |
| Assembly Binding Redirects | Remove Binding Redirects | Standard VS-generated boilerplate, no real version conflicts |
| Nullable Reference Types | Leave Disabled | Already a demanding full rewrite; avoid compounding risk |
| Test Coverage | Skip | Default opt-in AI test-baseline declined; a basic test project is still created separately to satisfy this task's `passUnitTests=true` success criterion |

## Tasks

### 01-prerequisites-and-project-conversion: Verify toolchain and convert the project to SDK-style on net10.0

Verify the .NET 10 SDK is installed and usable for this upgrade (`validate_dotnet_sdk_installation`).
Convert `ContosoUniversity.csproj` from the legacy (non-SDK-style) web application project format
to SDK-style (`Microsoft.NET.Sdk.Web`), retargeting `TargetFramework` from `net48` to `net10.0` in
the same structural pass, and migrate `packages.config` entries to `PackageReference`. This is a
structural change — it does not yet fix ASP.NET MVC 5/System.Web API usage, which is covered by
Task 02. Remove assembly binding redirects from the project (boilerplate, no real version
conflicts — confirmed Upgrade Option: Remove). Drop legacy/transitive packages with no modern
purpose (`Antlr`, `NETStandard.Library`, `System.Buffers`, `System.Memory`,
`System.Runtime.CompilerServices.Unsafe`, `System.Threading.Tasks.Extensions`,
`System.Collections.Immutable`, `System.ComponentModel.Annotations`, `System.Numerics.Vectors`,
`System.Diagnostics.DiagnosticSource`) — all now part of the modern .NET BCL. Verify whether
`Microsoft.Identity.Client` is actually used anywhere in the codebase (assessment found no usage)
and remove it if confirmed unused.

**Done when**: `ContosoUniversity.csproj` is SDK-style, targets `net10.0`, uses `PackageReference`
exclusively (no `packages.config`), and `dotnet restore` succeeds (full build is not expected to
succeed yet — System.Web APIs are fixed in Task 02).

### 02-aspnetcore-mvc-migration: Migrate from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC

Replace the `System.Web`/ASP.NET MVC 5 hosting and routing model with ASP.NET Core MVC across the
whole project: `#skill:migrating-aspnet-framework-to-core` is the standing project-type skill for
this task (covers project file, host, config, DI, controllers, middleware, views, cleanup phases
in order); its satellite skills (`migrating-mvc-configuration`, `migrating-mvc-http-pipeline`,
`migrating-mvc-validation`, `migrating-mvc-model-binding`, `migrating-mvc-logging`) dispatch for
the concerns they cover. Scope: all 6 controllers (`BaseController`, `HomeController`,
`StudentsController`, `CoursesController`, `InstructorsController`, `DepartmentsController`,
`NotificationsController`), `Global.asax`/`Global.asax.cs` → `Program.cs` (Generic Host,
`WebApplication.CreateBuilder`), `App_Start/RouteConfig.cs` → endpoint routing
(`MapControllerRoute`), `App_Start/FilterConfig.cs` → `AddControllersWithViews(...).AddMvcOptions`,
`App_Start/BundleConfig.cs` → static files served from `wwwroot` (client libs: bootstrap, jQuery,
jQuery.Validation, Modernizr — move from `Content`/`Scripts` to `wwwroot`), `Web.config` →
`appsettings.json` + `IConfiguration`/`IOptions` (connection string, `NotificationQueuePath`
setting), `Views/Web.config` (delete — not needed), and all 19 Razor views (`.cshtml`) across
`Home`, `Students`, `Courses`, `Instructors`, `Departments`, `Notifications`. Confirmed Upgrade
Option: System.Web Adapters = Direct Migration — no compatibility shim package; apply native
ASP.NET Core equivalents directly (`Server.MapPath` → `IWebHostEnvironment`,
`HttpPostedFileBase` → `IFormFile`, `HttpStatusCodeResult` → `StatusCode()`/`BadRequest()`/
`NotFound()`, `JsonRequestBehavior.AllowGet` dropped). This project has 0 `HttpContext.Current`
usages per assessment, so no adapter shim is needed anywhere. No in-app authentication/authorization
logic exists to migrate (no `[Authorize]` in use; `FilterConfig` explicitly omits the global
authorization filter).

As part of this task, replace `Services/NotificationService.cs`'s MSMQ
(`System.Messaging.MessageQueue`) implementation — which has no modern or cross-platform
equivalent in .NET 10 — with an in-process `System.Threading.Channels.Channel<Notification>`
singleton service, preserving the existing producer (`SendNotification`, called from
`BaseController.SendEntityNotification` on create/update/delete) and consumer
(`ReceiveNotification`, polled by `NotificationsController.GetNotifications`) contract so no
controller-facing behavior changes. Research starting points: `Services/NotificationService.cs`,
`Controllers/BaseController.cs`, `Controllers/NotificationsController.cs`,
`Views/Notifications/Index.cshtml` (dashboard polling script), `Models/Notification.cs`.

Also bump `Microsoft.EntityFrameworkCore*` packages (currently 3.1.32) and `Microsoft.Data.SqlClient`
to net10.0-compatible versions; `SchoolContext`, `DbInitializer`, `SchoolContextFactory` are
already EF Core (not EF6) so this is a version/behavior review, not a rewrite — watch for EF Core
3→9/10 query-translation and LINQ behavior changes.

**Done when**: the project builds against `net10.0` with 0 errors and 0 warnings using
`Microsoft.AspNetCore.Mvc` (no remaining `System.Web`/`System.Web.Mvc` references anywhere in the
codebase), all 19 views render through ASP.NET Core Razor, `Web.config` settings are available via
`appsettings.json`/`IConfiguration`, the notification dashboard works end-to-end against the new
channel-based service, and the app starts and serves all routes (manual smoke check of each
controller's actions where automatable).

### 03-test-project: Create a unit test project for the migrated application

No test project exists in the solution today. Create a new xUnit test project
(`ContosoUniversity.Tests`, targeting `net10.0`) and add it to `ContosoUniversity.sln`, referencing
`ContosoUniversity`. Cover, at minimum: `SchoolContext`/`DbInitializer` seeding behavior (using the
EF Core in-memory or SQLite provider), the new `NotificationService` (channel-based
send/receive contract), and representative controller action tests for at least
`StudentsController`/`CoursesController` (e.g., `Index`, `Details`, `Create` happy paths) using
`Microsoft.AspNetCore.Mvc.Testing` or direct controller instantiation with a test `DbContext`.
This satisfies the task's `passUnitTests=true` success criterion, which has no existing baseline
to regress-test against.

**Done when**: `ContosoUniversity.Tests.csproj` exists, is referenced from
`ContosoUniversity.sln`, and `dotnet test` passes with 0 failures.

### 04-final-validation: Full solution build and test validation

Run a full solution build (`dotnet build`) and confirm 0 errors and 0 warnings across both
projects. Run `dotnet test` and confirm all tests pass. Do a final pass to confirm no residual
`System.Web`, `System.Web.Mvc`, `System.Messaging`, or `packages.config` references remain
anywhere in the repository, and that `Web.config`/`Views/Web.config` have been removed in favor of
`appsettings.json` and ASP.NET Core Razor view discovery. Document any deferred recommendations
(e.g., enabling nullable reference types as a follow-up effort, since it was left disabled for
this migration) in the final progress notes.

**Done when**: `dotnet build` succeeds solution-wide with 0 errors/0 warnings, `dotnet test`
passes for all tests, and no legacy ASP.NET MVC 5/System.Web/MSMQ/packages.config references
remain in the repository.

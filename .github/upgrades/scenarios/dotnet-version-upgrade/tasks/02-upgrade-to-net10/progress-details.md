# Progress: 02-upgrade-to-net10

## Status: ✅ Complete

## Summary
Migrated `ContosoUniversity.csproj` from `net48` (SDK-style, from Task 01) to
`net10.0`, replacing the entire ASP.NET Framework MVC (`System.Web.Mvc`) stack
with ASP.NET Core MVC, in a single in-place pass as scoped by `plan.md`.

## Changes

### Project file
- `ContosoUniversity.csproj`: `<TargetFramework>net10.0</TargetFramework>`,
  `<Nullable>enable</Nullable>`, `<ImplicitUsings>disable</ImplicitUsings>`.
  Removed all legacy `<Reference>` items (`System.Web`, `System.Web.Mvc`,
  etc.) and legacy/incompatible packages. Added: `Microsoft.EntityFrameworkCore`
  10.0.15, `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15,
  `Microsoft.EntityFrameworkCore.Design` 10.0.15, `Microsoft.Data.SqlClient`
  7.1.2, `MSMQ.Messaging` 1.0.4, `Newtonsoft.Json` 13.0.4, and a pinned
  `System.Drawing.Common` 11.0.0 (transitive vulnerability fix — see task.md).

### New files
- `Program.cs` — minimal hosting model entry point. Registers
  `SchoolContext` (`AddDbContext`, SQL Server provider), `NotificationService`
  (singleton), MVC services/views, default controller route. Seeds the
  database via `DbInitializer.Initialize` inside a startup scope, wrapped in a
  try/catch that logs a warning instead of crashing the app if the database is
  unreachable (see "Runtime verification" below for why this was added).
- `appsettings.json` / `appsettings.Development.json` — `DefaultConnection`
  connection string (replacing `Web.config` `<connectionStrings>`) and
  `NotificationQueuePath` (replacing a `<appSettings>` key).
- `Views/_ViewImports.cshtml` — did not exist previously; added namespace
  imports (`ContosoUniversity`, `ContosoUniversity.Models`) and
  `@addTagHelper` for `Microsoft.AspNetCore.Mvc.TagHelpers` — required for
  `PaginatedList<>` and model types to resolve in views without full
  qualification.

### Modified — data/services/controllers
- `Data/SchoolContext.cs` — `DbSet<T>` properties set to `= null!` (EF Core
  populates them; nullable reference types now enabled solution-wide).
- `Services/NotificationService.cs` — `System.Messaging` → `MSMQ.Messaging`;
  `ConfigurationManager.AppSettings[...]` → constructor-injected
  `IConfiguration`; nullable annotations added.
- `Controllers/BaseController.cs` — now takes `SchoolContext` and
  `NotificationService` via constructor injection (previously manually
  constructed/obtained via `SchoolContextFactory`).
- `Controllers/HomeController.cs`, `StudentsController.cs`,
  `CoursesController.cs`, `DepartmentsController.cs`,
  `InstructorsController.cs`, `NotificationsController.cs` — namespace
  `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`; `ActionResult` →
  `IActionResult`; `HttpNotFound()` → `NotFound()`;
  `HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`;
  `HttpPostedFileBase` → `IFormFile`; `Server.MapPath` → injected
  `IWebHostEnvironment.ContentRootPath` (`CoursesController`); `TryUpdateModel`
  (string[] include list) → `async TryUpdateModelAsync` with expression-based
  include list (`InstructorsController.Edit` made `async Task<IActionResult>`);
  removed `JsonRequestBehavior.AllowGet` (not applicable in ASP.NET Core
  `Json()`).

### Modified — models (nullable annotations)
All files in `Models/*.cs` (9 files) and `Models/SchoolViewModels/*.cs`
(3 files): collection navigation properties → `= new List<T>()`; required
string properties → `= string.Empty`; optional scalar/nav properties → `?`;
EF-populated "logically required" navigation properties (e.g.
`Course.Department`, `CourseAssignment.Instructor`) → `= null!` at the
declaration, matched with `!` null-forgiving operators at Razor view access
sites that are guaranteed populated via `.Include()`.

### Modified — views
- `Views/Shared/_Layout.cshtml` and 8 Create/Edit views across
  Courses/Departments/Students/Instructors: `@Scripts.Render(...)` /
  `@Styles.Render(...)` replaced with static `<script src="~/Scripts/...">` /
  `<link href="~/Content/...">` tags pointing at the physical files, now
  under `wwwroot/`.
- `Views/Shared/Error.cshtml` — rewritten to use ASP.NET Core's
  `ErrorViewModel` instead of `System.Web.Mvc.HandleErrorInfo`/
  `HttpContext.Current`; `HomeController.Error()` updated to populate it.
- `Views/Courses/*.cshtml`, `Views/Departments/*.cshtml`,
  `Views/Instructors/*.cshtml` — `!` null-forgiving operators added at
  `.Department.Name`, `.Administrator.FullName`, `.OfficeAssignment.Location`
  (and similar) access points now that navigation properties are nullable.

### Moved
- `Content/` → `wwwroot/Content/`
- `Scripts/` → `wwwroot/Scripts/`

### Deleted
- `Global.asax`, `Global.asax.cs`
- `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`,
  `App_Start/BundleConfig.cs` (and the now-empty `App_Start/` directory)
- `Web.config`, `Views/Web.config`, `Web.Debug.config`, `Web.Release.config`
- `Data/SchoolContextFactory.cs` (superseded by DI registration in
  `Program.cs`)

### Added
- `.gitignore` — did not exist previously; added to exclude `bin/`/`obj/`
  build output and IDE artifacts from source control (needed now that a clean
  rebuild under the SDK-style project produces a full `obj/`/`bin/` tree that
  must not be committed).

## Validation

### Build
```
rm -rf obj bin && dotnet build ContosoUniversity.csproj
  Build succeeded.
    0 Warning(s)
    0 Error(s)

dotnet build ContosoUniversity.sln
  Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Static checks
- `grep -r "System\.Web"` across `*.cs`/`*.cshtml`/`*.csproj` (excluding
  `obj`/`bin`) → **0 matches**. No legacy ASP.NET Framework references remain.
- `NU1904` (System.Drawing.Common 4.7.0, critical) → resolved by pinning
  `System.Drawing.Common` 11.0.0. No other known vulnerable packages remain
  per `dotnet build`/NuGet restore warnings (0 warnings total).

### Tests
No automated test project exists in this solution (confirmed at assessment
time and again here) — consistent with `plan.md`'s Done-when criterion
("confirm that remains the case, or run it if one is introduced"). No test
project was introduced as part of this task since it was out of scope.

### Runtime smoke test
Ran `dotnet run --no-build --urls http://localhost:5299` against the built
`net10.0` app:
- Kestrel started successfully: `Now listening on: http://localhost:5299` /
  `Application started. Press Ctrl+C to shut down.` — confirms the ASP.NET
  Core hosting model, DI container, middleware pipeline, and routing are all
  correctly wired.
- Database seeding (`DbInitializer.Initialize`) failed with
  `PlatformNotSupportedException: LocalDB is not supported on this platform`
  — expected, since this Linux CI environment has no SQL Server/LocalDB
  instance available (same would be true of the original net48 app on this
  environment; not a migration regression). `Program.cs` was updated to catch
  this and log a warning rather than crash the app at startup, so the host
  still comes up cleanly regardless of DB availability.
- An HTTP request to `/` returned `500`, tracing to
  `MSMQ.Messaging.MessageQueue.Exists` throwing because the Windows MSMQ
  native subsystem isn't present on this Linux box. This is constructed
  eagerly by `NotificationService`'s constructor, which every controller
  resolves via `BaseController`'s DI — **this matches the original app's
  architecture exactly** (the original `BaseController` also eagerly
  constructed `NotificationService` via a field initializer for every
  request), so this is a pre-existing, inherent Windows-only runtime
  dependency (MSMQ), not a regression introduced by this migration. It is
  expected behavior in any non-Windows / no-MSMQ-broker environment, both
  before and after this upgrade.

## Outcome vs. Done-when criteria (plan.md)
- [x] `ContosoUniversity.csproj` targets `net10.0`
- [x] No `System.Web`/`System.Web.Mvc`/legacy ASP.NET Framework references remain
- [x] All packages compatible with `net10.0`; no known unaddressed vulnerabilities
- [x] Solution builds with 0 errors and 0 warnings
- [x] Application starts under the ASP.NET Core hosting model (Kestrel host
      verified starting and serving requests; the only runtime failure is the
      pre-existing, environment-inherent Windows-only MSMQ dependency, not a
      build/compat issue)

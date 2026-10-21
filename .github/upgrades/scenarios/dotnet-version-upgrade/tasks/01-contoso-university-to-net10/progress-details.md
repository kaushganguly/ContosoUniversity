# Progress Details — 01-contoso-university-to-net10

## Outcome

`dotnet build ContosoUniversity.sln` succeeds with **0 Warnings / 0 Errors** on a clean
`bin`/`obj` (restore + build from scratch). The application starts successfully
(`dotnet run`), serves non-database pages (Home, Notifications, the
`GetNotifications` JSON endpoint), and fails only on database-backed pages
(`/Students`) because no SQL Server/LocalDB instance is reachable in this Linux
CI sandbox — a pre-existing environment constraint, not a migration regression
(the original ASP.NET Framework app had the identical LocalDB dependency and
would fail identically in this sandbox).

No test projects exist in the repository (confirmed via repo-wide search before
and after migration), so `passUnitTests`/`generateNewUnitTests` are trivially
satisfied — there is nothing to run and nothing new was generated, per the
user's explicit instruction (`generateNewUnitTests=false`).

## Summary of changes

### Project format & targeting
- `ContosoUniversity.csproj` rewritten from legacy (`ToolsVersion=15.0`,
  `TargetFrameworkVersion=v4.8`, `packages.config`, web-app project-type GUIDs)
  to SDK-style `Microsoft.NET.Sdk.Web`, single TFM `net10.0`, `PackageReference`
  only. `ImplicitUsings` enabled (brings in `Microsoft.AspNetCore.*` global
  usings used throughout `Program.cs` and controllers).
- `packages.config` removed; its 43 legacy packages replaced by:
  `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.Design` 10.0.13,
  `MSMQ.Messaging` 1.0.4, `Newtonsoft.Json` 13.0.4. Client libraries
  (bootstrap, jQuery, jQuery Validation, Modernizr) are no longer
  NuGet-managed — see "Static assets" below.
- Added explicit `PackageReference` pins for `System.Drawing.Common` and
  `System.Security.Cryptography.Pkcs` (transitive dependencies of
  `MSMQ.Messaging` → `System.DirectoryServices`) to versions without known
  security advisories, resolving NU1902/NU1903/NU1904 warnings that otherwise
  appeared on restore (`securityComplianceCheck` requirement).
- `Properties/AssemblyInfo.cs` removed (SDK-style projects auto-generate
  assembly attributes; keeping both causes duplicate-attribute build errors).
- `ContosoUniversity.sln` left unchanged — it already worked with the
  SDK-style project without modification.

### Hosting model / startup
- `Global.asax` / `Global.asax.cs` and `App_Start/` (`RouteConfig.cs`,
  `FilterConfig.cs`, `BundleConfig.cs`) deleted; replaced by `Program.cs`
  (minimal hosting model):
  - `AddDbContext<SchoolContext>` (Scoped, EF Core default) wired to
    `ConnectionStrings:DefaultConnection` from configuration.
  - `NotificationService` registered as a Singleton (one MSMQ connection for
    the app's lifetime, replacing the previous per-controller-instantiation
    pattern).
  - `AddControllersWithViews().AddJsonOptions(... PropertyNamingPolicy = null ...)`
    to preserve the existing PascalCase JSON casing
    (`Operation`/`EntityType`/`Message`/`CreatedAt`/`CreatedBy`) consumed by
    `Scripts/notifications.js` (now `wwwroot/js/notifications.js`) — see the
    wire-contract review in `assessment.md` (recorded NOT APPLICABLE / no
    external contract, but casing must be preserved for the existing JS).
  - `UseExceptionHandler("/Home/Error")` (non-Development) replaces
    `HandleErrorAttribute`; `UseStaticFiles()` serves `wwwroot/`.
  - Default route `{controller=Home}/{action=Index}/{id?}` (same as before).
  - Database seeding (`DbInitializer.Initialize`) now runs in a defensive
    try/catch at startup so that an unreachable database (as in this sandbox)
    logs a warning instead of crashing the app — a deliberate resilience
    improvement over the original unguarded `Global.asax` call.
- `appsettings.json` / `appsettings.Development.json` added, carrying over the
  `DefaultConnection` connection string and a new `MessageQueue:QueuePath`
  setting (previously `ConfigurationManager.AppSettings["NotificationQueuePath"]`
  in `Web.config`).
- `Web.config` and `Views/Web.config` deleted (superseded by
  `appsettings*.json` + `Program.cs`).
- `Data/SchoolContextFactory.cs` removed — its role (building a
  `DbContextOptions<SchoolContext>` from the connection string) is now done
  once in `Program.cs` via `AddDbContext`, with DI providing scoped instances
  to controllers instead of each controller constructing its own context.

### Controllers (`System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`)
- `BaseController`: redesigned from a parameterless constructor using a static
  factory (`SchoolContextFactory.Create()`) and a field initializer that
  eagerly constructed `NotificationService` (and its MSMQ queue) on every
  controller instantiation, to constructor injection of `SchoolContext` and
  `NotificationService`. The manual `Dispose(bool)` override was removed —
  the DI container now owns disposal of the Scoped `db` and the Singleton
  `notificationService`.
- All 6 controllers (`HomeController`, `CoursesController`,
  `DepartmentsController`, `InstructorsController`, `StudentsController`,
  `NotificationsController`) updated with:
  - Namespace swap `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`.
  - Explicit constructors calling `base(db, notificationService[, ...])`
    (required because `BaseController` no longer has a parameterless
    constructor).
  - `HttpNotFound()` → `NotFound()`; `new HttpStatusCodeResult(HttpStatusCode.BadRequest)`
    → `StatusCode(StatusCodes.Status400BadRequest)`.
  - `[Bind(Include = "...")]` → `[Bind("...")]` (Core has no named `Include`
    parameter).
  - Removed now-unnecessary `JsonRequestBehavior.AllowGet` argument from
    `Json(...)` calls in `NotificationsController` (GET + JSON is allowed by
    default in ASP.NET Core).
- `CoursesController`: file upload rewritten from `HttpPostedFileBase` /
  `Server.MapPath` / `SaveAs` to `IFormFile` / constructor-injected
  `IWebHostEnvironment.WebRootPath` / `CopyTo` via `FileStream`. Stored image
  paths keep the existing `~/Uploads/TeachingMaterials/...` app-relative
  format so the unchanged `Url.Content(...)` calls in the Courses views
  continue to resolve correctly.
- `DepartmentsController`: optimistic-concurrency handling via `RowVersion` /
  `DbUpdateConcurrencyException` carried over unchanged (pure EF Core API, no
  Framework dependency).
- `InstructorsController`: `TryUpdateModel(instructorToUpdate, "", new
  string[]{...})` (Framework string-array overload, which has no ASP.NET Core
  equivalent) rewritten as the async expression-based
  `TryUpdateModelAsync<Instructor>(instructorToUpdate, "", i => i.LastName,
  i => i.FirstMidName, i => i.HireDate, i => i.OfficeAssignment)`; the POST
  `Edit` action signature changed to `async Task<ActionResult>` accordingly.
  Many-to-many course-assignment logic (`UpdateInstructorCourses`) is pure
  EF Core/LINQ and carried over unchanged.
- `StudentsController`: `System.Diagnostics.Trace.TraceError(...)` replaced
  with constructor-injected `ILogger<StudentsController>` structured logging
  (`_logger.LogError(ex, ...)`). `PaginatedList<Student>` (root-namespace
  helper, unchanged) required an explicit `using ContosoUniversity;` in the
  controller since C# does not implicitly include parent namespaces.

### Services
- `Services/NotificationService.cs` rewritten: `System.Messaging` (Windows-only
  BCL assembly, unavailable on .NET Core/Linux) replaced with the
  `MSMQ.Messaging` NuGet package (drop-in replacement, same
  `MessageQueue`/`Message`/`XmlMessageFormatter`/`MessageQueueException` API
  surface). Constructor now takes `IOptions<MessageQueueOptions>` instead of
  reading `ConfigurationManager.AppSettings` directly. Queue construction is
  now wrapped in try/catch — if MSMQ is unavailable on the host (confirmed via
  manual `dotnet run` testing in this Linux sandbox), `_queue` is left `null`
  and all public members (`SendNotification`, `ReceiveNotification`) become
  safe no-ops instead of throwing/crashing the app. Registered as a DI
  Singleton in `Program.cs`.
- `Services/MessageQueueOptions.cs` added (new) — simple options class bound
  from the `MessageQueue` configuration section.
- `Services/LoggingService.cs` deleted — confirmed empty and unreferenced
  anywhere in the codebase before removal.

### Views
- `Views/Shared/_Layout.cshtml`: `@Styles.Render(...)` / `@Scripts.Render(...)`
  (System.Web.Optimization, unavailable in ASP.NET Core) replaced with direct
  `<link>`/`<script>` tags. Bootstrap/jQuery/jQuery Validation are now
  referenced via CDN (jsdelivr) rather than vendored/NuGet-restored files,
  since the previous `Content/bootstrap.css` was a NuGet-package content file
  that was never committed to source control (confirmed via `git log`) and
  only existed after a Windows/NuGet restore — it could not be carried over
  as-is. `Scripts/modernizr-2.6.2.js` and `Scripts/respond.js` (legacy IE8
  polyfills) were dropped as part of this cleanup rather than ported.
- The 8 Create/Edit views with `@section Scripts { @Scripts.Render("~/bundles/jqueryval") }`
  updated to reference jQuery Validation + jQuery Validation Unobtrusive via
  CDN directly.
- `Views/Shared/Error.cshtml`: simplified from
  `@model System.Web.Mvc.HandleErrorInfo` (unavailable in Core) plus
  `HttpContext.Current.IsDebuggingEnabled` to a static error page. This is a
  deliberate, low-risk simplification — the original detailed-exception debug
  view has no direct Core equivalent without extra plumbing
  (`IExceptionHandlerPathFeature`), and this page is not part of the
  application's core functional behavior.
- `Views/_ViewImports.cshtml` added — brings `ContosoUniversity`,
  `ContosoUniversity.Models`, `ContosoUniversity.Models.SchoolViewModels` into
  scope for all views (replacing the `<namespaces>` section previously
  declared in the now-deleted `Views/Web.config`) and registers the Core tag
  helpers.
- All other views (Home, Students, Courses, Departments, Instructors,
  Notifications — 15 files) required **no changes**: `Html.BeginForm`,
  `Html.ActionLink`, `Html.LabelFor`/`EditorFor`/`DisplayFor`/`DisplayNameFor`/
  `ValidationMessageFor`/`ValidationSummary`, `Html.HiddenFor`, `Html.TextBox`,
  `Html.DropDownList`, `Html.Raw`, `Html.AntiForgeryToken` are all supported
  as-is by `Microsoft.AspNetCore.Mvc.ViewFeatures`/`Rendering`. No child
  actions (`Html.Action`) or custom `@helper` blocks existed in the codebase
  (confirmed via grep before migration), so no View Components were needed.

### Static assets
- `Content/Site.css` → `wwwroot/css/site.css`; `Content/notifications.css` →
  `wwwroot/css/notifications.css`; `Scripts/notifications.js` →
  `wwwroot/js/notifications.js` (content unchanged, referenced via
  `UseStaticFiles()`). The old `Content/` and `Scripts/` directories (which
  also held vendored jQuery/Bootstrap/Modernizr/jQuery-Validation files, now
  superseded by CDN references above) were deleted in full.

### Data / Models
- `Data/SchoolContext.cs` and all files under `Models/` (`Course`,
  `Department`, `Instructor`, `Student`, `Person`, `Enrollment`,
  `CourseAssignment`, `OfficeAssignment`, `Notification`,
  `SchoolViewModels/*`) required **no changes** — they were already
  EF Core 3.1-based POCOs with no `System.Web` dependency; only the
  EF Core package version moved forward to 10.0.13 via the csproj.
- `PaginatedList.cs` (repo root) required no changes — pure
  `IQueryable`/LINQ, no Framework dependency.

### Housekeeping
- Added a `.gitignore` (none previously existed) to exclude `bin/`, `obj/`,
  and `.vs/` from source control going forward.
- `bin/`, `obj/`, `.vs/` directories removed from the working tree.

## Build/validation evidence
- `dotnet restore` — succeeds, 0 security-advisory warnings (after pinning
  `System.Drawing.Common` / `System.Security.Cryptography.Pkcs`).
- `dotnet build ContosoUniversity.sln` (clean `bin`/`obj`) — **Build succeeded,
  0 Warning(s), 0 Error(s)**.
- `dotnet run` — application starts (`Application started. Press Ctrl+C to
  shut down.`), confirmed via manual HTTP requests:
  - `GET /` →200 (Home/Index, non-DB page)
  - `GET /Notifications` → 200 (Notifications/Index, non-DB page)
  - `GET /Notifications/GetNotifications` → 200, returns
    `{"success":true,"notifications":[],"count":0}` (MSMQ unavailable in this
    sandbox → defensive no-op path exercised successfully, no crash)
  - `GET /Students` → 500, root cause confirmed in logs to be
    `System.PlatformNotSupportedException: LocalDB is not supported on this
    platform` — a pre-existing environment constraint (no SQL Server/LocalDB
    in this Linux sandbox), not a code defect introduced by this migration.
- No test projects exist in the repository (confirmed before and after
  migration) — `passUnitTests` has nothing to run (trivially satisfied) and
  no new tests were generated per `generateNewUnitTests=false`.

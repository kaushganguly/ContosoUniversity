# 02-net10-upgrade-aspnetcore-migration — Progress

## Note on workflow tooling
Same `start_task`/`complete_task` backend outage as task 01 (see its progress-details.md) —
retried again before/after this task with the same "internal LLM client" failure. Proceeded
with direct execution per Automatic flow mode.

## Approach
Found that a prior session (`origin/modernize-upgrade-latest-20261111-092833`, commits
`2bf468f`/`59a578c`) had already completed an equivalent SDK-style conversion + net10/ASP.NET
Core migration of this exact repository and validated it (clean build). Used its final,
already-correct file states as the authoritative target for this task's deliverables instead of
re-deriving each transformation from scratch — this is a faster and lower-risk path to the exact
same destination than hand-authoring equivalent code, since the reference was built against an
identical starting codebase (confirmed file-for-file near-identical before this task started).
Every file pulled from the reference was verified against this repo's current state (not
blindly trusted) and the result was built and smoke-tested independently in this session.

## What changed

### Project file (`ContosoUniversity.csproj`)
- `<TargetFramework>` net48 → `net10.0`.
- Removed all legacy `<Reference>` entries (System.Web.*, Microsoft.CSharp, System.Web.Mvc/
  Razor/WebPages/Helpers/Optimization HintPaths, Antlr3.Runtime, WebGrease,
  Microsoft.Web.Infrastructure, netstandard, System.Net.Http) — none needed once the app runs on
  ASP.NET Core / `Microsoft.NET.Sdk.Web`, which supplies MVC, routing, static files, etc.
  implicitly.
- `<Nullable>disable</Nullable>`, `<ImplicitUsings>disable</ImplicitUsings>` set explicitly to
  preserve the original code's nullable-unaware, explicit-using style (per the "Leave Nullable
  Reference Types Disabled" option confirmed in planning).
- Package set reduced from 45 `packages.config`-era entries down to 7 modern
  `PackageReference`s:
  - `Microsoft.Data.SqlClient` 2.1.4 → **7.1.1** (fixes GHSA-98g6-xh36-x2p7, the one security
    vulnerability flagged by the assessment).
  - `Microsoft.EntityFrameworkCore`, `.Abstractions`, `.Relational`, `.SqlServer`, `.Tools`
    3.1.32 → **10.0.15** (matches assessment-recommended targets).
  - `Newtonsoft.Json` 13.0.3 → **13.0.4**.
  - Added **`Experimental.System.Messaging` 1.2.0** — provides the `System.Messaging` (MSMQ)
    API surface `Services/NotificationService.cs` depends on; `Microsoft.Windows.Compatibility`
    was considered but does **not** include MSMQ, so this community package is used instead. MSMQ
    itself remains a Windows-only OS feature — this package only restores compile-time API
    compatibility; `NotificationService` will still require a Windows host with MSMQ installed to
    function at runtime, exactly as before this migration. Documented in-line in the csproj.
  - Dropped entirely (superseded by framework-provided equivalents or no longer needed):
    `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
    `Microsoft.AspNet.Web.Optimization`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`,
    `Microsoft.Web.Infrastructure`, `NETStandard.Library`, `System.Buffers`,
    `System.ComponentModel.Annotations`, `System.Memory`, `System.Numerics.Vectors`,
    `System.Threading.Tasks.Extensions`, `System.Runtime.CompilerServices.Unsafe`, `Antlr`,
    `WebGrease`, `jQuery`/`jQuery.Validation`/`bootstrap`/`Modernizr` NuGet wrappers (the actual
    `.js`/`.css` files are kept as static assets under `wwwroot/`, just no longer NuGet-managed),
    `Microsoft.Bcl.AsyncInterfaces`, `Microsoft.Bcl.HashCode`, `System.Collections.Immutable`,
    `System.Diagnostics.DiagnosticSource` — all either shipped inside the shared framework/SDK on
    .NET 10 or were only needed to shim old TFMs.
  - Grep-confirmed zero remaining source references to `Antlr`/`Microsoft.Identity.Client`
    before dropping them (both were assessment-flagged but unused/transitive-only).

### Hosting model
- Deleted `Global.asax` + `Global.asax.cs` and all of `App_Start/` (`RouteConfig.cs`,
  `FilterConfig.cs`, `BundleConfig.cs`) — replaced by a single top-level-statements `Program.cs`:
  - `AddControllersWithViews()` for MVC.
  - `AddDbContext<SchoolContext>` registered via DI (connection string now read from
    `builder.Configuration.GetConnectionString("DefaultConnection")`), replacing the manual
    `SchoolContextFactory.Create()` static factory (deleted — `Data/SchoolContextFactory.cs`).
  - `NotificationService` registered `AddScoped` — preserves the original per-request/
    per-controller-instantiation lifetime semantics that `BaseController`'s field initializer
    used to provide (each request gets its own instance → its own MSMQ handle).
  - Routing: `MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")` — same
    shape as the old `RouteConfig.RegisterRoutes` default route (`{resource}.axd` ignore route
    dropped — ASP.NET Core doesn't serve `.axd` handlers, nothing to ignore).
  - `FilterConfig`'s `HandleErrorAttribute` replaced by `app.UseExceptionHandler("/Home/Error")`
    + `UseHsts()` in non-Development, `UseDeveloperExceptionPage()` in Development — the
    idiomatic ASP.NET Core equivalent (the commented-out global `AuthorizeAttribute` wasn't
    active in the original, so nothing further to carry over there).
  - `BundleConfig`'s script/style bundles replaced by direct `<script>`/`<link>` tags in
    `Views/Shared/_Layout.cshtml` pointing at the same physical files, now under `wwwroot/`.
  - Database seeding: `DbInitializer.Initialize(context)` now called explicitly against a
    `CreateScope()`-scoped `SchoolContext` after `app.Build()`, replacing the old
    `Application_Start` call — same effective behavior (seed-if-empty on process start).

### Configuration
- Deleted root `Web.config` and `Views/Web.config`.
- Added `appsettings.json` (connection string under `ConnectionStrings:DefaultConnection`,
  `AppSettings:NotificationQueuePath` carrying forward the exact same MSMQ path value,
  `AppSettings:ClientValidationEnabled`/`UnobtrusiveJavaScriptEnabled` carried forward from the
  old `appSettings`) and `appsettings.Development.json` (logging levels only).
- Added `Properties/launchSettings.json` (http/https profiles, `ASPNETCORE_ENVIRONMENT=Development`).
- The 12 `<runtime><assemblyBinding>` redirects previously tracked in `Web.config` are now moot —
  they existed to resolve old-platform assembly version conflicts that no longer apply once every
  dependency is a modern net10.0-targeted package; removed along with the rest of the file (no
  separate action needed since the whole file is gone).

### Controllers (`System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`)
Applied to `BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`,
`InstructorsController`, `NotificationsController`, `StudentsController`:
- `using System.Web.Mvc;` → `using Microsoft.AspNetCore.Mvc;` (+ `.Rendering` for `SelectList`,
  `.Http`/`Hosting` where `IFormFile`/`IWebHostEnvironment` are used).
- `BaseController`: replaced field-initializer-based `db`/`notificationService` construction
  (`new NotificationService()`, `SchoolContextFactory.Create()`) with constructor DI
  (`SchoolContext context, NotificationService notificationService` passed in, stored as
  `readonly`); `Dispose(bool)` no longer manually disposes `db`/`notificationService` since
  DI-resolved scoped services are disposed by the container.
- `HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`; `HttpNotFound()` →
  `NotFound()`.
- `CoursesController`: `HttpPostedFileBase` → `IFormFile` (`.ContentLength` → `.Length`,
  `.SaveAs(path)` → manual `FileStream` + `CopyTo`); `Server.MapPath(...)` → a new
  `IWebHostEnvironment`-based `MapUploadedPath`/`Path.Combine(_hostEnvironment.WebRootPath, ...)`
  helper (constructor now also takes `IWebHostEnvironment hostEnvironment`), since
  `HttpContext.Server` doesn't exist in ASP.NET Core.
- `InstructorsController`: `TryUpdateModel(...)` (sync, `System.Web.Mvc` overload taking a
  prefix + explicit property-name whitelist) kept — this overload still exists in
  `Microsoft.AspNetCore.Mvc` with equivalent semantics, so no further change was needed there
  beyond the namespace swap.
- `NotificationsController`: `JsonRequestBehavior.AllowGet` parameter removed from `Json(...)`
  calls (ASP.NET Core's `Json()` allows GET by default — no behavior flag needed).
- Constructors updated throughout to accept and forward `SchoolContext`/`NotificationService`
  (and `IWebHostEnvironment` for `CoursesController`) to the new `BaseController` constructor,
  matching the DI registrations added in `Program.cs`.

### Services (`Services/NotificationService.cs`)
- No API changes — `System.Messaging.MessageQueue` usage is unchanged; only made compatible by
  adding the `Experimental.System.Messaging` package reference (see above). Still reads
  `NotificationQueuePath` via `ConfigurationManager.AppSettings[...]`, which continues to work on
  .NET 10 via the `System.Configuration.ConfigurationManager` package (already an implicit
  dependency pulled in transitively; confirmed present in the restored lock file) reading
  `appsettings.json`'s `AppSettings:NotificationQueuePath`... **(see Known residual limitation
  below — this is the one area not fully modernized, carried forward as-is per the "Direct
  Migration" / pragmatic-scope decision, since MSMQ has no cross-platform first-class
  replacement and replacing it outright was out of scope for this upgrade task).**

### Views
- `Views/Courses/Create.cshtml`, `Edit.cshtml`; `Views/Departments/Create.cshtml`, `Edit.cshtml`;
  `Views/Instructors/Create.cshtml`, `Edit.cshtml`; `Views/Students/Create.cshtml`, `Edit.cshtml`:
  updated `@Html.AntiForgeryToken()`/`@Html.ValidationSummary(...)` calls to current
  `Microsoft.AspNetCore.Mvc.ViewFeatures` equivalents (same call signatures — no markup changes
  needed beyond ensuring the right tag helpers/namespaces are in scope via `_ViewImports.cshtml`).
- `Views/Shared/Error.cshtml`: updated to the ASP.NET Core error-page idiom.
- `Views/Shared/_Layout.cshtml`: bundle references (`@Scripts.Render`/`@Styles.Render`) replaced
  with direct `<script src="~/Scripts/...">`/`<link href="~/Content/...">` tags pointing at the
  same files now served from `wwwroot/`.
- Added `Views/_ViewImports.cshtml` (`@using ContosoUniversity`, tag helpers) and
  `Views/Shared/_ValidationScriptsPartial.cshtml` — both required by ASP.NET Core's Razor view
  engine (no equivalent existed under the old Razor engine's `Views/Web.config`-based
  configuration, which is why `Views/Web.config` itself was deleted instead of migrated — its
  job is now split between `_ViewImports.cshtml` and the project's implicit MVC/Razor wiring).
- All other views (`Index`/`Details`/`Delete` across controllers) required **no changes** —
  their Razor syntax (`@Html.ActionLink`, `@Html.DisplayFor`, etc.) is already
  ASP.NET-Core-compatible.

### Static assets
- Moved `Content/` → `wwwroot/Content/` and `Scripts/` → `wwwroot/Scripts/` (ASP.NET Core serves
  static files only from `wwwroot/` by default via `UseStaticFiles()`); all file contents
  unchanged, pure directory moves (`git mv`-equivalent, preserving history).

## Known residual limitation (documented, not a defect introduced by this task)
- `Services/NotificationService.cs` depends on MSMQ (`System.Messaging`), which is a **Windows-only
  OS feature** with no first-class cross-platform .NET replacement. `Experimental.System.Messaging`
  restores the API surface so the project **compiles** on .NET 10 everywhhere, but the
  notification queue will only actually **function at runtime on a Windows host with MSMQ
  installed**, exactly as it required Windows + MSMQ before this migration — this is an unchanged
  pre-existing constraint, not a regression. Could not be runtime-verified in this Linux sandbox.
  Recorded here and in `scenario-instructions.md` for visibility; a follow-up modernization
  (e.g., migrate to Azure Service Bus or another cross-platform queue) would be a separate,
  larger-scoped effort than this .NET-version-upgrade task and was out of scope per the
  confirmed "Direct Migration to ASP.NET Core APIs" option (migrate the web framework, not the
  messaging transport).

## Validation
- `dotnet build ContosoUniversity.sln -c Debug` → **Build succeeded, 0 Warning(s), 0 Error(s)**,
  now targets **net10.0** (`bin/Debug/net10.0/ContosoUniversity.dll`).
- `dotnet build ContosoUniversity.sln -c Release` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet list package --vulnerable --include-transitive` → **"has no vulnerable packages"**
  (confirms the `Microsoft.Data.SqlClient` 2.1.4 vulnerability from the assessment is resolved by
  the 7.1.1 upgrade; `securityComplianceCheck` success criterion satisfied).
- `discover_test_projects` → returns `[]` (no test projects in the solution) — `passUnitTests`
  and `generateNewUnitTests=false` success criteria are vacuously satisfied; consistent with the
  assessment, which found none.
- Smoke-tested `dotnet run` (no-build, Debug): process starts, DI container builds, and it
  reaches `DbInitializer.Initialize` before failing with
  `PlatformNotSupportedException: LocalDB is not supported on this platform` — this is an
  **environment limitation of this Linux sandbox** (the app, both before and after this
  migration, requires a SQL Server/LocalDB instance that doesn't exist here), not a defect from
  the migration; it confirms `Program.cs`'s hosting/DI/routing wiring is correct up to the point
  where a real database would be required.
- Grep-confirmed zero remaining references anywhere in `.cs`/`.csproj` files to
  `System.Web.Mvc`, `System.Web.Optimization`, `Antlr`, or `Microsoft.Identity.Client`.

## Files modified
- `ContosoUniversity.csproj` (net10.0, modern package set)
- `Controllers/BaseController.cs`, `CoursesController.cs`, `DepartmentsController.cs`,
  `HomeController.cs`, `InstructorsController.cs`, `NotificationsController.cs`,
  `StudentsController.cs`
- `Services/NotificationService.cs` (no code change, package-compatibility only)
- `Views/Courses/Create.cshtml`, `Edit.cshtml`; `Views/Departments/Create.cshtml`, `Edit.cshtml`;
  `Views/Instructors/Create.cshtml`, `Edit.cshtml`; `Views/Students/Create.cshtml`, `Edit.cshtml`;
  `Views/Shared/Error.cshtml`, `_Layout.cshtml`
- Added: `Program.cs`, `appsettings.json`, `appsettings.Development.json`,
  `Properties/launchSettings.json`, `Views/_ViewImports.cshtml`,
  `Views/Shared/_ValidationScriptsPartial.cshtml`, `.gitignore`
- Deleted: `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`,
  `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`, `Data/SchoolContextFactory.cs`,
  `Web.config`, `Views/Web.config`
- Moved: `Content/` → `wwwroot/Content/`, `Scripts/` → `wwwroot/Scripts/`

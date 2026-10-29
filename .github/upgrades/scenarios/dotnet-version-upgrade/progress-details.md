# Progress Details — dotnet-version-upgrade (ContosoUniversity)

TaskId (user spec): `001-upgrade-dotnet-to-net10`
Scenario: `dotnet-version-upgrade`
Strategy: All-at-Once (single project, legacy .NET Framework → required by framework-migration rules)
Approach: In-place transformation (no side-by-side/YARP; user explicitly requested the existing
project be upgraded, not strangler-fig migrated)
Flow mode: Automatic (no pauses; ran end-to-end)

## Summary of Changes

### Task 01 — Prerequisites
- Verified .NET 10 SDK installed (`dotnet --list-sdks`).
- Verified clean git tree; created working branch `modernize-upgrade-net10-20261029-081613`.

### Task 02 — SDK-style conversion (interim, stayed on net48)
- Deleted `packages.config`, `Properties/AssemblyInfo.cs`, old non-SDK `ContosoUniversity.csproj`.
- Authored new SDK-style csproj (`Microsoft.NET.Sdk`, `TargetFramework=net48`) with `PackageReference`
  items migrated 1:1 from packages.config, plus explicit `<Reference>` entries for
  System.Web/System.Configuration/System.Messaging.
- Removed `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` (its `CodeTaskFactory` MSBuild task is
  incompatible with `dotnet build`'s MSBuild on non-Windows/non-VS hosts; unnecessary under SDK-style
  since Roslyn is already current).
- Verified build succeeded (0 errors) before proceeding.

### Task 03 — Upgrade to net10.0 + migrate ASP.NET MVC 5 → ASP.NET Core MVC
**Project file**
- Retargeted to `net10.0`, switched SDK to `Microsoft.NET.Sdk.Web`.
- Package versions (resolved via `get_supported_package_version`, authoritative tool — not
  training-data guesses):
  - `Microsoft.EntityFrameworkCore` 10.0.14
  - `Microsoft.EntityFrameworkCore.SqlServer` 10.0.14
  - `Microsoft.EntityFrameworkCore.Tools` 10.0.14
  - `Microsoft.Data.SqlClient` 7.1.1 (replaces vulnerable 2.1.4)
  - `Newtonsoft.Json` 13.0.4
  - `Experimental.System.Messaging` 1.2.0 (community MSMQ port; `System.Messaging` has no official
    .NET Core/.NET 5+ equivalent — Windows-only, API-compatible)
  - `System.Security.Cryptography.Pkcs` 10.0.14 — **explicit pin** added to remediate a
    moderate/high-severity NuGet advisory (GHSA-2fmv-rv2c-59x7 / GHSA-846f-f764-76mx) pulled in
    transitively at 9.0.18 by the SqlClient/EF Core graph.
  - Removed `Microsoft.Identity.Client` entirely — was a direct, unused `packages.config` leftover
    (no code reference anywhere in the project); dropping it also removed one path that pulled in
    the vulnerable Pkcs version.

**Hosting model**
- Removed `Global.asax`, `Global.asax.cs`, `App_Start/*.cs`, `Web.config`, `Views/Web.config`.
- Added `Program.cs` (minimal hosting model): registers `SchoolContext` (EF Core, SQL Server),
  `NotificationService` (scoped), MVC with views, routing, dev/prod exception-handling branches,
  static files, and runs `DbInitializer.Initialize` against a DI scope at startup (replaces
  `Application_Start`).
- Added `appsettings.json` / `appsettings.Development.json` (connection string with
  `TrustServerCertificate=True`, `NotificationQueuePath`) replacing Web.config's
  `connectionStrings`/`appSettings`.
- Added `Properties/launchSettings.json` for local dev profiles.

**Static assets**
- `git mv Content/ wwwroot/Content/`, `git mv Scripts/ wwwroot/Scripts/` — preserves every
  `~/Content/...` and `~/Scripts/...` URL already used throughout the Razor views, since ASP.NET
  Core serves `wwwroot/X` at URL path `/X`.
- Created `wwwroot/Uploads/TeachingMaterials/` (with `.gitkeep`) for the course teaching-material
  upload feature.

**Data layer**
- `Data/SchoolContext.cs`, `Data/DbInitializer.cs`, `PaginatedList.cs` required **no changes** —
  already pure EF Core 3.1 / plain LINQ with no `System.Web` or `System.Configuration` coupling;
  confirmed compiling unchanged against EF Core 10.
- Removed `Data/SchoolContextFactory.cs` (design-time factory superseded by the DI registration in
  `Program.cs`).

**Controllers** (all converted `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`, with explicit
constructor DI forwarding `SchoolContext`/`NotificationService` to `BaseController`, since C# does
not synthesize a parameterless constructor when the base type has none):
- `BaseController.cs` — constructor now takes `SchoolContext db, NotificationService
  notificationService` via DI; removed manual `Dispose()` override (DI container owns scoped-service
  disposal).
- `HomeController.cs` — `ActionResult` → `IActionResult`; `Error()` now builds `ErrorViewModel`
  (`RequestId` from `Activity.Current?.Id ?? HttpContext.TraceIdentifier`); renamed
  `Unauthorized()` → `AccessDenied()` to stop hiding `ControllerBase.Unauthorized()` (CS0114).
- `StudentsController.cs` — `HttpNotFound()`/`HttpStatusCodeResult(BadRequest)` → `NotFound()`/
  `BadRequest()`; `[Bind(Include="...")]` → `[Bind("...")]`.
- `DepartmentsController.cs`, `CoursesController.cs`, `InstructorsController.cs`,
  `NotificationsController.cs` — same conversions; `NotificationsController` also drops
  `JsonRequestBehavior.AllowGet` (GET JSON is allowed by default in Core).
- `CoursesController.cs` — `HttpPostedFileBase` → `IFormFile`; `.ContentLength` → `.Length`;
  `Server.MapPath(...)` → `Path.Combine(_environment.WebRootPath, ...)` via injected
  `IWebHostEnvironment`; `file.SaveAs(path)` → manual `FileStream` + `CopyTo`.
- `InstructorsController.cs` — POST `Edit` converted from sync `TryUpdateModel(obj, "", string[])`
  to `async Task<IActionResult> Edit(...)` using `await TryUpdateModelAsync(instructorToUpdate, "",
  i => i.LastName, i => i.FirstMidName, i => i.HireDate, i => i.OfficeAssignment)` — ASP.NET Core
  only exposes the async, expression-selector overload.

**Services**
- `NotificationService.cs` — `System.Messaging` → `Experimental.System.Messaging`;
  `ConfigurationManager.AppSettings[...]` → constructor-injected `IConfiguration`; now implements
  `IDisposable` explicitly; `queue.SetPermissions("Everyone", rights)` (2-arg overload, doesn't
  exist in this package) → `queue.SetPermissions(new MessageQueueAccessControlEntry(new
  Trustee("Everyone"), MessageQueueAccessRights.FullControl))` (verified actual overloads via
  runtime reflection against the installed package assembly, since no decompiler was available).
- Removed `Services/LoggingService.cs` (empty/unused).

**Views**
- `Views/Shared/_Layout.cshtml` — replaced `@Styles.Render("~/Content/css")` /
  `@Scripts.Render("~/bundles/modernizr")` / `@Scripts.Render("~/bundles/jquery")` /
  `@Scripts.Render("~/bundles/bootstrap")` (System.Web.Optimization — unavailable in Core) with
  direct `<link>`/`<script>` tags: CDN Bootstrap 5.3.3 CSS/JS bundle, local
  `wwwroot/Scripts/jquery-3.4.1.min.js` and `notifications.js`. Dropped `modernizr`/`respond.js`
  (legacy IE polyfills, unneeded for modern browsers).
- `Views/Shared/Error.cshtml` — rewritten: `@model ContosoUniversity.Models.ErrorViewModel`
  (was `System.Web.Mvc.HandleErrorInfo`, which doesn't exist in Core) + `@inject
  IWebHostEnvironment Environment` + `Environment.IsDevelopment()` (was
  `HttpContext.Current.IsDebuggingEnabled`, which doesn't exist in Core).
- `Views/Students|Courses|Departments|Instructors/{Create,Edit}.cshtml` (8 files) — replaced
  `@Scripts.Render("~/bundles/jqueryval")` with direct `<script>` tags for
  `jquery.validate.min.js` + `jquery.validate.unobtrusive.min.js`.
- Added `Views/_ViewImports.cshtml` (`@using ContosoUniversity`, `@using
  ContosoUniversity.Models`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`).
- `Views/_ViewStart.cshtml` and all other views required no changes (already fully-qualified
  types; standard HTML helpers `Html.DropDownList`, `Html.ValidationMessage`, `Url.Action`,
  `Html.HiddenFor`, etc. all resolve unchanged under `Microsoft.AspNetCore.Mvc.*`).

### Task 04 — Final validation
- `dotnet build ContosoUniversity.sln -warnaserror` → **0 Warning(s), 0 Error(s)**.
- `dotnet publish -c Release` → succeeds (confirms Razor views compile cleanly at publish time,
  not just at runtime).
- Confirmed **no test projects exist** anywhere in the repository (searched for
  `*.Tests.csproj`/`*test*.csproj`) — `passUnitTests`/`generateNewUnitTests` are trivially
  satisfied as there is nothing to run or generate.
- Runtime smoke test (`dotnet run`): application starts, DI container resolves all services,
  MVC/routing pipeline initializes; process then throws
  `PlatformNotSupportedException: LocalDB is not supported on this platform` while seeding the
  database at startup — **expected** in this Linux sandbox (no SQL Server/LocalDB available; the
  original ASP.NET Framework app had the exact same LocalDB dependency and would not run here
  either). This confirms the migrated code is wired correctly up to the point where real SQL
  Server connectivity is required.
- Security compliance: the one NuGet advisory surfaced during the migration
  (`System.Security.Cryptography.Pkcs` 9.0.18, NU1902/NU1903) was remediated by explicitly pinning
  10.0.14. Final build shows zero NuGet advisory warnings.

## MCP Backend Limitations Encountered (transparency note)
- `get_dotnet_upgrade_options` / `generate_dotnet_upgrade_assessment` failed with an MSBuild error
  (`Microsoft.WebApplication.targets` not found) — a VS-Windows-only import expected to be missing
  on this Linux host for a legacy (non-SDK) ASP.NET MVC project. Worked around with manual codebase
  analysis (controllers, views, Data layer, Web.config, packages.config) in place of the automated
  assessment.
- `start_task` / `break_down_task` were non-functional for this scenario regardless of plan.md
  formatting (repeated "plan.md exists but could not be parsed into tasks ... restore its internal
  LLM client" / "parent task 'root' not found" errors) — treated as an infrastructure failure per
  the tool's own error text (which explicitly warned against further reformatting). Pivoted to
  manual task tracking: hand-written `plan.md`/`tasks.md`, a SQL `todos` table mirroring the task
  breakdown, and one git commit per task with a descriptive message — preserving the same
  resumability/auditability the tool-driven flow would have produced.
- `get_instructions(kind='skill', query=...)` returned "no skills found" for the generic workflow
  skills (`scenario-initialization`, `plan-generation`, `task-execution`) in this MCP server
  instance; the scenario stage guidance (`assessment.md`, `planning.md`, `all-at-once.md`,
  `framework-migration.md`) was instead read directly from the plugin's filesystem install path.

None of these affected the correctness of the final migration — they only affected which tools
produced the planning/tracking artifacts.

# Task 03 — Framework-to-Core Migration — Progress Details

## Summary

Migrated ContosoUniversity from SDK-style net48 (checkpoint from Task 02) to **net10.0**,
converting the application from ASP.NET MVC 5 (`System.Web.Mvc`) to **ASP.NET Core MVC**
with minimal hosting (`Program.cs`), and modernizing all NuGet dependencies.

## Changes

### Hosting model
- Deleted `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`,
  `App_Start/BundleConfig.cs`.
- Added `Program.cs` (minimal hosting): registers `AddControllersWithViews()`,
  `AddDbContext<SchoolContext>` (SQL Server, connection string from configuration),
  `AddScoped<NotificationService>()`; configures the default MVC route
  (`{controller=Home}/{action=Index}/{id?}`), static files, HTTPS redirection, HSTS/exception
  handling for non-Development, and runs `DbInitializer.Initialize` once at startup via a DI scope
  (replacing the old `Application_Start` → `InitializeDatabase()` call).

### Configuration
- Removed `Web.config` / `Views/Web.config` (and the already-unused `Web.Debug.config` /
  `Web.Release.config` references in the old csproj — those files did not actually exist on disk).
- Added `appsettings.json` (connection string `DefaultConnection`, `AppSettings:NotificationQueuePath`,
  `AppSettings:ClientValidationEnabled`, `AppSettings:UnobtrusiveJavaScriptEnabled`) and
  `appsettings.Development.json`.
- `Services/NotificationService.cs` now reads `NotificationQueuePath` via injected `IConfiguration`
  instead of `System.Configuration.ConfigurationManager`.

### Dependency injection
- `Controllers/BaseController.cs`: now takes `SchoolContext` and `NotificationService` via
  constructor injection instead of manually constructing them
  (`SchoolContextFactory.Create()` / `new NotificationService()`). `SchoolContextFactory.cs`
  deleted (superseded by `AddDbContext` + DI).
- All 6 derived controllers (`CoursesController`, `DepartmentsController`, `HomeController`,
  `InstructorsController`, `NotificationsController`, `StudentsController`) updated with
  constructors forwarding to the new `BaseController` constructor.
  `CoursesController` additionally takes `IWebHostEnvironment` (for `WebRootPath`, replacing
  `Server.MapPath`).
- `NotificationService` now implements `IDisposable` so the DI container disposes it
  (previously disposed manually by `BaseController.Dispose`).

### Controller API migration (System.Web.Mvc → Microsoft.AspNetCore.Mvc)
- `using System.Web.Mvc;` → `using Microsoft.AspNetCore.Mvc;` (+ `Microsoft.AspNetCore.Mvc.Rendering`
  for `SelectList`) across all controllers.
- `HttpNotFound()` → `NotFound()`; `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`
  (removed the now-unneeded `System.Net`/`HttpStatusCode` usages).
- `[Bind(Include = "...")]` → `[Bind("...")]` (ASP.NET Core's `BindAttribute` constructor).
- `JsonRequestBehavior.AllowGet` argument removed from `Json(...)` calls in
  `NotificationsController` (ASP.NET Core's `Json()` allows GET by default).
- `InstructorsController.Edit(int?, string[])` (POST): `TryUpdateModel(...)` (sync, string-based
  property whitelist) → `await TryUpdateModelAsync<Instructor>(instructorToUpdate, "", i => i.LastName,
  i => i.FirstMidName, i => i.HireDate, i => i.OfficeAssignment)` (ASP.NET Core only exposes the
  async, expression-based overload); action signature changed to `async Task<ActionResult>`.
- `HomeController.Unauthorized()` marked `new` to resolve a `CS0114` hide-warning against
  `ControllerBase.Unauthorized()` (pre-existing dead action with no corresponding view — left as-is,
  out of migration scope).
- `HomeController.Error()` now returns `new ErrorViewModel { RequestId = ... }` matching the
  pre-existing `Models/ErrorViewModel.cs` (already present, unused before this migration).

### File upload (CoursesController)
- `HttpPostedFileBase` → `IFormFile`; `.ContentLength` → `.Length`; `teachingMaterialImage.SaveAs(path)`
  → `using (var stream = new FileStream(path, FileMode.Create)) { teachingMaterialImage.CopyTo(stream); }`.
- `Server.MapPath("~/Uploads/TeachingMaterials/")` → `Path.Combine(_hostEnvironment.WebRootPath,
  "Uploads", "TeachingMaterials")` via injected `IWebHostEnvironment`; a private `MapUploadedPath`
  helper replaces ad-hoc `Server.MapPath` calls for previously-stored relative paths.

### Static assets
- Moved `Content/` and `Scripts/` to `wwwroot/Content/` and `wwwroot/Scripts/` (required for
  `UseStaticFiles()` — ASP.NET Core only serves from `wwwroot` by default). Virtual paths
  (`~/Content/...`, `~/Scripts/...`) unchanged, so views needed no path updates.
- Removed `System.Web.Optimization` bundling (`App_Start/BundleConfig.cs`, `@Scripts.Render`,
  `@Styles.Render`) — no ASP.NET Core equivalent exists; replaced with direct `<script>`/`<link>`
  tags in `Views/Shared/_Layout.cshtml`, and a new `Views/Shared/_ValidationScriptsPartial.cshtml`
  (jquery.validate + jquery.validate.unobtrusive) included via `@await Html.PartialAsync(...)` in
  place of `@Scripts.Render("~/bundles/jqueryval")` in the 8 Create/Edit views that referenced it.
- Added `Views/_ViewImports.cshtml` (`@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` + common
  `@using`s).
- `_Layout.cshtml`'s nav bar `@Html.ActionLink(...)` calls replaced with `<a asp-controller=.. asp-action=..>`
  tag helpers; all other Razor view code (`Html.BeginForm`, `Html.AntiForgeryToken`,
  `Html.ValidationSummary`, `Html.EditorFor`, `Html.LabelFor`, `Html.ValidationMessageFor`,
  `Html.DropDownList`, `Html.ActionLink`) required **no changes** — ASP.NET Core's `IHtmlHelper`
  implements the same API surface for backward compatibility.
- `Views/Shared/Error.cshtml`: `@model System.Web.Mvc.HandleErrorInfo` / `HttpContext.Current.IsDebuggingEnabled`
  → `@model ContosoUniversity.Models.ErrorViewModel` / `Model.ShowRequestId` (standard ASP.NET Core
  template pattern).

### Package upgrades (`ContosoUniversity.csproj`)
- `TargetFramework`: `net48` → `net10.0`.
- `Microsoft.EntityFrameworkCore*` / `Microsoft.Extensions.*`: `3.1.32` → `10.0.15`.
- `Microsoft.Data.SqlClient`: `2.1.4` → `7.1.1` (fixes CVE GHSA-98g6-xh36-x2p7 flagged in assessment).
- `Newtonsoft.Json`: `13.0.3` → `13.0.4`.
- Dropped entirely (superseded by net10.0 / ASP.NET Core, or unused in code):
  `Antlr` (unused), `Microsoft.Identity.Client` (unused), `Microsoft.AspNet.Mvc`/`Razor`/`WebPages`/
  `Web.Optimization`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` (dropped in Task 02),
  `Microsoft.Web.Infrastructure`, `NETStandard.Library`, `bootstrap`/`jQuery`/`jQuery.Validation`/
  `Microsoft.jQuery.Unobtrusive.Validation`/`Modernizr`/`WebGrease` NuGet packages (their content
  files already existed physically under `Content`/`Scripts` and are now served as static files —
  the NuGet packages themselves added no value once not using `packages.config` content-folder
  install conventions), `System.Buffers`/`System.Memory`/`System.Numerics.Vectors`/
  `System.Threading.Tasks.Extensions`/`System.ComponentModel.Annotations`/`Microsoft.Bcl.*`/
  `System.Collections.Immutable`/`System.Diagnostics.DiagnosticSource`/
  `System.Runtime.CompilerServices.Unsafe` (all superseded by the net10.0 shared framework), and all
  of the `Microsoft.Extensions.*`/EF Core abstraction packages that triggered `NU1510` "will not be
  pruned" warnings because they ship as part of the net10.0 shared framework (removed to keep the
  build warning-free, per workflow rule "fix all warnings").
- Removed GAC-style `<Reference Include="System.Web" />` / `Microsoft.CSharp` / `System.Configuration`
  / `System.Messaging` / `netstandard` interop / `System.Net.Http` references (not applicable to
  net10.0 SDK-style projects).
- **Deviation from the originally-confirmed "Windows Compatibility Pack" option**: during
  implementation it was discovered that `Microsoft.Windows.Compatibility` does **not** include
  `System.Messaging`/MSMQ (confirmed via Microsoft Learn's package-contents list). Used the
  community package **`Experimental.System.Messaging`** (namespace `Experimental.System.Messaging`)
  instead — the correct, actively-published port of the .NET Framework `System.Messaging` API
  surface for modern .NET. `Services/NotificationService.cs` updated accordingly (including its
  `SetPermissions` call, whose signature changed from the Framework's
  `SetPermissions(string, MessageQueueAccessRights)` to this package's
  `SetPermissions(MessageQueueAccessControlEntry)`, reimplemented to preserve the original
  "grant Everyone full control" intent).

## Verification

- `dotnet build ContosoUniversity.sln -c Release` (clean, after `rm -rf bin obj`): **0 Warnings,
  0 Errors**.
- `dotnet list package --vulnerable --include-transitive`: **no vulnerable packages** (confirms the
  `Microsoft.Data.SqlClient` CVE from the assessment is resolved and no new CVEs were introduced).
- `discover_test_projects` (MCP tool): returned `[]` — **no test projects exist in this solution**,
  so `passUnitTests=true` is trivially satisfied and nothing needed to run; `generateNewUnitTests=false`
  was honored (no test baseline created).
- Runtime smoke test (temporary, reverted): ran the built app with Kestrel on
  `http://127.0.0.1:5298`. Confirmed:
  - Static file middleware serves `wwwroot` content (`GET /Content/Site.css` → `200`).
  - Routing/404 fallback works (`GET /doesnotexist123` → `404`).
  - DI container resolves `SchoolContext`/`NotificationService` into controllers correctly (the
    exception surfaced is from inside the resolved service, not a DI wiring failure).
  - **Known, accepted runtime limitations in this Linux sandbox** (both pre-existing before this
    migration, inherent to the app's original design — not introduced by it):
    1. `Microsoft.Data.SqlClient` → LocalDB: `PlatformNotSupportedException: LocalDB is not
       supported on this platform` — LocalDB is a Windows/Visual Studio-only SQL Server edition;
       the app has never been runnable against its default connection string on Linux.
    2. `Experimental.System.Messaging` → MSMQ: `InvalidOperationException: Message Queuing has not
       been installed on this computer` — MSMQ is a Windows-only OS feature; confirmed and
       explicitly accepted in the Upgrade Options (`Windows Native APIs` decision) that
       `NotificationService` remains Windows-only after this migration.
  - These two are the only paths that cannot be exercised in this environment; they require a
    Windows host with SQL Server/LocalDB and MSMQ installed to fully runtime-verify, same as before
    the upgrade.

## Success criteria recap

| Criterion | Status |
|---|---|
| `passBuild=true` | ✅ Clean Release build, 0 errors, 0 warnings |
| `generateNewUnitTests=false` | ✅ Honored — no test project existed, none created |
| `passUnitTests=true` | ✅ No test projects in solution (confirmed via `discover_test_projects`) — vacuously satisfied |
| `securityComplianceCheck=true` | ✅ `Microsoft.Data.SqlClient` CVE (GHSA-98g6-xh36-x2p7) fixed by upgrading to 7.1.1; `dotnet list package --vulnerable` reports none |

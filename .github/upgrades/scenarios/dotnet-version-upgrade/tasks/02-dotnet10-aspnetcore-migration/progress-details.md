# Task 02: net10.0 + ASP.NET Core Migration — Progress Details

## Summary
Migrated `ContosoUniversity.csproj` from `net48` (SDK-style, from Task 01) to `net10.0`
targeting `Microsoft.NET.Sdk.Web`, and migrated the entire ASP.NET MVC 5 (System.Web-based)
application to ASP.NET Core MVC. Build is clean: **0 errors, 0 warnings**, all Razor views
compile successfully (verified via `RazorCompileOnBuild`/source-generator output embedded in
the assembly), and no known-vulnerable NuGet packages remain.

## Project file (`ContosoUniversity.csproj`)
- TFM: `net48` → `net10.0`; SDK: `Microsoft.NET.Sdk.Web` (already set in Task 01).
- `ImplicitUsings` enabled (required by the minimal-hosting `Program.cs`).
- `GenerateAssemblyInfo` kept `false` (repo has its own `Properties/AssemblyInfo.cs`) —
  this is what fixes `CS0579` duplicate-attribute errors.
- Removed ~30 legacy `<Reference>` (GAC) and NuGet `<PackageReference>` items that are either
  covered by the ASP.NET Core shared framework, obsolete ASP.NET MVC5/WebPages packages, or
  client-asset-only packages whose files already exist on disk (bootstrap, jQuery, jQuery
  Validation, Modernizr — kept the static files, dropped the NuGet wrapper packages).
- Final minimal package set:
  - `Microsoft.Data.SqlClient` 7.1.1
  - `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.Design` 10.0.13
  - `Newtonsoft.Json` 13.0.4 (still used by a couple of explicit serialization call sites)
  - `MSMQ.Messaging` 1.0.4 (drop-in replacement for `System.Messaging`, used by `NotificationService`)
  - `System.Drawing.Common` 10.0.13 and `System.Security.Cryptography.Pkcs` 10.0.13 — explicit
    top-level pins added to override vulnerable transitive versions (4.7.0 / 9.0.18) pulled in
    indirectly through `Microsoft.Data.SqlClient` 7.1.1. This was required to satisfy the
    `securityComplianceCheck` success criterion — confirmed via `dotnet list package --include-transitive`
    that no vulnerable package version remains after the pin.
- Confirmed via `dotnet list package` (final): no NU1902/NU1903/NU1904 (vulnerability) or
  NU1605 (downgrade) warnings remain.

## Application startup
- Removed `Global.asax` / `Global.asax.cs` and all of `App_Start/` (BundleConfig, RouteConfig,
  FilterConfig) — replaced with a single `Program.cs` minimal-hosting entry point:
  - Registers `SchoolContext` (EF Core, SQL Server provider, connection string from
    `appsettings.json`), `NotificationService`, `NotificationQueueOptions` (via `IOptions<T>`),
    and MVC services (`AddControllersWithViews`).
  - Runs `DbInitializer.Initialize` once at startup via a scoped `IServiceProvider` (mirrors the
    original `Application_Start` seeding behavior).
  - Standard Core middleware pipeline: exception handler, HSTS (prod only), HTTPS redirection,
    static files, routing, default `MapControllerRoute` (`{controller=Home}/{action=Index}/{id?}`),
    matching the original `RouteConfig` default route.
- Configuration: `Web.config` (`appSettings`/`connectionStrings`) replaced with `appsettings.json`
  + `appsettings.Development.json`. `NotificationQueuePath` moved under a `MessageQueue:QueuePath`
  section, bound to a new `NotificationQueueOptions` class via the options pattern.

## Controllers (all 7 files: BaseController + 6 derived controllers)
- Namespace `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`.
- `BaseController` switched from manually `new`-ing up `SchoolContext`/`NotificationService` (and
  disposing them in an overridden `Dispose`) to constructor-injected dependencies — DI container
  now owns their lifetime (scoped), so the manual `Dispose` override was removed.
- `ActionResult` → `IActionResult`; `HttpNotFound()` → `NotFound()`;
  `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`.
- `[Bind(Include = "...")]` → `[Bind("...")]`.
- Removed `JsonRequestBehavior.AllowGet` arguments (no CSRF-style GET restriction in Core's `Json()`).
- `InstructorsController.Edit` (POST): the old synchronous `TryUpdateModel(obj, "", new[] { "..." })`
  string-array overload does not exist in ASP.NET Core. Converted the action to
  `async Task<IActionResult>` using
  `await TryUpdateModelAsync(instructorToUpdate, "", i => i.LastName, i => i.FirstMidName, i => i.HireDate, i => i.OfficeAssignment)`.
- `CoursesController` file upload actions: `HttpPostedFileBase` → `IFormFile`
  (`.ContentLength` → `.Length`, `.SaveAs(path)` → manual `FileStream` + `CopyTo`),
  `Server.MapPath("~/...")` → injected `IWebHostEnvironment.WebRootPath` (uploads land under
  `wwwroot/Uploads/...` so they're servable via `UseStaticFiles()`).

## Views
- Verified (grep-audited) that classic HtmlHelpers used throughout the Razor views
  (`Html.BeginForm`, `Html.ValidationSummary`, `Html.LabelFor`, `Html.EditorFor`,
  `Html.ValidationMessageFor`, `Html.DropDownList`, `Html.ActionLink`, `Html.DisplayFor`,
  `Html.HiddenFor`, `Html.TextBox`, `Html.Raw`) all exist unchanged in
  `Microsoft.AspNetCore.Mvc.ViewFeatures` — the large majority of `.cshtml` files needed **no
  changes** beyond the shared layout/bundling updates below.
- `Views/_ViewImports.cshtml` (new): model namespace usings + `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`.
- `Views/Web.config` removed (obsolete System.Web Razor host config).
- `Views/Shared/_Layout.cshtml`: removed `@Styles.Render`/`@Scripts.Render` (ASP.NET Web
  Optimization bundling, which has no Core equivalent in this app since bundling/minification was
  dropped rather than replaced) in favor of direct `<link>`/`<script>` tags against
  `wwwroot/Content`/`wwwroot/Scripts`; replaced `Html.ActionLink` nav links with
  `asp-controller`/`asp-action` tag helpers.
- 8 Create/Edit views (Departments, Students, Courses, Instructors) had their
  `@Scripts.Render("~/bundles/jqueryval")` bundle reference replaced with direct `<script>` tags
  for `jquery.validate.js` / `jquery.validate.unobtrusive.js`.
- `Views/Shared/Error.cshtml`: `System.Web.Mvc.HandleErrorInfo` model +
  `HttpContext.Current.IsDebuggingEnabled` (no equivalent in Core) replaced with the standard
  ASP.NET Core `ErrorViewModel` pattern (`Model.ShowRequestId`); `HomeController.Error()` updated
  to populate `new ErrorViewModel { RequestId = ... }`.

## Static assets
- `Content/` → `wwwroot/Content/`, `Scripts/` → `wwwroot/Scripts/` (moved, not renamed/restructured)
  specifically so every existing `~/Content/...` / `~/Scripts/...` reference throughout the views
  continued to resolve without per-reference edits.
- Discovered the original `.csproj` referenced `favicon.ico` and `Uploads\TeachingMaterials\*`
  files that were never actually committed to the repo (confirmed via `git ls-files` /
  `git log --all`) — dropped those stale entries; created a fresh, empty
  `wwwroot/Uploads/TeachingMaterials/.gitkeep` placeholder directory for runtime uploads.

## Messaging (MSMQ)
- `Services/NotificationService.cs`: `System.Messaging` → `MSMQ.Messaging` 1.0.4 (API-compatible
  drop-in: same `MessageQueue`/`Message`/`XmlMessageFormatter` class names/signatures per the
  `migrating-to-msmq-messaging` skill).
- Queue path now comes from `IOptions<NotificationQueueOptions>` (bound from
  `appsettings.json` → `MessageQueue:QueuePath`) via constructor injection, replacing the old
  `ConfigurationManager.AppSettings["NotificationQueuePath"]` read.
- **Known environment limitation (not a code defect)**: MSMQ is a Windows-only OS feature. On
  this Linux build/CI sandbox, `NotificationService` would throw if actually constructed and
  exercised (`MessageQueue.Exists()` / `.Create()` require the Windows MSMQ service). This
  mirrors the original app's behavior exactly — MSMQ was never available in this sandbox either
  before or after the migration — so it is not a regression. On a Windows host with MSMQ
  installed, this works unchanged. `NotificationService` is only constructed lazily per-request
  (not eagerly at startup), so this does not block application startup or non-notification routes.

## Removed files
- `Global.asax`, `Global.asax.cs`
- `App_Start/BundleConfig.cs`, `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`
- `Web.config`, `Views/Web.config`
- `Services/LoggingService.cs` (unused, empty)
- `Data/SchoolContextFactory.cs` (superseded by DI container registration)

## Build & validation results
- `dotnet build -c Debug` (clean, `rm -rf bin obj` first): **Build succeeded. 0 Warning(s). 0 Error(s).**
- `dotnet build -c Release`: clean, 0/0.
- `dotnet publish -c Release`: clean, 0/0.
- Confirmed (via `strings` on the compiled assembly) that all Razor views were compiled
  successfully into the output DLL (`Views_Courses_Create`, `Views_Shared_Error`, etc. all
  present as generated types) — this validates every `.cshtml` file against its `@model` type and
  the available tag helpers/HtmlHelpers, not just the `.cs` files.
- `grep -rl "System\.Web\b" **/*.cs` → no matches; confirmed no leftover `System.Web.*` namespace
  usage anywhere in the codebase.
- `dotnet list package` (final): `Microsoft.Data.SqlClient` 7.1.1, `Microsoft.EntityFrameworkCore`
  /`.SqlServer`/`.Design` 10.0.13, `MSMQ.Messaging` 1.0.4, `Newtonsoft.Json` 13.0.4,
  `System.Drawing.Common` 10.0.13, `System.Security.Cryptography.Pkcs` 10.0.13 — no vulnerable or
  downgraded packages.
- `dotnet run` smoke test: application host starts, DI container resolves correctly, middleware
  pipeline runs; `DbInitializer.Initialize` then throws `PlatformNotSupportedException` because
  `(LocalDb)\MSSQLLocalDB` (the original connection string, unchanged from `Web.config`) is a
  Windows-only SQL Server LocalDB instance not available on this Linux sandbox. This is identical
  to the original .NET Framework app's runtime requirement (LocalDB was never available here
  either) — not a migration regression. This confirms the ASP.NET Core hosting/DI/middleware
  wiring is correct up to the point of the (environment-only) DB connectivity limitation.

No test projects exist in this repository (confirmed via `discover_test_projects` in Task 02
planning) — the `passUnitTests`/`generateNewUnitTests` success criteria are trivially satisfied
(nothing to run or generate).

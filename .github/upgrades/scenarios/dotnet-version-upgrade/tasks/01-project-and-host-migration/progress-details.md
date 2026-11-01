# Progress: 01-project-and-host-migration

> Note: `AppModUpgrade-start_task`/`complete_task` could not be used for tracking because the
> tool's internal plan-parser repeatedly failed with "plan.md exists but could not be parsed
> into tasks ... restore its internal LLM client" across 4+ retries with increasing waits.
> This is an infra-side failure (confirmed not a plan.md formatting issue). Work was executed
> directly against the repository, following plan.md's task-01 scope, and is documented here
> for traceability.

## Summary

Converted ContosoUniversity from ASP.NET MVC 5 / .NET Framework 4.8 to ASP.NET Core MVC on
.NET 10.0, in place, all-at-once.

## Changes made

### Project / host
- Deleted legacy `ContosoUniversity.csproj` (ToolsVersion 15, packages.config, TargetFrameworkVersion v4.8)
  and replaced with an SDK-style `Microsoft.NET.Sdk.Web` project targeting `net10.0`.
- Deleted `packages.config`, `Properties/AssemblyInfo.cs` (SDK generates assembly info), `Global.asax`,
  `Global.asax.cs`, `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`,
  root `Web.config`, `Views/Web.config`.
- Added `Program.cs` (minimal hosting model): `AddControllersWithViews()`, `AddDbContext<SchoolContext>`
  (SQL Server provider, connection string from configuration), `AddScoped<NotificationService>()`,
  static files + routing middleware, default conventional route (`{controller=Home}/{action=Index}/{id?}`),
  exception-handling middleware for non-Development environments, and a startup scope that calls
  `DbInitializer.Initialize(context)` (wrapped in try/catch + logging — mirrors the legacy
  `Application_Start` seeding call without crashing the whole host if the DB is unreachable).
- Added `appsettings.json` (DefaultConnection connection string, NotificationQueuePath) and
  `appsettings.Development.json`, replacing `Web.config`'s `<connectionStrings>`/`<appSettings>`.
  Binding redirects were dropped entirely (not applicable to .NET 10/SDK-style package resolution).
- Moved `Content/` → `wwwroot/Content/` and `Scripts/` → `wwwroot/Scripts/` (git `mv`, history-preserving).
- Added `Views/_ViewImports.cshtml` with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` plus
  common `@using` statements — required for the `asp-*` tag helpers used in views.

### NuGet packages
- `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.Design` → 10.0.14
- `Microsoft.Data.SqlClient` → 7.1.1
- `Newtonsoft.Json` → 13.0.4
- `MSMQ.Messaging` 1.0.4 added (drop-in replacement for `System.Messaging`, builds cross-platform,
  Windows-only at runtime — see Known Limitations)
- `System.Drawing.Common` and `System.Security.Cryptography.Pkcs` pinned to 10.0.14 directly to
  override vulnerable transitive versions pulled in by the above (NU1904/NU1902/NU1903 resolved).
- Dropped all MVC5-only / legacy packages (Microsoft.AspNet.Mvc, Microsoft.AspNet.Razor,
  Microsoft.AspNet.WebPages, Microsoft.AspNet.Web.Optimization, WebGrease, Antlr,
  Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Microsoft.jQuery.Unobtrusive.Validation,
  Microsoft.Web.Infrastructure, NETStandard.Library, Microsoft.Bcl.*) by virtue of the SDK-style
  rewrite (no `packages.config` carried forward).

### Controllers (all `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`)
- `BaseController`: redesigned for constructor DI (`SchoolContext db`, `NotificationService
  notificationService` injected, no more manual `Dispose`/static factory).
- `HomeController`, `StudentsController`, `DepartmentsController`, `NotificationsController`:
  namespace swap, constructor DI added, `HttpNotFound()` → `NotFound()`,
  `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`, `[Bind(Include="...")]`
  → positional `[Bind("...")]`, manual `Dispose` overrides removed (DI manages scoped lifetimes).
  `HomeController.Error()` rewritten to use the standard `ErrorViewModel` (`Views/Shared/Error.cshtml`
  updated to match, no more `HttpContext.Current`). `HomeController.Unauthorized()` renamed to
  `AccessDenied()` to avoid hiding `ControllerBase.Unauthorized()` (dead code path, not referenced
  anywhere; preserved for parity, renamed only to clear the CS0114 warning).
- `NotificationsController`: removed all `JsonRequestBehavior.AllowGet` arguments (not needed in Core).
- `CoursesController`: constructor now also takes `IWebHostEnvironment` (replaces `Server.MapPath`);
  `HttpPostedFileBase` → `IFormFile` (`.Length`/`.CopyTo` replace `.ContentLength`/`.SaveAs`); upload
  validation/size/extension logic preserved as-is.
- `InstructorsController`: `TryUpdateModel(instructorToUpdate, "", new[]{"LastName",...})` converted to
  `await TryUpdateModelAsync(instructorToUpdate, "", i => i.LastName, i => i.FirstMidName, i =>
  i.HireDate, i => i.OfficeAssignment)`; the `Edit` POST action signature changed to
  `async Task<ActionResult>` to support this.

### Services / Data
- `NotificationService`: `System.Messaging` → `MSMQ.Messaging` (namespace-compatible drop-in),
  `ConfigurationManager.AppSettings["NotificationQueuePath"]` → constructor-injected `IConfiguration`.
- Deleted empty `Services/LoggingService.cs` (0 bytes, unused).
- Deleted `Data/SchoolContextFactory.cs` (static ConfigurationManager-based factory) — replaced by
  `Program.cs`'s `AddDbContext<SchoolContext>` DI registration.
- `Data/SchoolContext.cs` / `Data/DbInitializer.cs`: no code changes needed (already EF Core 3.1
  Code-First, DI-friendly `DbContextOptions<SchoolContext>` constructor); only the EF Core package
  version was bumped via the csproj.

### Views (22 `.cshtml` files)
- All `@Html.ActionLink(...)` calls (55 call sites) converted to `<a asp-controller="" asp-action=""
  asp-route-X="">` tag helpers (ActionLink does not exist in ASP.NET Core).
- `_Layout.cshtml` rewritten: `@Styles.Render`/`@Scripts.Render` (ASP.NET bundling, not available in
  Core) replaced with a CDN link for Bootstrap 5.3.3 CSS/JS (matching the `packages.config` version
  that was previously restored from NuGet) plus local static `<link>`/`<script>` tags for
  `Site.css`, `notifications.css`, local jQuery, and `notifications.js`.
- All `@section Scripts { @Scripts.Render("~/bundles/jqueryval") }` blocks (8 Create/Edit views)
  replaced with direct `<script>` tags for `jquery.validate.min.js` /
  `jquery.validate.unobtrusive.min.js`.
- Other HtmlHelpers (`Html.BeginForm`, `Html.LabelFor`, `Html.EditorFor`, `Html.ValidationMessageFor`,
  `Html.ValidationSummary`, `Html.DropDownList`, `Html.DisplayFor`, `Html.TextBox`, `Html.Raw`,
  `Html.AntiForgeryToken`) required no changes — all exist in
  `Microsoft.AspNetCore.Mvc.ViewFeatures`/`Rendering` and compiled as-is.

## Known limitations (environmental, not code defects)
- **MSMQ.Messaging** only functions at runtime on Windows with Message Queuing installed; it
  **compiles** cross-platform (targets netstandard2.0+). On this Linux CI box,
  `NotificationService`'s constructor throws `InvalidOperationException: Message Queuing has not
  been installed on this computer` at runtime — this mirrors the original app's hard dependency on
  MSMQ being present (same failure mode would occur on a Windows box without MSMQ installed).
  No runtime MSMQ verification is possible in this environment; this was explicitly accepted in
  `scenario-instructions.md` (Unsupported API Handling = Fix Inline, see MSMQ section).
- **LocalDB** is not available on Linux, so `DbInitializer.Initialize` (`EnsureCreated()`) cannot
  succeed in this environment either — `Program.cs` now wraps the seeding call in try/catch +
  logging so the host still starts rather than crashing (an improvement over the legacy app's
  unconditional `Application_Start` call, which would have crashed equally hard without LocalDB).
  Verified (manual smoke test) that the host starts, serves static files (HTTP 200 on
  `/Content/Site.css`), and that MVC routing/DI pipeline wiring is correct; home/controller actions
  return 500 only because of the unavailable MSMQ/SQL dependencies described above, not because of
  a code/migration defect.

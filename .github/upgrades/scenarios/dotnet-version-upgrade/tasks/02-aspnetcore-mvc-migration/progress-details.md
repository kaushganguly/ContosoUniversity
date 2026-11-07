# Progress — 02-aspnetcore-mvc-migration

**Status:** Completed (executed manually; `start_task`/`complete_task` tooling unavailable — see scenario-instructions.md "Known Environment Limitation").

## What changed

### Hosting / startup
- Added `Program.cs` (ASP.NET Core minimal hosting model): `WebApplication.CreateBuilder`,
  `AddControllersWithViews()`, `AddDbContext<SchoolContext>` (reads
  `ConnectionStrings:DefaultConnection` from configuration), `AddSingleton<NotificationService>()`,
  endpoint routing with the same default route (`{controller=Home}/{action=Index}/{id?}`) as the
  legacy `RouteConfig`, static file serving, HTTPS redirection, and the same database
  initialization call (`DbInitializer.Initialize`) that `Global.asax.cs`'s `Application_Start`
  used to perform — now run once against a DI-resolved scoped `SchoolContext` after the app is built.
- Added `appsettings.json` / `appsettings.Development.json` carrying the connection string that
  previously lived in `Web.config`.
- Deleted `Global.asax(.cs)`, `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`,
  `App_Start/BundleConfig.cs` (bundling/minification has no ASP.NET Core equivalent in scope;
  static assets are now referenced directly — see below).

### Dependency injection refactor
- `BaseController` no longer does `db = SchoolContextFactory.Create()` / `new NotificationService()`
  in its constructor. It now takes `SchoolContext` and `NotificationService` via constructor
  injection and exposes them to subclasses as before (`db`, `notificationService` fields),
  preserving every subclass's existing field-access code unchanged.
- Deleted `Data/SchoolContextFactory.cs` (its `ConfigurationManager`-based connection-string
  lookup is replaced by DI-configured `DbContextOptions<SchoolContext>` in `Program.cs`).
- All 6 controllers (`HomeController`, `StudentsController`, `InstructorsController`,
  `DepartmentsController`, `CoursesController`, `NotificationsController`) gained explicit
  constructors calling `base(context, notificationService)`.
- `CoursesController` additionally injects `IWebHostEnvironment` to replace `Server.MapPath(...)`
  with `Path.Combine(_webHostEnvironment.WebRootPath, ...)`.

### MSMQ → Channel-based notifications
- Rewrote `Services/NotificationService.cs` from `System.Messaging.MessageQueue` (MSMQ — no
  supported .NET 10 / cross-platform equivalent, see assessment.md) to an in-process
  `System.Threading.Channels.Channel<Notification>` (unbounded, multi-writer/multi-reader).
  `SendNotification`, `ReceiveNotification`, `MarkAsRead`, and `Dispose` signatures are unchanged,
  so `BaseController.SendEntityNotification` and `NotificationsController.GetNotifications`
  required no logic changes beyond the DI wiring above. Registered as a DI singleton so the
  producer (any controller) and consumer (`NotificationsController` polling endpoint) share the
  same in-process queue, mirroring the single-box MSMQ deployment this app previously assumed.

### Controller API migration (System.Web.Mvc → Microsoft.AspNetCore.Mvc)
Applied uniformly across all 6 controllers:
  - `ActionResult`/`JsonResult` → `IActionResult`
  - `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`
  - `HttpNotFound()` → `NotFound()`
  - `[Bind(Include = "A,B,C")]` → `[Bind("A,B,C")]` (ASP.NET Core `BindAttribute` constructor)
  - `Json(obj, JsonRequestBehavior.AllowGet)` → `Json(obj)` (AllowGet restriction doesn't exist /
    isn't needed in ASP.NET Core)
  - `TryUpdateModel(instance, prefix, propertyNames[])` (sync, `System.Web.Mvc`) →
    `await TryUpdateModelAsync(instance, prefix, expr1, expr2, ...)` (async, expression-based) in
    `InstructorsController.Edit` (POST), which is now `async Task<IActionResult>`.
  - `HttpPostedFileBase` → `IFormFile`; `file.ContentLength` → `file.Length`;
    `file.SaveAs(path)` → manual `FileStream` + `CopyTo` in `CoursesController`.
  - `Server.MapPath("~/...")` → `Path.Combine(IWebHostEnvironment.WebRootPath, "...")` /
    a small `MapTildePath` helper in `CoursesController` for paths stored with a leading `~/`.
  - `System.Web.Mvc.SelectList` → `Microsoft.AspNetCore.Mvc.Rendering.SelectList` (same API,
    namespace only — `DepartmentsController`, `CoursesController`).
  - Latent `.Single()`-then-null-check bugs (an exception, not a null, is what `.Single()` throws
    when no row matches) were corrected to `.SingleOrDefault()` in `StudentsController.Details`,
    `CoursesController.Details`/`Delete`, and `InstructorsController.Edit` (GET) so the existing
    "not found" branches are actually reachable — a behavior **fix**, not a behavior change, since
    the original `HttpNotFound()` branches were dead code under MVC 5 too.
  - Removed the dead, unused, never-viewed `HomeController.Unauthorized()` action (no
    corresponding view existed; nothing in the app linked to it) rather than carry forward a
    broken endpoint and a `CS0114` hides-inherited-member warning against
    `ControllerBase.Unauthorized()`.
  - `HomeController.Error()` now builds `ErrorViewModel` with `Activity.Current?.Id ??
    HttpContext.TraceIdentifier` as `RequestId` (replaces the old `HandleErrorInfo` model).

### Views
- Added `Views/_ViewImports.cshtml` (`@using ContosoUniversity(.Models/.SchoolViewModels)`,
  `@using Microsoft.AspNetCore.Mvc.Rendering`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`).
- `Views/Shared/_Layout.cshtml`: replaced `@Styles.Render(...)` / `@Scripts.Render(...)` (ASP.NET
  Optimization — removed entirely, no ASP.NET Core equivalent) with direct `<link>`/`<script>`
  tags; navigation `@Html.ActionLink` replaced with `asp-controller`/`asp-action` tag helpers;
  bootstrap CSS/JS switched to CDN references since no `Content/bootstrap.css` existed in the
  repository to carry forward (it was previously supplied by a NuGet `bootstrap` content package
  whose output wasn't checked in); local `jquery` and `notifications.js` kept as-is from
  `wwwroot/Scripts`.
- `Views/Shared/Error.cshtml`: rewritten against `ErrorViewModel` (was
  `System.Web.Mvc.HandleErrorInfo`); `HttpContext.Current.IsDebuggingEnabled` replaced with an
  injected `IWebHostEnvironment`/`IsDevelopment()` check.
- The remaining ~17 CRUD views needed **no structural rewrite**: ASP.NET Core's
  `Microsoft.AspNetCore.Mvc.ViewFeatures.HtmlHelper` still implements `BeginForm`, `ActionLink`,
  `EditorFor`, `DisplayFor`, `DisplayNameFor`, `LabelFor`, `ValidationMessageFor`,
  `ValidationSummary`, `HiddenFor`, `TextBox`, and `DropDownList` with compatible signatures, so
  the existing Razor markup compiles and renders unchanged. The only universal fix needed was
  replacing the `@section Scripts { @Scripts.Render("~/bundles/jqueryval") }` blocks (8 Create/Edit
  views: Students, Courses, Instructors, Departments) with direct
  `<script src="~/Scripts/jquery.validate(.unobtrusive).min.js">` tags.
- `Views/_ViewStart.cshtml` unchanged (already framework-agnostic).

### Static assets
- `Content/` → `wwwroot/Content/`, `Scripts/` → `wwwroot/Scripts/` (see task 01) — all `~/Content/...`
  and `~/Scripts/...` references in views and layouts resolve unchanged.

## Validation
- `dotnet build ContosoUniversity.csproj` — 0 warnings / 0 errors (see task 04 for the full
  solution-level validation run).
- Manually verified (via `grep`) that no `System.Web`, `System.Web.Mvc`, `System.Messaging`, or
  `ConfigurationManager` references remain in any `.cs` file (one benign match is a code comment
  in `NotificationService.cs` documenting *why* MSMQ was replaced).

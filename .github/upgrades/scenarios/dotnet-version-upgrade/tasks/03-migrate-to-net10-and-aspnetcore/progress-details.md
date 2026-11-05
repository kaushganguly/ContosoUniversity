# Task 03 — Retarget to net10.0 + Migrate off System.Web / ASP.NET Core

## Status: Completed (executed manually — see Known Infrastructure Limitation in scenario-instructions.md)

## Wire Compatibility

See `.github/upgrades/wire-compatibility.md` for the full `migrating-webapi-odata` gate
record. Summary: `NotificationsController`'s two JSON endpoints were evaluated —
**NOT APPLICABLE** (internal-only consumer, same repo, migrated together; no OData/Atom
involved). As a defense-in-depth measure the original PascalCase JSON field casing was
preserved anyway via `JsonSerializerOptions.PropertyNamingPolicy = null` in `Program.cs`,
so `Scripts/notifications.js` → `wwwroot/js/notifications.js` keeps working unmodified.

## Key discovery: MSMQ (System.Messaging) has no .NET 10 equivalent

`Services/NotificationService.cs` used `System.Messaging.MessageQueue` (MSMQ), which is
Windows-only and has **no supported replacement on .NET 10 / ASP.NET Core** (not just a
cross-platform/Linux concern — there is no official `System.Messaging` package for any
modern .NET target). This is an unavoidable architectural change, not an optional
API-compatibility nuance.

Per the repository's `migrate-msmq-to-azure-service-bus` skill (approved target:
Azure Service Bus, single queue, Managed Identity auth), rewrote `NotificationService`
to use `Azure.Messaging.ServiceBus` + `Azure.Identity`:
- `ServiceBusClient` registered as a DI singleton in `Program.cs`, authenticated via
  `DefaultAzureCredential()` against `ServiceBus:Namespace` (config value, currently
  empty/placeholder — must be set to `<namespace>.servicebus.windows.net` and the app
  identity granted **Azure Service Bus Data Sender** before this works against a real
  Azure resource; this is an infrastructure/provisioning step outside this code task).
- Queue name read from `ServiceBus:QueueName` config (`appsettings.json`), replacing
  the old `NotificationQueuePath` appSetting — never hardcoded.
- `MessageQueue.Send` → `ServiceBusSender.SendMessageAsync`.
- `MessageQueue.Receive(timeout)` → `ServiceBusReceiver.ReceiveMessageAsync(timeout)` +
  explicit `CompleteMessageAsync` (MSMQ's transactional dequeue semantics approximated
  with Service Bus's peek-lock + complete pattern).
- All call sites converted to async (`SendEntityNotificationAsync`,
  `NotificationsController.GetNotifications/MarkAsRead`, and every controller action
  that raises a notification), since the Service Bus SDK is async-only.

## Project file / SDK

- `TargetFramework` → `net10.0`.
- Enabled `<ImplicitUsings>enable</ImplicitUsings>` (needed for the `WebApplication`
  top-level-statement global usings in `Program.cs`).
- Removed all `<Reference>` items (System.Web.*, System.Messaging, System.Data,
  System.Drawing, System.EnterpriseServices, netstandard, etc.) — none apply to
  `net10.0`/ASP.NET Core.
- Removed packages with no place in ASP.NET Core: `Microsoft.AspNet.Mvc`,
  `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
  `Microsoft.AspNet.Web.Optimization`, `WebGrease`, `NETStandard.Library`,
  `Microsoft.Bcl.AsyncInterfaces`, `Microsoft.Bcl.HashCode`,
  `Microsoft.Web.Infrastructure`, `Antlr`, `Microsoft.Identity.Client` (unused),
  `Microsoft.Data.SqlClient.SNI.runtime` (obsolete, folded into SqlClient 7.x),
  and the explicit `Microsoft.Extensions.*` 3.1.32 packages (now implicitly provided by
  the ASP.NET Core shared framework / pulled transitively by EF Core — no longer need
  pinning). Also dropped the "content-package" style front-end libraries
  (`bootstrap`, `jQuery`, `jQuery.Validation`, `Microsoft.jQuery.Unobtrusive.Validation`,
  `Modernizr`) as `PackageReference`s — their only purpose was delivering static assets
  via NuGet's legacy `content/` convention, which does not apply to SDK-style/Core;
  the actual files are now committed directly under `wwwroot/`.
- Added: `Azure.Messaging.ServiceBus` 7.18.4, `Azure.Identity` 1.13.2 (MSMQ replacement,
  per `migrate-msmq-to-azure-service-bus` skill), pinned `System.Security.Cryptography.Pkcs`
  10.0.14 directly (resolves NU1902/NU1903 advisories on the 9.0.18 version pulled in
  transitively by `Microsoft.Data.SqlClient` 7.1.1 — see Package Updates below).

## Package version updates (security + target-framework compatibility)

| Package | Old | New | Reason |
|---|---|---|---|
| Microsoft.Data.SqlClient | 2.1.4 | 7.1.1 | NU1903 high-severity CVE fixed; net10.0 support |
| Microsoft.EntityFrameworkCore(.SqlServer/.Tools) | 3.1.32 | 10.0.14 | net10.0 support |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | latest stable for net10.0 (still used by `NotificationService` to (de)serialize Service Bus message bodies) |
| System.Security.Cryptography.Pkcs | (transitive) 9.0.18 | 10.0.14 (pinned direct) | NU1902/NU1903 advisories |

## Entry point / host

- Deleted `Global.asax` / `Global.asax.cs`; added `Program.cs` using the minimal
  `WebApplication` hosting model.
- `Application_Start` → `Program.cs` top-level statements:
  `AreaRegistration.RegisterAllAreas()` — removed (no areas in this app; ASP.NET Core
  has no area-registration step, folder-based areas are auto-discovered).
  `RouteConfig.RegisterRoutes` → `app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")`
  (the only route defined; `routes.IgnoreRoute("{resource}.axd/{*pathInfo}")` dropped —
  `.axd` handlers don't exist in Core, nothing to ignore).
  `FilterConfig.RegisterGlobalFilters` → the only global filter was `HandleErrorAttribute`,
  superseded by `app.UseExceptionHandler("/Home/Error")` (non-development environments)
  — standard ASP.NET Core equivalent.
  `BundleConfig.RegisterBundles` → removed; bundling replaced by static files served
  directly from `wwwroot/css` and `wwwroot/js` (see Static Assets below).
  `InitializeDatabase()` → preserved almost verbatim as a `using (var scope = ...)` block
  at the end of `Program.cs`, resolving `SchoolContext` from DI and calling
  `DbInitializer.Initialize(context)` — same `EnsureCreated()` + seed behavior as before.
- Deleted `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`.

## Configuration

- `Web.config` `<connectionStrings>`/`<appSettings>` → `appsettings.json` /
  `appsettings.Development.json`.
- `ConnectionStrings:DefaultConnection` copied as-is (still LocalDB — changing the
  database target was not in this task's scope; see Known Limitations below).
- Dropped `webpages:Version`, `webpages:Enabled`, `ClientValidationEnabled`,
  `UnobtrusiveJavaScriptEnabled` — these are System.Web/ASP.NET-WebPages-specific
  switches with no Core equivalent; Core MVC's client-side unobtrusive validation is
  always enabled by default, so no replacement setting is needed.
- `NotificationQueuePath` → `ServiceBus:QueueName` (see MSMQ section above).
- Deleted `Web.Debug.config` / `Web.Release.config` (XML config transforms have no
  place in Core; `appsettings.Development.json` is the equivalent mechanism — already
  created, currently just adjusts log levels since there was nothing else
  environment-specific to carry over).
- Deleted `Web.config` and `Views/Web.config` (both System.Web-specific).

## Dependency injection

- `SchoolContext` registered via `builder.Services.AddDbContext<SchoolContext>(...)`
  reading the connection string from `IConfiguration` — replaces
  `SchoolContextFactory.Create()` (deleted; it read from `ConfigurationManager`, which
  no longer exists) and `BaseController`'s old manual `new SchoolContextFactory.Create()`
  / `new NotificationService()` construction.
- `NotificationService` registered as a scoped service (depends on the singleton
  `ServiceBusClient` + `IConfiguration`).
- `BaseController` now takes `SchoolContext` and `NotificationService` via constructor
  injection; every derived controller (`Home`, `Students`, `Courses`, `Departments`,
  `Instructors`, `Notifications`) got an explicit constructor forwarding to `base(...)`.
  `CoursesController` additionally injects `IWebHostEnvironment` (replaces
  `Server.MapPath`, see Controllers below).
- Removed the manual `Dispose(bool)` overrides that disposed `db`/`notificationService`
  in `BaseController` and several controllers — the DI container now owns and disposes
  these scoped services at the end of each request automatically.

## Controllers

All 6 non-abstract controllers (`HomeController`, `NotificationsController`,
`CoursesController`, `DepartmentsController`, `InstructorsController`,
`StudentsController`) + `BaseController`:
- Namespace `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc` (kept `Controller` base class
  throughout — this is an MVC app, not WebAPI, so no `ApiController`/`ControllerBase`
  switch was needed).
- `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`.
- `HttpNotFound()` → `NotFound()`.
- `System.Web.Mvc.SelectList` → `Microsoft.AspNetCore.Mvc.Rendering.SelectList` (same
  type name/usage, different namespace).
- `[Bind(Include = "...")]` → `[Bind("...")]` (ASP.NET Core's `BindAttribute` takes the
  property list as a constructor argument, not a named `Include` property).
- `CoursesController`: `HttpPostedFileBase teachingMaterialImage` → `IFormFile`;
  `.ContentLength` → `.Length`; `.SaveAs(path)` → `await CopyToAsync(stream)` (actions
  made `async Task<ActionResult>`); `Server.MapPath("~/...")` → a small
  `ResolveAppRelativePath` helper built on the injected `IWebHostEnvironment.WebRootPath`
  (preserves the same `~/Uploads/...` virtual-path convention used elsewhere in the app).
- `InstructorsController.Edit`: `TryUpdateModel(model, prefix, string[] propertyNames)`
  (removed from ASP.NET Core) → `await TryUpdateModelAsync(model, prefix, expr1, expr2, ...)`
  with strongly-typed property expressions; action made `async Task<ActionResult>`.
- All actions that call `SendEntityNotification(Async)` made `async Task<ActionResult>`
  and `await` the call (required since `NotificationService` is now Service-Bus/async).
- `HomeController.Unauthorized()` (an action returning a custom view, unrelated to
  `ControllerBase.Unauthorized()` which returns HTTP 401) now declared `new` to resolve
  the member-hiding warning without changing its behavior.

## Views / static assets

- Views required **very little change** — ASP.NET Core's `IHtmlHelper` retains
  `ActionLink`, `BeginForm`, `DisplayFor`, `EditorFor`, `LabelFor`,
  `ValidationMessageFor`, `ValidationSummary`, `DropDownList`, etc. for backward
  compatibility, so all 22 Razor views (EF-scaffolded CRUD forms) compiled unchanged
  apart from bundling references.
- Added `Views/_ViewImports.cshtml` (did not exist before) importing
  `ContosoUniversity`/`ContosoUniversity.Models`/`ContosoUniversity.Models.SchoolViewModels`
  namespaces (needed for `PaginatedList<T>` and view-model types used without a fully
  qualified name) and the built-in Tag Helpers.
- `Views/Shared/Error.cshtml`: removed `@model System.Web.Mvc.HandleErrorInfo` and the
  `HttpContext.Current.IsDebuggingEnabled`-gated exception-details block (no Core
  equivalent / no longer wired up since `UseExceptionHandler` doesn't pass a
  `HandleErrorInfo` model) — now a simple static error page matching
  `app.UseExceptionHandler("/Home/Error")` in `Program.cs`.
- Replaced all `@Scripts.Render(...)` / `@Styles.Render(...)` calls (9 files) with
  direct `<script>`/`<link>` tags pointing at `~/js/...` / `~/css/...`.
- Moved static assets from `Content/`/`Scripts/` into `wwwroot/css` and `wwwroot/js`:
  - Files that physically existed in the repo (jQuery, jQuery Validate, Modernizr,
    Bootstrap JS, Respond.js, `Site.css`, `notifications.css`, `notifications.js`) were
    copied as-is.
  - `Content/bootstrap.css`/`bootstrap.min.css` (+ `.map` files) did **not** physically
    exist in the repo despite being referenced by the old `BundleConfig`/csproj — they
    were only ever materialized by the legacy NuGet `bootstrap` package's `content/`
    folder convention at install time, which never applies to SDK-style/`PackageReference`
    projects. Sourced the actual files from the `bootstrap` 5.3.3 NuGet package's modern
    `contentFiles/any/any/wwwroot/css/` convention folder in the local package cache and
    committed them directly to `wwwroot/css/`.
  - `favicon.ico` moved to `wwwroot/`.
  - Deleted the original `Content/` and `Scripts/` folders once fully migrated.
- `app.UseStaticFiles()` added to `Program.cs` pipeline.

## Verification

- `dotnet build ContosoUniversity.csproj` / `ContosoUniversity.sln` →
  **Build succeeded, 0 warnings, 0 errors**, targeting `net10.0`.
- Confirmed via repo-wide search: no remaining references to `System.Web.*`,
  `System.Messaging`, `ConfigurationManager`, `HttpPostedFileBase`,
  `JsonRequestBehavior`, or `HttpContext.Current` in any `.cs`/`.cshtml` file (only
  explanatory code comments mention these names, as migration context).
- `dotnet run` smoke test: app host starts, DI container composes successfully,
  reaches `DbInitializer.Initialize()` and fails there with
  `PlatformNotSupportedException: LocalDB is not supported on this platform` — **this
  is a pre-existing environment limitation, not a regression**: the original app's
  connection string already targeted `(LocalDB)\MSSQLLocalDB`, which only ever worked
  on Windows/Visual Studio; this Linux CI agent could not have run the original
  Framework app against this DB either. No change to the connection string was in
  scope for this task. See Known Limitations below.

## Known Limitations / Deferred Items (out of this task's scope)

- **LocalDB connection string**: still points at `(LocalDB)\MSSQLLocalDB`, which does
  not work outside Windows. Not changed here — switching to a cross-platform SQL target
  (e.g. Azure SQL, SQL Server container) is a separate decision; the `migrate-localdb-to-azure-sql`
  skill is available in this repo if/when that migration is requested.
- **Azure Service Bus namespace**: `ServiceBus:Namespace` in `appsettings.json` is
  currently empty; `Program.cs` falls back to a placeholder host name so DI composition
  succeeds at build/startup time, but sending/receiving notifications will not work
  until a real namespace is provisioned, configured, and the app's managed identity is
  granted `Azure Service Bus Data Sender` (infrastructure/provisioning concern, not code).
- **No test project exists** in the solution — "pass unit tests" success criterion has
  no suite to execute against (see task 04 for how this is recorded).

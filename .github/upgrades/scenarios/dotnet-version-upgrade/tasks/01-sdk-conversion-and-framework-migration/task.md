# Task 01: Prerequisites, SDK-style conversion, and full migration to ASP.NET Core MVC (net10.0)

## Objective
Convert `ContosoUniversity.csproj` from legacy (non-SDK-style, `packages.config`, `TargetFrameworkVersion=v4.8`)
ASP.NET MVC 5 / System.Web to an SDK-style (`Microsoft.NET.Sdk.Web`) ASP.NET Core MVC project targeting
`net10.0`, with all code, configuration, and static assets migrated accordingly.

## Wire-Contract Gate (migrating-webapi-odata)
**Result: NOT APPLICABLE.**
- No OData packages, no `ODataEntityTypeSerializer`, no Atom formatters anywhere in the codebase.
- Only JSON-returning endpoints: `NotificationsController.GetNotifications()` / `MarkAsRead()`.
  Evidence: sole consumer is `Scripts/notifications.js` (`fetch('/Notifications/GetNotifications', ...)`),
  same deployable, no external API docs, no contract tests, no repository hint requiring shape
  preservation. This is an in-place rewrite — both client and server are migrated together in this task,
  so there is no cross-host wire contract to preserve.
- All other actions return Razor `View()` (HTML) or redirects — not wire contracts in the OData/JSON
  pinned-shape sense.
- Proceeding with direct migration (no YARP/preservation host needed).

## Research Findings (confirmed against repo, 2026-10-21)

### Project
- Single project: `ContosoUniversity.csproj` — legacy `ToolsVersion="15.0"`, `<Import ... Microsoft.CSharp.targets>`
  style, `packages.config` present (44 packages), `TargetFrameworkVersion=v4.8`.
- No test projects in the solution.
- No third-party DI container, no third-party logging framework, no OWIN/Katana, no HttpModules/HttpHandlers,
  no FormsAuthentication/Identity/Membership/Windows auth — confirmed via grep across the repo.
- Already on **EF Core 3.1.32** (not EF6) — only needs a version bump, not an EF6→EF Core migration.

### Controllers (6, all `: BaseController` → `System.Web.Mvc.Controller`)
| Controller | LOC | Key APIs needing migration |
|---|---|---|
| HomeController | 47 | plain views, LINQ group-by — no Core-specific issues |
| StudentsController | 232 | `HttpStatusCodeResult`→`StatusCode`, `HttpNotFound()`→`NotFound()`, `[Bind(Include=...)]`→`[Bind("...")]`, paging via `PaginatedList<T>` |
| CoursesController | 263 | `HttpPostedFileBase`→`IFormFile`, `Server.MapPath`→`IWebHostEnvironment`, file upload/delete logic, `[Bind(Include=...)]` |
| DepartmentsController | 176 | `DbUpdateConcurrencyException` handling (RowVersion/concurrency) — logic is EF Core-compatible as-is |
| InstructorsController | 261 | `TryUpdateModel(model, prefix, includes[])` → `TryUpdateModelAsync<T>(model, prefix, includes[])` (must make action `async Task<ActionResult>`), `[Bind(Include=...)]` |
| NotificationsController | 65 | `JsonResult`/`Json(...)` with `JsonRequestBehavior.AllowGet` → Core `Json()`/`Ok()` (no behavior flag needed in Core — GET JSON works by default) |
| BaseController (abstract) | 48 | holds `SchoolContext db` + `NotificationService notificationService` constructed with `new` — must switch to constructor DI (`SchoolContext`, `NotificationService` injected), remove manual `Dispose` plumbing (DI container disposes scoped services) |

### Data layer
- `Data/SchoolContext.cs` — EF Core `DbContext`, TPH inheritance for `Person`→`Student`/`Instructor`, composite
  key for `CourseAssignment`, standard `OnModelCreating` — fully portable, only package version changes.
- `Data/SchoolContextFactory.cs` — uses `ConfigurationManager.ConnectionStrings` (`System.Configuration`) —
  must be replaced; will be superseded by `AddDbContext` + `IConfiguration` registration in `Program.cs`, and
  `SchoolContextFactory` deleted (no longer needed with proper DI).
- `Data/DbInitializer.cs` — `context.Database.EnsureCreated()` plus seed data — called from `Application_Start`
  today; must run once at `Program.cs` startup (via a scoped `IServiceScope`).

### Services
- `Services/NotificationService.cs` — **MSMQ (`System.Messaging`)** — Windows-only, no .NET 10 equivalent,
  not available on Linux. **Decision (per confirmed Windows Native APIs option = No Compatibility Pack):**
  replace with an in-process queue built on `System.Threading.Channels` (`Channel<Notification>`), registered
  as a **singleton** service via DI (`INotificationService` interface + `ChannelNotificationService`
  implementation), preserving the existing public method surface (`SendNotification(...)`,
  `ReceiveNotification()`, `MarkAsRead(int)`) so `BaseController` / `NotificationsController` need no logic
  changes beyond DI injection. `ReceiveNotification()` becomes a non-blocking `TryRead` (previously blocked up
  to 1s on MSMQ `Receive`); `NotificationsController.GetNotifications()` already loops reading up to 10
  messages, which maps directly to repeated `TryRead`.

### Configuration (`Web.config`)
- `connectionStrings`: `DefaultConnection` → LocalDB connection string → move to `appsettings.json`
  `ConnectionStrings:DefaultConnection` (trivial/auto-migrate case — no custom config sections).
- `appSettings`: `webpages:Version`, `webpages:Enabled`, `ClientValidationEnabled`,
  `UnobtrusiveJavaScriptEnabled` (all MVC5/WebPages-specific — dropped, no Core equivalent needed),
  `NotificationQueuePath` (dropped — no longer needed with in-process channel queue, or kept as a no-op
  setting for documentation purposes only).
- `runtime/assemblyBinding` binding redirects: all removed (not used/needed under modern .NET — no GAC,
  no binding redirect model).

### Hosting / startup
- `Global.asax` / `Global.asax.cs` → replaced by `Program.cs` minimal hosting model:
  `AreaRegistration.RegisterAllAreas()` → not needed (no areas in use); `RouteConfig` → `app.MapControllerRoute`
  default route (`{controller=Home}/{action=Index}/{id?}`); `FilterConfig` → `options.Filters.Add(new
  HandleErrorAttribute())` is obsolete in Core — replaced by the default developer/production exception
  handling middleware; `BundleConfig` → removed, replaced by static files + direct `<script>/<link>` tags.
- `App_Start/RouteConfig.cs`, `FilterConfig.cs`, `BundleConfig.cs` → deleted after their behavior is ported.

### Views / static assets
- All views under `Views/*` use `@Html.ActionLink(...)`, `@Scripts.Render(...)`, `@Styles.Render(...)` —
  need conversion to `<a asp-controller="..." asp-action="...">` tag helpers (or keep `Html.ActionLink`,
  which still exists in ASP.NET Core — **decision: keep `Html.ActionLink` calls as-is since the API still
  exists in Core and output is equivalent for this app's simple link cases**, only replace
  `@Scripts.Render`/`@Styles.Render` since those have no Core equivalent) and direct `<script>/<link>` tags.
- `Content/`, `Scripts/` → move to `wwwroot/`. Add `app.UseStaticFiles()`.
- Add `_ViewImports.cshtml` with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` and
  `@using ContosoUniversity.Models` (+ view-model namespaces) for Core Razor views; keep `_ViewStart.cshtml`
  layout reference as-is (same relative path convention works in Core).
- `Views/Web.config` → deleted (Core Razor doesn't use per-folder web.config; its only real purpose,
  `pageBaseType`, is handled by the SDK/_ViewImports instead).

### Packages (packages.config → PackageReference, target net10.0)
- **Dropped** (obsolete, superseded by ASP.NET Core framework/runtime): `Microsoft.AspNet.Mvc`,
  `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization`,
  `Microsoft.Web.Infrastructure`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`,
  `Microsoft.jQuery.Unobtrusive.Validation` (client lib — moves to static assets, not a NuGet package),
  `Antlr`, `WebGrease`, `NETStandard.Library`, and the various `System.*`/`Microsoft.Bcl.*`/
  `Microsoft.Extensions.*` 3.1.32-era compatibility shims that are built into net10.0's BCL.
- **Upgraded**: `Microsoft.EntityFrameworkCore`, `.Abstractions`, `.Relational`, `.SqlServer`, `.Tools` (3.1.32
  → latest net10.0-compatible EF Core version), `Microsoft.Data.SqlClient` (2.1.4 → latest), `Newtonsoft.Json`
  (13.0.3 → latest, kept only if still referenced after `NotificationService` rewrite — check at
  implementation time; ASP.NET Core defaults to `System.Text.Json` for MVC JSON results, so Newtonsoft may
  become unnecessary).
- **Kept as static assets, not NuGet packages**: `bootstrap`, `jQuery`, `jQuery.Validation`, `Modernizr` — these
  already ship as physical files under `Scripts/`/`Content/`; just relocate to `wwwroot/lib/` instead of
  referencing via NuGet content packages.

## Decomposition
6 controllers > 5 → per `web-controller-migration-units` breakdown hint (MUST), each controller (with its
views) becomes its own subtask. `system-messaging-replacement` (MUST) and `web-bundling-and-static-assets`
(SHOULD) are isolated subtasks. Project/host/DI scaffolding and configuration must land before any controller
subtask so controllers compile against the new DI-based `BaseController`. See `break_down_task` call for the
finalized subtask list and ordering.

# 01-contoso-university-to-net10: Convert ContosoUniversity to SDK-style net10.0 ASP.NET Core MVC

## Description (from plan.md)

Upgrade the single-project `ContosoUniversity` solution from ASP.NET MVC 5 / .NET Framework 4.8
to ASP.NET Core MVC on .NET 10.0, in place. This is a very small solution (1 project, ~2,000 LOC,
24 `.cs` files, no test projects), so prerequisites, SDK-style conversion, TFM upgrade, and the
full ASP.NET Core rewrite are combined into a single task per the All-at-Once adaptation rule for
1-2 project solutions.

Scope includes: converting the legacy `.csproj`/`packages.config` to SDK-style `PackageReference`
format targeting `net10.0`; replacing `Global.asax`/`App_Start/*` with a `Program.cs` minimal
hosting model (configuration, DI, endpoint routing, middleware pipeline, static files); rewriting
all 6 controllers from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`; migrating Razor views off
`@Scripts.Render`/`@Styles.Render` bundling to direct static-asset references under `wwwroot`;
migrating `Web.config` to `appsettings.json`; replacing `System.Messaging` (MSMQ) with
`MSMQ.Messaging`, guarded for non-Windows hosts; bumping EF Core 3.1.32 → net10-compatible version;
replacing `[Bind(Include=...)]` / `TryUpdateModel` / `HttpPostedFileBase` / `Server.MapPath`.

**Done when**: SDK-style, targets `net10.0`, `dotnet build` succeeds with 0 errors/0 warnings, no
`System.Web.*` references remain, views render via ASP.NET Core conventions, config via
`IConfiguration`, notification queue compiles against `MSMQ.Messaging` and app starts without MSMQ
present, no test projects to run.

## Research / Confirmed Inventory (done before code changes)

### Environment constraint confirmed
- `generate_dotnet_upgrade_assessment` / `get_dotnet_upgrade_options` both fail with:
  `Microsoft.WebApplication.targets not found` — this Linux sandbox has no VS web-application
  MSBuild targets. Confirmed `validate_dotnet_sdk_installation` reports a compatible net10 SDK is
  present, so `dotnet build` will work fine **after** the project is converted to SDK-style (SDK
  web projects don't need `Microsoft.WebApplication.targets`).

### Files inventoried (confirmed via direct read, not assumed)
- `ContosoUniversity.csproj` — legacy `ToolsVersion=15.0`, `ProjectTypeGuids` web app guid,
  `TargetFrameworkVersion=v4.8`, `packages.config` reference, large `<Reference>` list of
  `System.Web.*` assemblies.
- `packages.config` — 43 packages (see assessment.md package table).
- `Global.asax` / `Global.asax.cs` — `Application_Start` calls `AreaRegistration.RegisterAllAreas()`,
  `FilterConfig.RegisterGlobalFilters`, `RouteConfig.RegisterRoutes`, `BundleConfig.RegisterBundles`,
  then builds a `DbContextOptionsBuilder<SchoolContext>` from
  `ConfigurationManager.ConnectionStrings["DefaultConnection"]` and calls `DbInitializer.Initialize`.
- `App_Start/RouteConfig.cs` — single conventional route `{controller}/{action}/{id}`, default
  `Home/Index`, plus `IgnoreRoute("{resource}.axd/{*pathInfo}")`.
- `App_Start/FilterConfig.cs` — registers `HandleErrorAttribute` globally only (no custom filters).
- `App_Start/BundleConfig.cs` — 4 script bundles (jquery, jqueryval, modernizr, bootstrap+respond)
  + 1 style bundle (bootstrap.css + site.css). Referenced from `Views/Shared/_Layout.cshtml` via
  `@Styles.Render("~/Content/css")`, `@Scripts.Render("~/bundles/modernizr"|"jquery"|"bootstrap")`.
- `Web.config` — `<connectionStrings DefaultConnection>` (LocalDB EF Core connection),
  `<appSettings>` (`webpages:*`, `ClientValidationEnabled`, `UnobtrusiveJavaScriptEnabled`,
  `NotificationQueuePath`), binding redirects (irrelevant post-migration), `system.web`/
  `system.webServer` sections (irrelevant post-migration).
- `Controllers/BaseController.cs` — abstract base: `protected SchoolContext db` from
  `SchoolContextFactory.Create()`, `protected NotificationService notificationService = new
  NotificationService()` (field initializer — eagerly constructs the MSMQ queue on every
  controller instantiation; must be made defensive/lazy so it doesn't crash the app on hosts
  without MSMQ), `SendEntityNotification` helper, overrides `Dispose`.
- `Controllers/HomeController.cs`, `CoursesController.cs` (263 LOC, file upload via
  `HttpPostedFileBase`/`Server.MapPath` in `Create`/`Edit`/`Delete`), `DepartmentsController.cs`,
  `InstructorsController.cs` (`TryUpdateModel` in `Edit`), `StudentsController.cs`,
  `NotificationsController.cs` (JSON endpoints, `JsonRequestBehavior.AllowGet`) — all standard
  `System.Web.Mvc.Controller` CRUD patterns with `[Bind(Include="...")]`, `[ValidateAntiForgeryToken]`,
  `[HttpPost]`/`[HttpGet]`, `RedirectToAction`, `ActionName("Delete")`.
- `Data/SchoolContext.cs` / `SchoolContextFactory.cs` — already `Microsoft.EntityFrameworkCore`
  (3.1.32), `UseSqlServer`, TPH discriminator (`Person`→`Student`/`Instructor`), composite key
  (`CourseAssignment`), one-to-one (`Instructor`↔`OfficeAssignment`). No EF6/EDMX — version bump only.
- `Services/NotificationService.cs` — `System.Messaging.MessageQueue` via
  `ConfigurationManager.AppSettings["NotificationQueuePath"]`; `Services/LoggingService.cs` is an
  empty file (no content, safe to delete or leave as a stub — not referenced anywhere; confirmed
  via grep, no other file references `LoggingService`).
- `Models/*.cs` — plain POCOs + data annotations; `Notification.cs` has `EntityOperation` enum;
  no `System.Web` dependency in any model.
- `Views/` — `_ViewStart.cshtml`, `Views/Shared/_Layout.cshtml` (bundles, nav), `Web.config` inside
  `Views/` (MVC 5 view-engine registration file, not needed in Core — delete), per-entity
  Index/Details/Create/Edit/Delete views for Courses/Departments/Instructors/Students,
  Home/Index|About|Contact, Notifications/Index. No child actions (`Html.Action`) or custom
  `@helper` blocks found (confirmed via grep across Views/).
- `Scripts/notifications.js` — reads PascalCase JSON properties (`Operation`, `EntityType`,
  `Message`, `CreatedAt`, `CreatedBy`) from `/Notifications/GetNotifications` — confirms the
  System.Text.Json `PropertyNamingPolicy = null` decision in assessment.md/scenario-instructions.md.
- No test projects anywhere in the repo (confirmed via `find` — only doc files match `*test*`).

### Wire-contract gate
Recorded NOT APPLICABLE in assessment.md / scenario-instructions.md — internal-only JSON AJAX
endpoint, no OData/Atom/custom serializer/external contract evidence.

### Packages to add (net10.0 SDK-style, `PackageReference`)
- `Microsoft.EntityFrameworkCore.SqlServer` (latest net10-compatible, replaces 3.1.32 stack)
- `Microsoft.EntityFrameworkCore.Design` (optional, for tooling parity — add if needed for `dotnet ef`)
- `MSMQ.Messaging` (replaces implicit `System.Messaging` framework reference)
- `Newtonsoft.Json` is NOT needed by the host pipeline (System.Text.Json used for the one JSON
  endpoint) but is still used directly by `NotificationService` for queue message
  serialization — keep `Newtonsoft.Json` package reference for that.
- Client-side libraries (bootstrap, jquery, jquery-validation, modernizr) become static files
  under `wwwroot/lib/` (copied from `Scripts/`/`Content/`), no longer NuGet packages.

## Build tool decision
Project will be SDK-style targeting `net10.0` only (no multi-targeting, no WPF/WinForms, no
`.resx` with images) ⇒ `dotnet build` is the correct tool (recorded per `building-projects` skill).

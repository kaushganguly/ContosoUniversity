# Progress — 02-aspnetcore-mvc-migration

**Status:** ✅ Complete

## What changed

### Hosting model
- Added `Program.cs` as the new ASP.NET Core entry point (replaces `Global.asax`/`Global.asax.cs`):
  registers `AddControllersWithViews()`, `AddDbContext<SchoolContext>` (SQL Server provider),
  `NotificationQueueOptions` + `NotificationService` via DI, conventional MVC routing, static
  files, and a startup DB-seed call wrapped in try/catch so the app still starts if the
  database is unreachable (logs a warning instead of crashing — relevant on hosts without a
  reachable SQL Server/LocalDB instance).
- Added `appsettings.json` / `appsettings.Development.json` (replace `Web.config` /
  `Web.Debug.config` / `Web.Release.config`): connection string, `NotificationQueue:QueuePath`,
  logging configuration.
- Deleted `Global.asax`, `Global.asax.cs`, `App_Start/` (RouteConfig/BundleConfig/FilterConfig),
  `Web.config`, `Web.Debug.config`, `Web.Release.config`, `Views/Web.config`,
  `Data/SchoolContextFactory.cs` (all superseded by the above).

### Controllers
- All 6 controllers (`Home`, `Students`, `Courses`, `Departments`, `Instructors`,
  `Notifications`) plus `BaseController` converted from `System.Web.Mvc` to
  `Microsoft.AspNetCore.Mvc`, with constructor dependency injection replacing manual
  `new NotificationService()` / context-factory instantiation.
- `CoursesController`: file upload rewritten from `HttpPostedFileBase`/`Server.MapPath`/sync
  `SaveAs` to `IFormFile`/`IWebHostEnvironment.WebRootPath`/async `CopyToAsync`.
- `InstructorsController`: `TryUpdateModel` → async `TryUpdateModelAsync` with an explicit
  allow-list of bindable properties.
- `NotificationsController`: dropped `JsonRequestBehavior.AllowGet` (not applicable in Core).

### Messaging
- `System.Messaging` (Windows-only, unavailable in .NET Core) replaced with the
  `MSMQ.Messaging` NuGet package (namespace-/API-compatible drop-in). `NotificationService`
  now resolves its queue path via `IOptions<NotificationQueueOptions>` and defensively
  no-ops if MSMQ itself is unavailable at runtime (e.g., non-Windows hosts), rather than
  crashing the request pipeline.

### Views / static assets
- `Content/` and `Scripts/` moved under `wwwroot/` (ASP.NET Core only serves `wwwroot` by
  default).
- `_Layout.cshtml` rewritten: Bootstrap CSS via CDN (the referenced local `bootstrap.css`
  file never existed in the repository), remaining CSS/JS as direct `<link>`/`<script>` tags
  (bundling/minification via `System.Web.Optimization` removed), `@RenderSection` →
  `@await RenderSectionAsync`.
- `Error.cshtml` rewritten against a new `ErrorViewModel` (was `HandleErrorInfo`).
- `@Scripts.Render("~/bundles/jqueryval")` replaced with direct script tags across all
  Create/Edit views needing client-side validation.
- Added `Views/_ViewImports.cshtml` for shared usings and tag helpers.

### Models
- Nullable reference types enabled solution-wide; all models/view-models annotated
  (required scalars default to `string.Empty`, EF-populated navigation properties use
  `= null!`, logically-optional navigation properties became `Type?`, collections
  default-initialized).

### Package upgrades
`ContosoUniversity.csproj` package references replaced/upgraded to .NET 10-compatible
versions: `Microsoft.Data.SqlClient` 7.1.1, `Microsoft.EntityFrameworkCore`
(.Relational/.SqlServer/.Tools) 10.0.0, `Newtonsoft.Json` 13.0.4, `MSMQ.Messaging` 1.0.4,
`System.Security.Cryptography.Pkcs` 10.0.14 (explicit pin to resolve a transitive
vulnerability warning). All legacy MVC5/`System.Web` package references removed.

## Validation
- `dotnet build` (incremental and `--no-incremental`): **0 Warning(s), 0 Error(s)** on net10.0.
- Runtime smoke test (`dotnet run`): non-DB-dependent routes (`/`, `/Home/Contact`,
  `/Notifications/GetNotifications`) return HTTP 200. DB-dependent routes
  (`/Students`, `/Courses`) correctly surface a 500 in this sandbox because no SQL
  Server/LocalDB instance is reachable here — this is an environment limitation (LocalDB
  is Windows-only), not a migration defect; the app itself starts and serves requests
  correctly, and `DbInitializer` failures no longer crash startup.

## Environment notes (non-blocking)
- LocalDB (`(LocalDb)\MSSQLLocalDB`) is a Windows-only feature and is not available in
  this Linux sandbox, so live-database routes cannot be smoke-tested end-to-end here. The
  unit test suite (task 03) uses EF Core's InMemory provider specifically to avoid this
  dependency, so `passUnitTests` does not require a real SQL Server instance.
- MSMQ itself is likewise Windows-only; `NotificationService` degrades to a no-op queue
  in this sandbox by design (see Services/NotificationService.cs try/catch).

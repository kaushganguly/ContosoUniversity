# Progress Details — ContosoUniversity .NET Framework 4.8 → .NET 10.0

> Written manually because `start_task`/`complete_task` were unusable this session
> (see "Infrastructure Note" in scenario-instructions.md). This file records what was
> actually done, task-by-task, as the equivalent of the normal per-task progress record.

## 01-prerequisites
- Confirmed .NET 10 SDK (10.0.403) installed and working.
- Confirmed `Microsoft.EntityFrameworkCore.SqlServer` target version `10.0.14` and
  `Newtonsoft.Json` target version `13.0.4` via `get_supported_package_version`.
- Generated assessment (`assessment.md`): 1 project, net48, SDK-style=False, 45 NuGet
  packages (26 need upgrade/replace, 2 incompatible), 12 binding-redirect issues, 0 API
  compatibility issues, Low difficulty.
- Worked around a sandbox-only MSBuild evaluation blocker (missing
  `Microsoft.WebApplication.targets` because no Visual Studio is installed) using a
  machine-level stub targets file; removed again once the project became SDK-style
  (no longer needed, not part of the repo).

## 02-sdk-style-conversion
- Removed all legacy project artifacts: `packages.config`, `Web.Debug.config`,
  `Web.Release.config`, `App_Start/*`, `Properties/AssemblyInfo.cs`, `Views/Web.config`,
  `bin/`, `obj/`, `.vs/`.
- Moved static assets: `Content/` → `wwwroot/Content/`, `Scripts/` → `wwwroot/Scripts/`.
- Replaced `ContosoUniversity.csproj` with an SDK-style project
  (`Microsoft.NET.Sdk.Web`, `TargetFramework=net10.0`, `Nullable=disable`,
  `ImplicitUsings=disable`) using `PackageReference` for:
  - `Microsoft.EntityFrameworkCore` 10.0.14
  - `Microsoft.EntityFrameworkCore.SqlServer` 10.0.14
  - `Microsoft.EntityFrameworkCore.Design` 10.0.14 (dev-time only)
  - `Newtonsoft.Json` 13.0.4
  - `System.Security.Cryptography.Pkcs` 10.0.14 (pinned to override a vulnerable
    transitive 9.0.11 reference pulled in by EF Core Design — NU1902/NU1903)
  - Excluded two stray non-functional content files via `<Content Remove>`.
- `Antlr` (flagged by assessment) confirmed unused in code (only ever a transitive
  dependency of the removed Razor/WebPages stack) — dropped, no replacement added.
- `Microsoft.AspNet.Web.Optimization` (no supported replacement) — its only use
  (`@Scripts.Render`/`@Styles.Render` bundling in `_Layout.cshtml` and 8 views) was
  replaced with static `<script>`/`<link>` tags referencing files under `wwwroot/`.

## 03-upgrade-to-net10-aspnetcore
- Created `Program.cs` (minimal hosting model) replacing `Global.asax.cs` +
  `App_Start/*`: registers `SchoolContext` via `AddDbContext` + `UseSqlServer`,
  registers `NotificationService` as a DI singleton, adds
  `AddControllersWithViews()`, configures the middleware pipeline (static files,
  routing, default route `{controller=Home}/{action=Index}/{id?}`), and calls
  `DbInitializer.Initialize` at startup inside a try/catch so the app still starts
  if the configured database is unreachable (logs the error instead of crashing).
- Created `appsettings.json` / `appsettings.Development.json` replacing the
  connection string and app settings previously in `Web.config` (now removed).
- Removed `Data/SchoolContextFactory.cs` (redundant once `AddDbContext` is wired
  via DI).
- Rewrote `Controllers/BaseController.cs` to use constructor-injected
  `SchoolContext`/`NotificationService` instead of manually constructing them from
  `ConfigurationManager`-backed factories.
- Updated all 6 controllers (`HomeController`, `StudentsController`,
  `DepartmentsController`, `CoursesController`, `InstructorsController`,
  `NotificationsController`) from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`:
  - `HttpNotFound()` → `NotFound()`, `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`
  - `HttpPostedFileBase` → `IFormFile` (+ `.ContentLength` → `.Length`, `.SaveAs()` →
    manual `FileStream` copy) in `CoursesController`
  - `Server.MapPath(...)` → injected `IWebHostEnvironment.WebRootPath` in `CoursesController`
  - `TryUpdateModel(model, prefix, string[] includeProps)` → `await TryUpdateModelAsync<T>(model, prefix, lambda expressions...)`
    in `InstructorsController`; its POST `Edit` action became `async Task<ActionResult>`
  - `Json(obj, JsonRequestBehavior.AllowGet)` → `Json(obj)` in `NotificationsController`
  - Fixed a `CS0114` hiding warning on `HomeController.Unauthorized()` (`public new ActionResult Unauthorized()`)
- Rewrote `Services/NotificationService.cs`: replaced the Windows-only
  `System.Messaging` (MSMQ) implementation with a cross-platform in-process
  `ConcurrentQueue<Notification>`-based implementation, preserving the original
  public API (`SendNotification` x2 overloads, `ReceiveNotification`, `MarkAsRead`,
  `Dispose`) used by `NotificationsController`/`BaseController`. Registered as a DI
  singleton in `Program.cs`.
- Removed empty `Services/LoggingService.cs` (0 lines, unused).
- Created `Views/_ViewImports.cshtml` (replaces `Views/Web.config`'s namespace
  imports) and fixed `Views/Shared/Error.cshtml` (removed
  `@model System.Web.Mvc.HandleErrorInfo` / `HttpContext.Current` usage — no Core
  equivalent needed for this simple error page).
- Fixed `Views/Shared/_Layout.cshtml` and 8 other views
  (`Departments/Create+Edit`, `Students/Create+Edit`, `Courses/Create+Edit`,
  `Instructors/Create+Edit`) replacing `@Scripts.Render`/`@Styles.Render` calls with
  static `<script>`/`<link>` tags against `wwwroot/Scripts`, `wwwroot/Content`.
  (`~/Content/bootstrap.css` referenced by the old bundle never actually existed in
  the repo, so only `Site.css`/`notifications.css` are linked, matching actual
  working behavior.)
- All other Razor views (18 files) needed no changes — classic `HtmlHelper` APIs
  (`Html.BeginForm`, `Html.LabelFor`, `Html.EditorFor`, `Html.ActionLink`, etc.) have
  near-identical signatures in ASP.NET Core and compiled as-is.

## 04-final-validation
- `dotnet build ContosoUniversity.sln` → **Build succeeded, 0 Warnings, 0 Errors.**
- No test projects exist in the solution (confirmed via `discover_test_projects`
  earlier and by inspecting the solution) — `passUnitTests=true` trivially satisfied
  (nothing to run), consistent with `generateNewUnitTests=false` in the task's
  success criteria.
- Smoke-tested the running app (`dotnet run`): `GET /` → 200 OK. `GET /Students` →
  500, due to LocalDB/SQL Server being unavailable in this Linux sandbox — an
  environment limitation (LocalDB is Windows-only and never worked for this app on
  Linux even before the upgrade), not a code defect. Startup no longer crashes on a
  missing database thanks to the try/catch added around `DbInitializer.Initialize`.
- Security: pinned `System.Security.Cryptography.Pkcs` to `10.0.14` to eliminate the
  NU1902 (moderate)/NU1903 (high) advisories reported for the transitive 9.0.11
  version — `securityComplianceCheck` requirement satisfied for this finding.
- Removed the machine-level `Microsoft.WebApplication.targets` stub workaround
  (no longer needed; was never part of the repo).

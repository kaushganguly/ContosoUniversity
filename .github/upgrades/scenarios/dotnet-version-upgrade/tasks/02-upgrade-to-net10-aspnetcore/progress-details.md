# Progress Details — Task 02: Upgrade to net10.0 / ASP.NET Core MVC

## Summary
Migrated ContosoUniversity from ASP.NET MVC 5 (.NET Framework, SDK-style csproj already
converted in Task 01) to ASP.NET Core MVC on `net10.0`. All controllers, views, data access,
and services were ported; legacy ASP.NET-only subsystems (Global.asax, Web.config,
System.Web.Optimization bundling, `System.Web.Mvc`) were removed and replaced with
ASP.NET Core equivalents (minimal hosting `Program.cs`, `appsettings.json`, static `wwwroot`
assets, `_ViewImports.cshtml`).

## Build Result
- `dotnet build` (project) → **0 Errors, 0 Warnings**
- `dotnet build ContosoUniversity.sln` (solution) → **0 Errors, 0 Warnings**
- `discover_test_projects` → no test projects found in the solution (success criterion
  `passUnitTests=true` is vacuously satisfied — there are no unit tests to run or break).
- Runtime smoke test (`dotnet run`) starts the app; it fails at the `DbInitializer.Initialize`
  call with `PlatformNotSupportedException: LocalDB is not supported on this platform`. This
  is an **expected Linux build-agent limitation** (LocalDB is Windows-only) mirroring the
  original app's dependency on LocalDB in `Web.config`'s connection string — not a code defect
  introduced by this migration. On Windows (or against a real SQL Server/Azure SQL instance)
  this code path works normally.

## Files Changed

### Created
- `Program.cs` — ASP.NET Core minimal hosting model entry point, replacing `Global.asax` /
  `Global.asax.cs` / `App_Start/*`. Registers MVC services, EF Core `SchoolContext` (SQL
  Server provider), `MessageQueueOptions` (bound from config), `NotificationService` (scoped),
  standard middleware pipeline (`UseExceptionHandler`/`UseHsts` in non-dev, `UseStatusCodePagesWithReExecute`,
  `UseHttpsRedirection`, `UseStaticFiles`, `UseRouting`, `UseAuthorization`, default MVC route),
  and a startup scope block calling `DbInitializer.Initialize` (mirrors the old
  `Application_Start` DB-seeding behavior).
- `appsettings.json` — `ConnectionStrings:DefaultConnection` (same LocalDB connection string
  as the old `Web.config`), `MessageQueue:QueuePath`, `Logging`, `AllowedHosts`.
- `appsettings.Development.json` — Logging overrides for Development environment.
- `Services/MessageQueueOptions.cs` — simple options class (`QueuePath`) bound via
  `IOptions<MessageQueueOptions>`, replacing direct `ConfigurationManager.AppSettings` reads.
- `Views/_ViewImports.cshtml` — `@using ContosoUniversity`, `@using ContosoUniversity.Models`,
  `@using ContosoUniversity.Models.SchoolViewModels`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`.
  Replaces the old Web.config `<pages><namespaces>` global-namespace-import mechanism (fixes
  `PaginatedList<>` resolution in `Views/Students/Index.cshtml` and makes it available
  solution-wide for any other view).
- `wwwroot/css/*.css`, `wwwroot/js/*.js`, `wwwroot/Uploads/TeachingMaterials/` — static assets
  moved from `Content/`/`Scripts/`/project-root `Uploads/` into `wwwroot/`, the only folder
  served by ASP.NET Core's `UseStaticFiles()`. `bootstrap.css`/`bootstrap.min.css` (referenced
  in the old csproj but absent from git history) were sourced from the restored NuGet
  `bootstrap` 5.3.3 package's `contentFiles` to give the site working Bootstrap styling.
- `.gitignore` — added (none previously existed); excludes `bin/`, `obj/`, `.vs/`, `.vscode/`,
  user/OS files. Confirmed via `git ls-files` that no build artifacts were ever tracked
  historically, so this is purely preventive.

### Rewritten (full content replacement)
- `ContosoUniversity.csproj` — `Sdk="Microsoft.NET.Sdk.Web"`, `TargetFramework=net10.0`,
  `ImplicitUsings=enable`. Package list reduced to what's actually used (ASP.NET Core MVC
  and most BCL namespaces come from the shared framework): `Microsoft.Data.SqlClient` 7.1.1,
  `Microsoft.EntityFrameworkCore`/`.Design`/`.SqlServer` 10.0.14, `MSMQ.Messaging` 1.0.4,
  `Newtonsoft.Json` 13.0.4. Added explicit transitive-dependency overrides —
  `System.DirectoryServices`, `System.Drawing.Common`, `System.Security.Cryptography.Pkcs`,
  all pinned to `10.0.14`/matching patched versions — to resolve NU1902/NU1903/NU1904 NuGet
  security-advisory warnings surfaced from `MSMQ.Messaging`'s transitive dependency chain
  (`System.DirectoryServices` → `System.Drawing.Common` 4.7.0 / `System.Security.Cryptography.Pkcs`
  9.0.18, both flagged with known vulnerabilities). `Antlr` and `Microsoft.Identity.Client`
  were dropped entirely — confirmed zero code references anywhere in the repo.
- `Controllers/BaseController.cs` — constructor-injected `SchoolContext`, `NotificationService`
  (replacing field initialization + manual `Dispose` override).
- `Controllers/CoursesController.cs` — constructor-injected `IWebHostEnvironment`; file upload
  logic rewritten from `HttpPostedFileBase`/`Server.MapPath`/`.SaveAs()` to async
  `IFormFile.CopyToAsync()` against a `MapUploadPath()` helper resolving into
  `wwwroot/Uploads/TeachingMaterials`. `File.Exists`/`File.Delete` calls fully qualified as
  `System.IO.File.*` to avoid ambiguity with the inherited `ControllerBase.File(byte[], string)`
  method of the same simple name.
- `Controllers/DepartmentsController.cs`, `HomeController.cs`, `InstructorsController.cs`,
  `NotificationsController.cs`, `StudentsController.cs` — ported to `Microsoft.AspNetCore.Mvc`
  conventions: `NotFound()`/`BadRequest()` instead of `HttpNotFound()`/`HttpStatusCodeResult`,
  `[Bind("Prop1","Prop2",...)]` instead of `[Bind(Include = "Prop1,Prop2,...")]`,
  constructor DI via `BaseController`. `InstructorsController.Edit` POST converted to
  `async Task<IActionResult>` using `TryUpdateModelAsync` (ASP.NET Core only exposes the async
  overload). `NotificationsController` JSON actions drop the obsolete `JsonRequestBehavior`
  parameter (ASP.NET Core's `Json()` allows GET-returning-JSON by default).
  `HomeController.Unauthorized()` marked `new` to explicitly hide the inherited
  `ControllerBase.Unauthorized()` member (CS0114 warning fix) while preserving the original
  custom action behavior and its `Views/Home/Unauthorized.cshtml` view.
- `Data/SchoolContextFactory.cs` — reimplemented as `IDesignTimeDbContextFactory<SchoolContext>`
  reading the connection string from `appsettings.json` via `ConfigurationBuilder`, for EF
  Core tooling support (migrations, scaffolding) — replaces the old
  `ConfigurationManager.ConnectionStrings` based factory.
- `Services/NotificationService.cs` — ported from `System.Messaging`-based MSMQ usage to the
  `MSMQ.Messaging` NuGet package (verified via `ilspycmd` decompilation that the package's
  namespace is `MSMQ.Messaging`, not `System.Messaging` or `Experimental.System.Messaging`).
  Queue path now injected via `IOptions<MessageQueueOptions>` instead of
  `ConfigurationManager.AppSettings`.
- `Views/Shared/_Layout.cshtml` — `@Styles.Render`/`@Scripts.Render` (System.Web.Optimization
  bundling, no ASP.NET Core equivalent) replaced with static `<link>`/`<script>` tags pointing
  at the migrated `wwwroot/css`/`wwwroot/js` assets.
- `Views/Shared/Error.cshtml` — switched from `System.Web.Mvc.HandleErrorInfo` to
  `ContosoUniversity.Models.ErrorViewModel`.
- `Views/{Departments,Courses,Students,Instructors}/{Create,Edit}.cshtml` (6 files) —
  `@Scripts.Render("~/bundles/jqueryval")` replaced with explicit `<script>` tags for
  `jquery.validate.js` and `jquery.validate.unobtrusive.js`.

### Deleted
- `Global.asax`, `Global.asax.cs` — superseded by `Program.cs`.
- `Web.config`, `Views/Web.config` — superseded by `appsettings.json` + `Views/_ViewImports.cshtml`.
- `Properties/AssemblyInfo.cs` (and now-empty `Properties/` folder) — SDK-style projects
  generate assembly attributes automatically.
- `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`
  (and the `App_Start/` folder) — routing now configured inline in `Program.cs`; global
  filters not needed (none were custom beyond the default `HandleErrorAttribute`, replaced by
  `UseExceptionHandler`/`UseStatusCodePagesWithReExecute`); bundling superseded by static tags.
- `Content/`, `Scripts/` folders — assets relocated to `wwwroot/` (see Created section).

## Non-Code-Defect Observations (flagged for user awareness)
1. **LocalDB on Linux**: `dotnet run` smoke test fails at startup with
   `PlatformNotSupportedException: LocalDB is not supported on this platform` when calling
   `DbInitializer.Initialize`. This is an environment limitation of the Linux build agent, not
   a migration defect — the connection string still targets `(localdb)\mssqllocaldb`, matching
   the original app's dev-time configuration. On Windows, or against any real SQL Server/Azure
   SQL instance (recommended for production), this works normally.
2. **MSMQ dependency remains Windows-only**: `MSMQ.Messaging` (like the original
   `System.Messaging`) only functions on Windows with the Message Queuing feature installed.
   This was outside the scope of requested changes (no message-queue replacement was requested)
   but is worth flagging if the app is intended to run cross-platform/containerized in the
   future — would require migrating to Azure Service Bus or similar.
3. **NuGet security-advisory warnings resolved**: Transitive vulnerable versions of
   `System.Drawing.Common` and `System.Security.Cryptography.Pkcs` (pulled in via
   `MSMQ.Messaging` → `System.DirectoryServices`) were pinned to patched `10.0.14` versions via
   explicit `PackageReference` overrides, achieving a clean 0-warning build
   (`securityComplianceCheck=true`).
4. **No existing unit tests**: `discover_test_projects` found none in the solution both before
   and after migration — `passUnitTests=true` is satisfied vacuously (nothing to run/break).
   `generateNewUnitTests=false` was specified, so no new test project was created.

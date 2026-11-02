# Task 02: ASP.NET MVC 5 → ASP.NET Core 10.0 Migration

> **Note**: `start_task`/`complete_task` could not be used for this task because the MCP
> plan-parser backend is unavailable in this session (see scenario-instructions.md /
> execution-log.md for details). This file was authored manually to mirror what the tool
> would have produced, and the work described below was actually executed and validated.

## Objective
Migrate `ContosoUniversity` off ASP.NET MVC 5 / System.Web and onto ASP.NET Core running
on .NET 10.0, per the confirmed Upgrade Options in `scenario-instructions.md`
(All-at-Once strategy, in-place rewrite, Direct Migration to ASP.NET Core APIs,
binding redirects removed, nullable reference types enabled).

## Scope
- `ContosoUniversity.csproj`: retarget `net48` → `net10.0`, `OutputType` → `Exe`.
- Replace `Global.asax(.cs)` + `App_Start/*` with `Program.cs` (minimal hosting model).
- Migrate all controllers (`BaseController`, `CoursesController`, `DepartmentsController`,
  `HomeController`, `InstructorsController`, `NotificationsController`,
  `StudentsController`) from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`, switching
  `SchoolContext`/`NotificationService` from manual construction to constructor DI.
- Replace `HttpPostedFileBase`/`Server.MapPath` file upload code in `CoursesController`
  with `IFormFile`/`IWebHostEnvironment`.
- Migrate `Services/NotificationService.cs` off `System.Messaging` (Windows-only, no
  .NET Core support) onto the `MSMQ.Messaging` NuGet package (same API surface, different
  namespace), per the `migrating-to-msmq-messaging` skill. Move `NotificationQueuePath`
  from `Web.config` `appSettings` to `appsettings.json` + `IOptions<NotificationQueueOptions>`.
- Move `Content/`, `Scripts/`, `Uploads/` into `wwwroot/` for ASP.NET Core static file
  serving; remove `System.Web.Optimization` bundling (`BundleConfig.cs`) and reference
  scripts/styles directly from Razor views (confirmed "Resolve Inline" option).
- Replace `Web.config` with `appsettings.json`/`appsettings.Development.json`
  (connection string + notification queue path); this also removes all 22 assembly
  binding-redirect entries (not applicable to .NET Core).
- Bump NuGet packages: EF Core 3.1.32 → 10.0.14, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1
  (fixes the NU1903/GHSA-98g6-xh36-x2p7 vulnerability flagged in the assessment),
  `Newtonsoft.Json` → 13.0.4. Remove ~45 legacy/.NET-Framework-only/polyfill packages
  that are no longer needed on net10.0 (Microsoft.AspNet.Mvc/Razor/WebPages/
  Web.Optimization, WebGrease, Antlr, Microsoft.Web.Infrastructure,
  Microsoft.Identity.Client [unused], System.Buffers/Memory/Numerics.Vectors/etc.
  polyfills, all `Microsoft.Extensions.*` explicit references now supplied by the
  ASP.NET Core shared framework).
- Enable `<Nullable>enable</Nullable>` (confirmed option) and annotate every model,
  controller, and Razor view so the build is warning-free.
- Update Razor views: drop `@Scripts.Render`/`@Styles.Render`, add `Views/_ViewImports.cshtml`,
  rewrite `Views/Shared/Error.cshtml` to use `ErrorViewModel` instead of
  `System.Web.Mvc.HandleErrorInfo`.

## Files affected (see progress-details.md for the full list and rationale)
`ContosoUniversity.csproj`, `Program.cs` (new), `appsettings.json` (new),
`appsettings.Development.json` (new), all 7 files under `Controllers/`,
`Services/NotificationService.cs`, all files under `Models/` (nullable annotations),
`Views/_ViewImports.cshtml` (new), `Views/Shared/_Layout.cshtml`,
`Views/Shared/Error.cshtml`, 14 other `.cshtml` files with nullable/bundling fixes,
`Content/`→`wwwroot/Content/`, `Scripts/`→`wwwroot/Scripts/`, `Uploads/`→`wwwroot/Uploads/`.
Removed: `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`,
`App_Start/BundleConfig.cs`, `App_Start/FilterConfig.cs`, `Web.config`,
`Views/Web.config`, `Data/SchoolContextFactory.cs`.

## Done when
- [x] `ContosoUniversity.csproj` targets `net10.0`, `OutputType=Exe`.
- [x] `dotnet build` succeeds with 0 errors.
- [x] No remaining `System.Web.*`/`ConfigurationManager`/`System.Messaging` references.
- [x] `Nullable` enabled; 0 build warnings (including NuGet advisory warnings resolved
      by pinning transitive `System.Drawing.Common`/`System.Security.Cryptography.Pkcs`).
- [x] `Microsoft.Data.SqlClient` bumped to the non-vulnerable 7.1.1.
- [x] App hosts via `Program.cs` minimal hosting model; DI wiring verified by running
      the app (fails only at the pre-existing LocalDB-on-Linux limitation, which is an
      environment constraint unrelated to the framework upgrade — see progress-details.md).

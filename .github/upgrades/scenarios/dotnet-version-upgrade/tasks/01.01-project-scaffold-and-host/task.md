# 01.01-project-scaffold-and-host: SDK-style conversion + Program.cs host + DI scaffolding

## Objective
Convert ContosoUniversity.csproj to SDK-style (Microsoft.NET.Sdk.Web) targeting net10.0, replacing packages.config with PackageReference. Create Program.cs minimal hosting model replacing Global.asax/Global.asax.cs and App_Start/*. Refactor BaseController to constructor DI (SchoolContext, NotificationService) instead of `new`. Register SchoolContext via AddDbContext reading connection string from IConfiguration (see 01.02 for appsettings.json; for this subtask it's acceptable to wire IConfiguration directly, 01.02 completes the full config migration). Remove packages.config, Web.config (web.config may be replaced by appsettings.json in 01.02 — for this subtask ensure project builds).

## Scope
- ContosoUniversity.csproj -> SDK-style, net10.0, Microsoft.NET.Sdk.Web
- Add PackageReferences: Microsoft.EntityFrameworkCore(.SqlServer/.Tools) latest net10-compatible, Microsoft.Data.SqlClient latest. Drop Microsoft.AspNet.* , Microsoft.Web.Infrastructure, Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Antlr, WebGrease, NETStandard.Library and transitive BCL shim packages now built into net10.0.
- Delete Global.asax, Global.asax.cs, App_Start/RouteConfig.cs, App_Start/FilterConfig.cs (their behavior ported into Program.cs in this subtask); App_Start/BundleConfig.cs is removed by subtask 01.04 (static assets) — leave it for now if still referenced, otherwise remove here too since bundling is dropped project-wide.
- Create Program.cs: WebApplicationBuilder, AddControllersWithViews(), AddDbContext<SchoolContext>, AddSingleton for the notification service interface (concrete impl lands in 01.03 — stub registration acceptable here, e.g. register against the existing NotificationService adjusted for DI, finalized in 01.03), default route `{controller=Home}/{action=Index}/{id?}`, developer exception page in Development, UseStaticFiles (wwwroot created in 01.04), UseRouting/MapControllerRoute.
- Refactor Controllers/BaseController.cs to take SchoolContext and NotificationService via constructor injection; remove manual Dispose of db/notificationService (DI handles scoped disposal); remove `using System.Web.Mvc`.
- Delete Data/SchoolContextFactory.cs (no longer needed).
- Build the project after this subtask; controllers will still have compile errors referencing System.Web.Mvc until their own subtasks run — acceptable transient state only if later subtasks fix all remaining errors within the same parent task before final validation. Prefer to get as close to a clean build as possible here (e.g., leave controller bodies otherwise untouched, only update constructors/base class usage that's safe to touch now is out of scope - full controller migration happens in later subtasks).

## Notes
Sequential tool use: call convert_project_to_sdk_style once, wait for completion, do not run in parallel with anything else touching the csproj.

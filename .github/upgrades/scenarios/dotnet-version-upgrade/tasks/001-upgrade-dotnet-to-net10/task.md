# 001-upgrade-dotnet-to-net10: Upgrade ContosoUniversity from .NET Framework 4.8 to .NET 10.0

## Objective

Convert `ContosoUniversity.csproj` from a legacy ASP.NET MVC 5 (System.Web) web application
project on .NET Framework 4.8 to an SDK-style ASP.NET Core MVC project targeting `net10.0`,
including NuGet modernization, Web.config → appsettings.json migration, and resolution of all
API compatibility issues, such that the solution builds cleanly and (vacuously, since there are
no test projects) `dotnet test` succeeds.

## Research Findings (confirmed against repo, pre-code-change)

### Tooling limitation
`get_dotnet_upgrade_options`, `generate_dotnet_upgrade_assessment`, and
`convert_project_to_sdk_style` all fail with:
`The imported project ".../Microsoft.WebApplication.targets" was not found` — this is a
Visual-Studio-only MSBuild target with no Linux/cross-plat equivalent, so none of the
MCP-assisted conversion/assessment tools can run against this project on this host. Assessment
and conversion are being performed through direct, manual source inspection instead (this file
records the findings that substitute for `assessment.md`).

### Current project shape (1 project, 1 solution, no test projects)
- `ContosoUniversity.csproj` — legacy format (`ToolsVersion="15.0"`, imports
  `Microsoft.WebApplication.targets`), `TargetFrameworkVersion=v4.8`, `OutputType=Library`
  (web app hosted by IIS/IISExpress), packages via `packages.config` (44 packages).
- Already uses **EF Core 3.1.32** (not EF6) and **Microsoft.Data.SqlClient 2.1.4** (not
  System.Data.SqlClient) — so no ORM-family/driver-family migration needed, just version bumps
  to net10.0-compatible releases.

### Files requiring changes
| Area | Files | System.Web-era API in use |
|---|---|---|
| Project file | `ContosoUniversity.csproj`, `packages.config` | legacy csproj, packages.config |
| Startup | `Global.asax`, `Global.asax.cs` | `HttpApplication`, `Application_Start` |
| App_Start | `RouteConfig.cs`, `BundleConfig.cs`, `FilterConfig.cs` | `RouteCollection`/`MapRoute`, `System.Web.Optimization` (no Core equivalent — bundling dropped, static tags used instead), `GlobalFilterCollection` |
| Base | `Controllers/BaseController.cs` | `System.Web.Mvc.Controller` |
| Controllers | `HomeController`, `StudentsController`, `CoursesController`, `DepartmentsController`, `InstructorsController`, `NotificationsController` | `System.Web.Mvc` (`ActionResult`, `HttpNotFound()`, `HttpStatusCodeResult`, `JsonResult`/`JsonRequestBehavior`), `HttpPostedFileBase`+`Server.MapPath` (Courses file upload), `TryUpdateModel` (Instructors) |
| Services | `Services/NotificationService.cs` | `System.Messaging` (MSMQ) — **Windows-only, no .NET Core equivalent**; `Services/LoggingService.cs` is empty (0 bytes, unused) |
| Data | `Data/SchoolContext.cs`, `Data/DbInitializer.cs`, `Data/SchoolContextFactory.cs` | `System.Configuration.ConfigurationManager` for connection string — replace with `IConfiguration` |
| Models | `Models/*.cs` | Plain POCOs + DataAnnotations — **no changes needed**, compatible with EF Core/ASP.NET Core as-is |
| Views | 24 `.cshtml` under `Views/**` | Classic `HtmlHelper` syntax (`Html.BeginForm`, `EditorFor`, `ValidationSummary`, `DisplayFor`, `ActionLink`) — **available in ASP.NET Core MVC**, so most views port with minor edits; `@Scripts.Render`/`@Styles.Render` (System.Web.Optimization) must become plain `<script>`/`<link>` tags; `Views/Shared/Error.cshtml` uses `System.Web.Mvc.HandleErrorInfo` → replace with `ErrorViewModel`; `Views/Web.config` removed (no longer needed) |
| Config | `Web.config`, `Web.Debug.config`, `Web.Release.config` | Replace with `appsettings.json` (connection string `DefaultConnection`, `NotificationQueuePath` setting) |

### Known API-compatibility issues to resolve during execution
1. `HttpPostedFileBase teachingMaterialImage` (Courses Create/Edit) → `IFormFile`, and
   `Server.MapPath(...)` → inject `IWebHostEnvironment` and use `WebRootPath`.
2. `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`.
3. `HttpNotFound()` → `NotFound()`.
4. `Json(..., JsonRequestBehavior.AllowGet)` → `Json(...)` (Core always allows GET JSON).
5. `TryUpdateModel(instructorToUpdate, "", new[] {...})` (sync, 3-arg prefix/includes overload)
   → `await TryUpdateModelAsync<Instructor>(instructorToUpdate, "", i => i.LastName, ...)` or
   manual property assignment; controller action becomes `async Task<IActionResult>`.
6. `System.Messaging` (MSMQ) in `NotificationService` → replace internals with a static
   `ConcurrentQueue<Notification>` (in-process, thread-safe), keeping the existing public method
   signatures (`SendNotification(...)`, `ReceiveNotification()`, `MarkAsRead(int)`, `Dispose()`)
   so `BaseController`/`NotificationsController` need no further changes beyond DI registration.
7. `System.Configuration.ConfigurationManager.ConnectionStrings[...]` → `IConfiguration` /
   `GetConnectionString("DefaultConnection")`, read in `Program.cs` and passed to
   `SchoolContextFactory`/DI-registered `DbContext`.
8. `AreaRegistration.RegisterAllAreas()`, `RouteConfig.RegisterRoutes`, `BundleConfig.RegisterBundles`,
   `FilterConfig.RegisterGlobalFilters` (Global.asax) → `Program.cs` minimal hosting +
   `app.MapControllerRoute(...)` for the same default route pattern; `HandleErrorAttribute` has
   no Core equivalent — replaced by the standard `UseExceptionHandler`/`UseStatusCodePages`
   pipeline (dev: `UseDeveloperExceptionPage`).
9. `Views/_ViewStart.cshtml` unchanged in spirit; add `Views/_ViewImports.cshtml` with
   `@using ContosoUniversity.Models`, `@using ContosoUniversity.Models.SchoolViewModels`,
   `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` so views keep working with minimal
   per-file edits.
10. `[Bind(Include = "...")]` attribute namespace changes from `System.Web.Mvc.BindAttribute`
    to `Microsoft.AspNetCore.Mvc.BindAttribute` (same usage pattern).

## Package Plan (packages.config → PackageReference, net10.0-compatible versions)
- Remove entirely (System.Web-era, no Core equivalent needed): `Microsoft.AspNet.Mvc`,
  `Microsoft.AspNet.Razor`, `Microsoft.AspNet.Web.Optimization`, `Microsoft.AspNet.WebPages`,
  `Microsoft.jQuery.Unobtrusive.Validation` (replaced by built-in ASP.NET Core
  unobtrusive validation via static files already in `Scripts/`), `Microsoft.Web.Infrastructure`,
  `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `WebGrease`, `Antlr`, `NETStandard.Library`,
  and the standalone `Microsoft.Extensions.*`/`Microsoft.Bcl.*`/`System.*` polyfill packages (all
  provided by the net10.0 shared framework).
- Keep + upgrade to latest net10.0-compatible stable versions: `Microsoft.EntityFrameworkCore`,
  `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`,
  `Microsoft.Data.SqlClient`, `Newtonsoft.Json` (still used by `NotificationService` for queue
  message (de)serialization — fine to keep, or switch to `System.Text.Json`; keeping Newtonsoft
  minimizes behavior change), `Microsoft.Identity.Client` (if still referenced after cleanup —
  otherwise drop, nothing currently uses it directly in source).
- Client-side libs (`bootstrap`, `jQuery`, `jQuery.Validation`, `Modernizr`) stay as static files
  under `Scripts`/`Content` (already present on disk) — no NuGet package needed in SDK-style web
  projects; just reference them with plain `<script>`/`<link>` tags.

## Validation Plan
1. `dotnet restore` + `dotnet build ContosoUniversity.sln -c Release` → 0 errors, 0 warnings.
2. `dotnet test` (no test projects found — expect "no test is available" success, satisfying
   `passUnitTests=true` vacuously).
3. Fix any warnings introduced in modified files (per workflow rule: warning-free).

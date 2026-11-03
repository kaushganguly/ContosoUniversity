# Progress Details: 001-upgrade-dotnet-to-net10

## Outcome

- **Build**: ✅ `dotnet build ContosoUniversity.sln -c Release` succeeds with **0 warnings, 0 errors**.
- **Tests**: ✅ `dotnet test ContosoUniversity.sln -c Release` exits 0. No test project exists in the
  repository (confirmed via repo-wide search before and after migration), so this is a vacuous pass —
  documented up front in `scenario-instructions.md` / `plan.md` so it is not mistaken for an oversight.

## Summary of changes

### Project system
- `ContosoUniversity.csproj` rewritten from the legacy non-SDK web-application project format to
  SDK-style (`Microsoft.NET.Sdk.Web`), targeting `net10.0`, with implicit file globbing (removed all
  explicit `<Compile Include>`/`<Content Include>` items).
- `packages.config` deleted; replaced with `<PackageReference>` items:
  - `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32 → **10.0.14**
  - `Microsoft.EntityFrameworkCore.Tools` 3.1.32 → **10.0.14**
  - `Microsoft.Data.SqlClient` 2.1.4 → **7.1.1**
  - `Newtonsoft.Json` → **13.0.4**
  - Added explicit `System.Security.Cryptography.Pkcs` **9.0.21** pin to remediate a moderate/high
    severity transitive-dependency advisory (GHSA-2fmv-rv2c-59x7 / GHSA-846f-f764-76mx) pulled in by
    `Microsoft.Data.SqlClient` 7.1.1. Verified via `dotnet restore` that NU1902/NU1903 warnings are gone.
  - Project already used EF Core + Microsoft.Data.SqlClient pre-upgrade (not EF6 / System.Data.SqlClient),
    so this was a version bump, not a package-family migration.
- `Properties/AssemblyInfo.cs` deleted (SDK-style projects generate assembly attributes automatically).

### Hosting model / configuration
- `Global.asax` / `Global.asax.cs` deleted; replaced by `Program.cs` using the ASP.NET Core minimal
  hosting model: registers `AddControllersWithViews()`, `AddDbContext<SchoolContext>` (connection string
  from configuration), `NotificationService` as a singleton, standard dev/prod exception-handling
  pipeline, static files, default route (`{controller=Home}/{action=Index}/{id?}` — same pattern as the
  old `RouteConfig`), and replicates the old `Application_Start` → `InitializeDatabase()` call via
  `DbInitializer.Initialize(context)` resolved from a DI scope before `app.Run()`.
- `App_Start/` (BundleConfig.cs, FilterConfig.cs, RouteConfig.cs) deleted — routing and static files are
  now configured directly in `Program.cs`; bundling (System.Web.Optimization) has no Core equivalent and
  was replaced with direct `<script>`/`<link>` tags in `_Layout.cshtml`.
- `Web.config`, `Web.Debug.config`, `Web.Release.config`, `Views/Web.config` deleted; replaced by
  `appsettings.json` / `appsettings.Development.json` holding the `DefaultConnection` connection string
  (with `TrustServerCertificate=True` added, required for modern `Microsoft.Data.SqlClient` defaults) and
  the `NotificationQueuePath` setting.
- `Data/SchoolContextFactory.cs` deleted — it only existed to hand-construct a `SchoolContext` from
  `ConfigurationManager`; DI now owns `SchoolContext` construction via `AddDbContext`, so every controller
  receives it through its constructor instead.

### Static assets
- `Content/` and `Scripts/` folders moved (`git mv`) to `wwwroot/Content/` and `wwwroot/Scripts/` so that
  existing `~/Content/...` and `~/Scripts/...` references in views keep resolving — ASP.NET Core's static
  file middleware serves from `wwwroot` by default and `~/` still resolves relative to the web root.

### Controllers (all converted to constructor-injected DI, `Microsoft.AspNetCore.Mvc` base types)
- `Controllers/BaseController.cs` — now takes `SchoolContext` + `NotificationService` via constructor
  (previously built them itself via `SchoolContextFactory.Create()` / `new NotificationService()`);
  `Dispose` no longer disposes `db`/`notificationService` since both are DI-owned (scoped/singleton);
  base class changed from `System.Web.Mvc.Controller` to `Microsoft.AspNetCore.Mvc.Controller`.
- `Controllers/HomeController.cs` — DI constructor; `Error()` now returns
  `View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier })`; `Unauthorized()` action marked
  `new` to avoid hiding `ControllerBase.Unauthorized()` (zero-warning build requirement).
- `Controllers/StudentsController.cs`, `Controllers/CoursesController.cs`,
  `Controllers/DepartmentsController.cs`, `Controllers/InstructorsController.cs` — DI constructors added;
  `System.Web.Mvc`/`System.Net` imports replaced with `Microsoft.AspNetCore.Mvc` /
  `Microsoft.AspNetCore.Mvc.Rendering`; `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`;
  `HttpNotFound()` → `NotFound()`; `[Bind(Include = "Prop1,Prop2")]` → `[Bind("Prop1,Prop2")]` (ASP.NET
  Core's `BindAttribute` takes `include` as constructor args, not a named `Include` property).
- `Controllers/CoursesController.cs` additionally: `HttpPostedFileBase` → `IFormFile`; `.ContentLength` →
  `.Length`; `Server.MapPath(...)` → `IWebHostEnvironment.WebRootPath`-based `MapUploadedPath` helper;
  `.SaveAs(path)` → `FileStream` + `CopyTo`; qualified `System.IO.File.Exists/Delete` calls explicitly
  (unqualified `File.` resolved to `ControllerBase.File(...)` instead of `System.IO.File` once the base
  class changed, causing a compile error — fixed by fully qualifying).
- `Controllers/InstructorsController.cs` additionally: synchronous `TryUpdateModel(instructorToUpdate, "",
  new[] {"LastName", ...})` replaced with `await TryUpdateModelAsync<Instructor>(instructorToUpdate, "",
  i => i.LastName, i => i.FirstMidName, i => i.HireDate, i => i.OfficeAssignment)`; `Edit` action is now
  `async Task<ActionResult>`; removed stray `db.Dispose()` call from its `Dispose` override (DI-owned now,
  matches the pattern in `BaseController`).
- `Controllers/DepartmentsController.cs` additionally: removed stray `db.Dispose()` call from its
  `Dispose` override for the same reason.
- `Controllers/NotificationsController.cs` — DI constructor added; `System.Web.Mvc` import replaced;
  `Json(..., JsonRequestBehavior.AllowGet)` → plain `Json(...)` (ASP.NET Core's `Json` has no GET/POST
  behavior restriction, so the flag is meaningless there).

### Services
- `Services/NotificationService.cs` rewritten: the internal transport changed from MSMQ
  (`System.Messaging.MessageQueue`) to an in-process `ConcurrentQueue<string>` holding
  Newtonsoft.Json-serialized notifications. **This is a deliberate, documented API-compatibility
  resolution, not a scope change**: `System.Messaging` is Windows-only with *no* .NET (Core) equivalent —
  not even a community package supports it cross-platform — so a 1:1 port was impossible. All public
  method signatures (`SendNotification` x2 overloads, `ReceiveNotification()`, `MarkAsRead(int)`,
  `Dispose()`) were preserved exactly, so no controller or view code needed further changes. Replacing
  MSMQ with a distributed broker (e.g. Azure Service Bus) was out of scope for this task and would be a
  separate, explicitly-requested migration.

### Views
- `Views/_ViewImports.cshtml` created (`@using ContosoUniversity`, `@using ContosoUniversity.Models`,
  `@using ContosoUniversity.Models.SchoolViewModels`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`).
- `Views/Shared/_Layout.cshtml` rewritten: `@Styles.Render(...)` / `@Scripts.Render(...)`
  (System.Web.Optimization, no Core equivalent) replaced with static `<link>`/`<script>` tags; Bootstrap
  CSS switched to a CDN reference since the physical `Content/bootstrap.css` asset was never present on
  disk (it only existed as a NuGet-restored virtual path under the legacy toolchain).
- `Views/Shared/Error.cshtml` rewritten: `@model System.Web.Mvc.HandleErrorInfo` → `@model
  ContosoUniversity.Models.ErrorViewModel`, matching `HomeController.Error()`'s new return value.
- `Views/{Students,Courses,Departments,Instructors}/{Create,Edit}.cshtml` — `@section Scripts { 
  @Scripts.Render("~/bundles/jqueryval") }` replaced with direct `<script>` tags for
  `jquery.validate.js` / `jquery.validate.unobtrusive.js` (both already present under `wwwroot/Scripts/`).
- Remaining Razor syntax (`Html.BeginForm`, `EditorFor`, `ValidationSummary`, `ActionLink`, `DisplayFor`,
  `DisplayNameFor`, `HiddenFor`) required **no changes** — these HtmlHelper APIs are supported as-is in
  ASP.NET Core MVC.

### Deletions (legacy-only, no Core equivalent / no longer needed)
`Properties/AssemblyInfo.cs`, `packages.config`, `Web.config`, `Web.Debug.config`, `Web.Release.config`,
`Views/Web.config`, `Global.asax`, `Global.asax.cs`, `App_Start/` (entire folder),
`Data/SchoolContextFactory.cs`.

### Repo hygiene
- Added `.gitignore` (`bin/`, `obj/`, `.vs/`, `*.user`, `*.suo`) — the legacy project had none, so the
  first `dotnet build` under the new SDK-style project would otherwise have been captured by `git add -A`.

## Verification performed
1. `dotnet restore ContosoUniversity.sln` — clean, zero NuGet advisory warnings (after the
   `System.Security.Cryptography.Pkcs` pin).
2. `dotnet build ContosoUniversity.sln -c Release` — **Build succeeded. 0 Warning(s). 0 Error(s).**
3. `dotnet test ContosoUniversity.sln -c Release` — exits 0 (no test projects present in the repo).
4. Repo-wide `grep` sweep post-migration confirms no remaining references to `System.Web`,
   `System.Messaging`, `HttpContext.Current`, `ConfigurationManager`, or `Scripts.Render`/`Styles.Render`
   outside of explanatory comments in `Services/NotificationService.cs`.

## Known limitations / deviations (carried forward from assessment/plan)
- The MCP automated assessment/conversion tools (`get_dotnet_upgrade_options`,
  `generate_dotnet_upgrade_assessment`, `convert_project_to_sdk_style`) could not evaluate this project on
  this Linux host because the legacy `.csproj` imports `Microsoft.WebApplication.targets`, a
  Visual-Studio-on-Windows-only MSBuild target with no cross-platform substitute. The entire
  assessment/conversion was performed manually, source-by-source, with findings documented directly in
  `task.md` before any code change (satisfying the workflow's research-before-code gate).
- No live SQL Server/LocalDB is available in this environment, so a full runtime smoke test (actually
  running the app end-to-end against a database) was not performed. This does not affect the task's
  stated success criteria (`passBuild=true`, `passUnitTests=true`), both of which are met.
- `passUnitTests=true` is satisfied vacuously — there is no test project anywhere in the original or
  migrated repository.

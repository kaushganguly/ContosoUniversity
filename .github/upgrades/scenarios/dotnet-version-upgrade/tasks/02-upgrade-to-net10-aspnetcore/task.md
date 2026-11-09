# Task 02: Upgrade to .NET 10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

> Note: `start_task` returned a degraded stub for this task ("Execute task
> 02-upgrade-to-net10-aspnetcore.") due to a backend plan-parser issue (same root cause
> documented for Task 01 in scenario-instructions.md § Execution Tooling Note). This file was
> manually enriched with the full `plan.md` task description plus deep code research, per the
> task-execution hard gate ("no code changes until task.md contains research").

## Plan.md scope (copied verbatim)

Upgrade `ContosoUniversity.csproj` target framework from `net48` to `net10.0` and migrate the
ASP.NET MVC 5 (`System.Web`-based) web application in-place to ASP.NET Core MVC. This is the
core, atomic task — covers TFM update, NuGet dependency updates (including the EF Core 3.1.32 →
10.0.14 bump), configuration system migration, and general API compatibility fixes across
controllers, models, data access, and services.

Done when: `ContosoUniversity.csproj` targets `net10.0` and uses `Microsoft.AspNetCore.Mvc` (no
remaining `System.Web` reference), all NuGet packages are resolved (updated, replaced, or
removed) with zero remaining incompatible/deprecated-and-unused packages, binding redirects are
removed, `Web.config` migrated to `appsettings.json`, solution builds with 0 errors/0 warnings,
existing tests (none found) pass.

## Research findings (file-by-file inventory)

### Project structure (32 .cs files, 25 .cshtml views, 1 project)
- Already SDK-style (`Microsoft.NET.Sdk.Web`) with all packages as `PackageReference` (Task 01).
- Already on **EF Core 3.1.32** — this is an in-place EF Core version bump, not EF6→Core.
- **No authentication wired up** (`AuthorizeAttribute` commented out in `FilterConfig.cs`) — no
  auth migration needed.
- `OutputType=Exe` in current csproj is a leftover from SDK conversion; remove (Sdk.Web infers it).

### Phantom/broken file references in current csproj (pre-existing, not from our conversion)
These `<Content Include>` entries point to files that **do not exist** and have **no git
history** — confirmed via `ls` + `git log --all`: `Content\bootstrap.css`,
`Content\bootstrap.min.css`, `Content\bootstrap.css.map`, `Content\bootstrap.min.css.map`,
`favicon.ico`, `ROLE_SETUP_GUIDE.md`, `Project_Readme.txt`,
`Uploads\TeachingMaterials\course_1045_...jpg`. Safe to drop entirely — SDK-style implicit
globbing doesn't need explicit `<Content>` items for files that do exist, and these never did.

### Global.asax.cs / App_Start → Program.cs mapping
- `Global.asax.cs` `Application_Start()`: calls `AreaRegistration.RegisterAllAreas()` (no areas
  exist — no-op, drop), `FilterConfig.RegisterGlobalFilters` (only registers
  `HandleErrorAttribute` → maps to ASP.NET Core `UseExceptionHandler("/Home/Error")` +
  `UseStatusCodePagesWithReExecute`), `RouteConfig.RegisterRoutes` (single conventional route
  `{controller}/{action}/{id}`, default `Home/Index` → `MapControllerRoute`), `BundleConfig`
  (remove entirely, replace with static tags), and `InitializeDatabase()` (creates
  `SchoolContext` manually and calls `DbInitializer.Initialize(context)` — port into `Program.cs`
  using a DI scope after `var app = builder.Build();`).
- `App_Start/RouteConfig.cs`: `routes.IgnoreRoute("{resource}.axd/{*pathInfo}")` — ASP.NET Core
  static file middleware + routing makes this unnecessary; drop.
- `App_Start/FilterConfig.cs`: only `HandleErrorAttribute` — no ASP.NET Core equivalent
  attribute; use exception-handling middleware instead (see above).
- `App_Start/BundleConfig.cs`: defines bundles `~/bundles/jquery` (jquery-{version}.js),
  `~/bundles/jqueryval` (jquery.validate*), `~/bundles/modernizr` (modernizr-*),
  `~/bundles/bootstrap` (bootstrap.js, respond.js), `~/Content/css` (bootstrap.css, site.css).
  Confirmed Upgrade Option = "remove bundling, use static tags" → replace all
  `@Styles.Render`/`@Scripts.Render` calls with direct `<link>`/`<script>` tags referencing
  `wwwroot/css/*` and `wwwroot/js/*`.

### Data layer
- `Data/SchoolContext.cs`: clean EF Core 3.1 DbContext, no `System.Web` — no changes needed
  beyond the package version bump.
- `Data/SchoolContextFactory.cs`: uses `System.Configuration.ConfigurationManager` to read the
  connection string — replace with an `IDesignTimeDbContextFactory<SchoolContext>`
  implementation reading from `appsettings.json` via `ConfigurationBuilder` (standard EF Core
  Tools design-time pattern), since the app itself will get `SchoolContext` through DI
  (`AddDbContext` in `Program.cs`) and no longer needs this factory at runtime.
- `Data/DbInitializer.cs`: pure EF Core seeding logic, no changes needed — called once from
  `Program.cs` after building the host.

### Services/NotificationService.cs (MSMQ)
- Uses `System.Messaging` (Windows-only MSMQ client) + `ConfigurationManager.AppSettings` +
  `Newtonsoft.Json`. `System.Messaging` does not exist on .NET Core/.NET 10.
- Exact-match skill: `migrating-to-msmq-messaging` — migrate `System.Messaging` →
  `MSMQ.Messaging` NuGet package (same API surface, just a different namespace/package), and
  replace `ConfigurationManager.AppSettings["NotificationQueuePath"]` with an injected
  `IOptions<MessageQueueOptions>` bound from `appsettings.json` (`MessageQueue:QueuePath`).
  This is NOT the `migrate-msmq-to-azure-service-bus` skill — this upgrade keeps MSMQ, it only
  modernizes the hosting framework/config source, per plan.md ("keep MSMQ usage as-is — not in
  scope for this upgrade; only its configuration source moves").
- Register `NotificationService` as a DI service (scoped) in `Program.cs` instead of
  `BaseController` doing `new NotificationService()` in a field initializer.
- Note: MSMQ itself is a Windows-only OS feature; the code will compile fine on Linux/.NET 10,
  but actually sending/receiving messages requires MSMQ installed (Windows only) — this is a
  pre-existing platform constraint, not something this task can or should fix.

### Controllers/BaseController.cs
- Abstract base, `System.Web.Mvc.Controller` → `Microsoft.AspNetCore.Mvc.Controller`.
- Currently instantiates `db = SchoolContextFactory.Create()` and
  `notificationService = new NotificationService()` manually — convert to constructor-injected
  `SchoolContext` and `NotificationService` (DI), stored in `protected` fields for subclasses.
- `Dispose(bool)` override disposing `db`/`notificationService` — DI-managed `SchoolContext`
  (scoped) is disposed by the container automatically; simplest: let DI own both lifetimes
  (constructor injection, scoped), remove manual `Dispose` override entirely.

### Controllers — API compatibility changes needed (verified by reading all 6 controllers)
Common replacements needed across `CoursesController`, `DepartmentsController`,
`HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`:
- `using System.Web.Mvc;` → `using Microsoft.AspNetCore.Mvc;`
- `HttpNotFound()` → `NotFound()`
- `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()` (drop
  `using System.Net;` where only used for this)
- `[Bind(Include = "A,B,C")]` → `[Bind("A,B,C")]` (ASP.NET Core `BindAttribute` ctor takes
  `params string[]`, no named `Include` parameter) — exact list of bound properties stays
  identical, only attribute syntax changes. Occurrences: `CoursesController.Create/Edit`,
  `DepartmentsController.Create/Edit`, `InstructorsController.Create`,
  `StudentsController.Create/Edit`.
- `ActionResult` return type: `Microsoft.AspNetCore.Mvc.ActionResult` exists and is
  source-compatible for `View()`/`RedirectToAction()`/`Json()` — no signature changes needed
  beyond the `using` swap and the two replacements above.
- `[HttpPost]`, `[HttpGet]`, `[ValidateAntiForgeryToken]`, `[ActionName("Delete")]` all exist
  unchanged in `Microsoft.AspNetCore.Mvc`.
- `ViewBag`, `TempData`, `ModelState`, `SelectList` (from
  `Microsoft.AspNetCore.Mvc.Rendering`, not `System.Web.Mvc`) all exist in ASP.NET Core — update
  the `using` for `SelectList` only.

Controller-specific findings:
- **`CoursesController`** (most complex): file upload logic using `HttpPostedFileBase`,
  `Server.MapPath("~/Uploads/TeachingMaterials/")`, `.SaveAs(filePath)` in both `Create` and
  `Edit` POST actions, plus `Server.MapPath(course.TeachingMaterialImagePath)` in `Edit` (delete
  old file) and `DeleteConfirmed` (delete file on course delete). Rewrite:
  - `HttpPostedFileBase teachingMaterialImage` → `IFormFile teachingMaterialImage`
  - `teachingMaterialImage.ContentLength` → `teachingMaterialImage.Length`
  - `teachingMaterialImage.FileName` stays the same property name
  - `Server.MapPath(path)` → inject `IWebHostEnvironment` via a `CoursesController` constructor
    calling `base(...)`, use `Path.Combine(_env.WebRootPath, "Uploads", "TeachingMaterials")` —
    **uploads must move under `wwwroot/Uploads/TeachingMaterials` to be served statically** (not
    root `~/Uploads` as before, since only `wwwroot` is served by `UseStaticFiles()` by default).
    Update `TeachingMaterialImagePath` storage format from
    `~/Uploads/TeachingMaterials/{fileName}` to `/Uploads/TeachingMaterials/{fileName}` (a
    root-relative web path usable directly in `<img src="...">`).
  - `teachingMaterialImage.SaveAs(filePath)` → `using var stream = new FileStream(filePath,
    FileMode.Create); await teachingMaterialImage.CopyToAsync(stream);` — requires making
    `Create`/`Edit` POST actions `async Task<IActionResult>`.
  - `System.IO.File.Delete`/`File.Exists` unchanged (still available).
- **`DepartmentsController`**: standard CRUD + `DbUpdateConcurrencyException` optimistic
  concurrency handling in `Edit` (RowVersion-based) — this is pure EF Core API, no changes
  needed beyond the common replacements above.
- **`InstructorsController`**: uses `TryUpdateModel(instructorToUpdate, "", new string[] {
  "LastName", "FirstMidName", "HireDate", "OfficeAssignment" })` in `Edit` POST — ASP.NET Core's
  `ControllerBase` only exposes **async** `TryUpdateModelAsync` (no sync overload). Convert
  `Edit` POST to `async Task<IActionResult>` and use:
  `await TryUpdateModelAsync(instructorToUpdate, "", i => i.LastName, i => i.FirstMidName, i =>
  i.HireDate, i => i.OfficeAssignment)` (the `Expression<Func<TModel,object>>[]` overload is the
  closest supported equivalent to the old string-array include list).
- **`HomeController`**: no `System.Web`-specific APIs beyond the `using System.Web.Mvc;` swap —
  straightforward. `About()` LINQ group-by over `db.Students` unaffected.
- **`NotificationsController`**: `JsonResult` + `Json(obj, JsonRequestBehavior.AllowGet)` — in
  ASP.NET Core, `Json()` has no `JsonRequestBehavior` parameter and GET requests returning JSON
  are allowed by default; drop the `JsonRequestBehavior.AllowGet` argument entirely.
- **`StudentsController`**: uses `PaginatedList<Student>.Create(...)` — `PaginatedList.cs`
  confirmed to have **no** `System.Web` dependency (already clean), no changes needed there.
  Controller itself only needs the common replacements above (`HttpStatusCodeResult`,
  `HttpNotFound`).

### Models (`Models/*.cs`) — reviewed in full, **no changes needed**
All models (`Course`, `CourseAssignment`, `Department`, `Enrollment`, `ErrorViewModel`
(already present!), `Instructor`, `Notification`, `OfficeAssignment`, `Person`, `Student`) use
only `System.ComponentModel.DataAnnotations`/`.Schema` attributes (`[Required]`,
`[StringLength]`, `[Range]`, `[DataType]`, `[DisplayFormat]`, `[Display]`, `[Column]`,
`[Timestamp]`, `[Key]`, `[DatabaseGenerated]`) — all fully supported as-is on .NET 10, zero
changes required. `ErrorViewModel.cs` already exists with the standard ASP.NET Core shape
(`RequestId`, `ShowRequestId`) — reuse it for `HomeController.Error()`.

### Views (`Views/**/*.cshtml`) — reviewed in full
Good news: `Html.ActionLink`, `Html.BeginForm`, `Html.LabelFor`, `Html.EditorFor`,
`Html.ValidationMessageFor`, `Html.ValidationSummary`, `Html.AntiForgeryToken`, `Html.Raw`,
`@section`/`RenderSection`, `ViewBag`, `@model` all remain available and source-compatible in
ASP.NET Core's `Microsoft.AspNetCore.Mvc.ViewFeatures` — **no Razor syntax changes needed for
those**. Only changes required:
- **Bundling** (`@Styles.Render`/`@Scripts.Render`) — 12 occurrences across 7 files:
  `Views/Shared/_Layout.cshtml` (4: css bundle, modernizr, jquery, bootstrap bundles) and
  `Views/{Departments,Courses,Students,Instructors}/{Create,Edit}.cshtml` (1 each:
  `~/bundles/jqueryval`). Replace with direct `<link>`/`<script src>` tags to `wwwroot/css/*` and
  `wwwroot/js/*` paths (see Static Assets section below for exact file list/paths).
- **`Views/Shared/Error.cshtml`**: `@model System.Web.Mvc.HandleErrorInfo` +
  `HttpContext.Current.IsDebuggingEnabled` — replace with `@model
  ContosoUniversity.Models.ErrorViewModel` and `@if (Model.ShowRequestId)` (standard ASP.NET Core
  default Error.cshtml template), update `HomeController.Error()` to pass
  `new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }`.
- **`Views/Web.config`**: ASP.NET Core Razor views don't use per-folder `web.config` — delete
  the file (it only configured the legacy Razor host/MVC5 handlers, meaningless under Core).
- No `Html.Partial`/`DisplayTemplates`/`EditorTemplates`/`@helper` usage found beyond
  `Html.Raw` (6 call sites, all plain string literals — compatible as-is).

### Static assets — move into `wwwroot/`
- `Content/Site.css`, `Content/notifications.css` → `wwwroot/css/`
- `Scripts/*.js` (all 16 files: jquery*, jquery.validate*, modernizr, bootstrap.js/min.js,
  respond.js, notifications.js, including `.map`/`vsdoc`/`intellisense` files) → `wwwroot/js/`
- **Gap found**: `Content/bootstrap.css`/`bootstrap.min.css` referenced by the old
  `BundleConfig`/csproj **never existed in git** (confirmed via `git log --all`, zero history) —
  a pre-existing broken reference, not something our conversion caused. Fix by extracting
  `bootstrap.css`/`bootstrap.min.css` from the already-restored NuGet package cache
  (`~/.nuget/packages/bootstrap/5.3.3/contentFiles/any/any/wwwroot/css/bootstrap.css` and the
  `.min.css` sibling) into `wwwroot/css/` so the site actually has working Bootstrap styling
  (functional fix, matches the "keep behavior equivalent" migration intent).
- `Uploads/TeachingMaterials/` folder (currently just a `.gitkeep`, the one referenced upload
  file doesn't physically exist either) → move/create under `wwwroot/Uploads/TeachingMaterials/`
  with a `.gitkeep` so `CoursesController`'s upload path exists at first run.
- No `favicon.ico` exists (phantom reference, drop).

### Web.config → appsettings.json mapping
- `<connectionStrings><add name="DefaultConnection" .../>` → `appsettings.json`
  `"ConnectionStrings": { "DefaultConnection": "...same LocalDB string..." }`.
- `<appSettings>` keys: `webpages:Version`/`webpages:Enabled` (System.Web.Pages-only, drop —
  meaningless under Core), `ClientValidationEnabled`/`UnobtrusiveJavaScriptEnabled` (MVC5-only
  flags, client-side validation is always-on via tag helpers in Core, drop),
  `NotificationQueuePath` → `appsettings.json` `"MessageQueue": { "QueuePath":
  ".\\Private$\\ContosoUniversityNotifications" }`, bound to a `MessageQueueOptions` class via
  `IOptions<MessageQueueOptions>`.
- `<system.web>`/`<system.webServer>` sections (compilation/httpRuntime/validation/
  requestFiltering) — all IIS/System.Web hosting config, meaningless under Kestrel; drop
  entirely.
- `<runtime><assemblyBinding>` block (bindingRedirects, ~20 entries) — confirmed Upgrade Option
  = Remove. Delete entirely; not needed/meaningful under .NET 10 assembly resolution.
- Delete `Web.config` (root) and `Views/Web.config` entirely once `appsettings.json` is in place.
- `Web.Debug.config`/`Web.Release.config` — confirmed via `ls`: **do not exist** on disk despite
  being referenced in the old csproj (phantom references) — nothing to migrate/delete there.

### NuGet package plan (from current `ContosoUniversity.csproj`, 45 `PackageReference` entries)
**Remove — obsolete/replaced by .NET 10 framework reference or `Microsoft.NET.Sdk.Web`:**
`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
`Microsoft.Web.Infrastructure`, `NETStandard.Library`, `System.Buffers`,
`System.ComponentModel.Annotations`, `System.Memory`, `System.Numerics.Vectors`,
`System.Runtime.CompilerServices.Unsafe`, `System.Threading.Tasks.Extensions`,
`Microsoft.Bcl.AsyncInterfaces`, `Microsoft.Bcl.HashCode`, `System.Diagnostics.DiagnosticSource`,
`System.Collections.Immutable` (all BCL-polyfill/compat packages built into .NET 10).
`WebGrease` (bundling minification helper, no longer used — remove).

**Remove — unused (grep-confirmed zero usage in any `.cs` file):**
`Antlr` (3.4.1.9004) — grep found **zero** code references to any Antlr type/namespace; only a
leftover `Web.config` binding redirect. Per plan.md, the suggested action was "replace with
Antlr4", but since nothing in the codebase actually uses it, the simpler and cleaner fix is to
**remove it outright** rather than replace with an equally-unused `Antlr4` package.
`Microsoft.Identity.Client` (4.21.1, flagged deprecated) — grep confirmed **zero** code
references anywhere, and no auth is wired up — remove outright.

**Remove — legacy client-asset packages (content now provided as physical `wwwroot` files,
these old-style `contentFiles`-only packages provide no PackageReference-era value):**
`jQuery`, `jQuery.Validation`, `Microsoft.jQuery.Unobtrusive.Validation`, `Modernizr`,
`bootstrap` (keep the physical JS/CSS files already present in `Scripts`/`Content`, moved to
`wwwroot`, instead of relying on the NuGet package's content-copy mechanics).

**Update (version bump, same package):**
- `Microsoft.EntityFrameworkCore`, `.Abstractions`, `.Analyzers`, `.Relational`, `.SqlServer`,
  `.Tools` : 3.1.32 → latest net10.0-supported version (confirm exact version via
  `get_supported_package_version` during implementation).
- `Microsoft.Extensions.*` packages (Caching, Configuration, DependencyInjection, Logging,
  Options, Primitives) — many ship as part of the ASP.NET Core 10 shared framework; remove
  redundant explicit low version pins where the shared framework already supplies them, add
  back explicit versions only where EF Core Tools / design-time tooling requires it.
- `Microsoft.Data.SqlClient` 2.1.4 → latest stable (security fix per assessment NuGet.0004);
  drop `Microsoft.Data.SqlClient.SNI.runtime` (Windows-native-SNI shim for .NET Framework — not
  needed on .NET Core, which uses managed SNI by default) and the corresponding
  `CopySQLClientNativeBinaries` MSBuild `<Target>` in the csproj (entirely .NET-Framework-only).
- `Newtonsoft.Json` 13.0.3 → latest compatible stable (keep — still used directly by
  `NotificationService` for MSMQ message (de)serialization; no serializer migration is in scope
  per the confirmed Upgrade Options).

**Add:**
- `MSMQ.Messaging` (replaces `System.Messaging` `<Reference>`, per
  `migrating-to-msmq-messaging` skill).

## Implementation plan (execution order)
1. Rewrite `ContosoUniversity.csproj`: `TargetFramework` → `net10.0`, drop `OutputType`, drop
   phantom `<Content>` items, drop `System.Messaging`/`System.Configuration`/
   `System.ComponentModel.DataAnnotations`/`System.Data.DataSetExtensions`/`Microsoft.CSharp`/
   `netstandard`/`System.Net.Http` `<Reference>` items (all either built into the .NET 10 shared
   framework or no longer needed), drop the `CopySQLClientNativeBinaries` target, update/add/
   remove `<PackageReference>` items per the plan above.
2. Create `appsettings.json` (+ `appsettings.Development.json`) with `ConnectionStrings` and
   `MessageQueue` sections; add a `MessageQueueOptions` class.
3. Create `Program.cs` (minimal hosting model): `AddControllersWithViews()`,
   `AddDbContext<SchoolContext>`, register `NotificationService` (scoped), configure
   `MessageQueueOptions` via `Configure<T>`, `UseStaticFiles()`, `UseRouting()`,
   `UseExceptionHandler("/Home/Error")` (non-Development) +
   `UseStatusCodePagesWithReExecute("/Home/Error")`, `MapControllerRoute` default route, DB init
   scope block calling `DbInitializer.Initialize`.
4. Delete `Global.asax`, `Global.asax.cs`, `App_Start/` (all 3 files), root `Web.config`,
   `Views/Web.config`.
5. Update `Data/SchoolContextFactory.cs` → `IDesignTimeDbContextFactory<SchoolContext>` reading
   `appsettings.json`.
6. Update `Services/NotificationService.cs`: `System.Messaging` → `MSMQ.Messaging`,
   constructor-inject `IOptions<MessageQueueOptions>` instead of `ConfigurationManager`.
7. Update `Controllers/BaseController.cs`: constructor-injected `SchoolContext db`,
   `NotificationService notificationService`; drop manual `Dispose` override.
8. Update all 6 controllers per the API-compatibility notes above (namespaces, `NotFound()`,
   `BadRequest()`, `[Bind("...")]`, async file upload in `CoursesController`, async
   `TryUpdateModelAsync` in `InstructorsController`, drop `JsonRequestBehavior` in
   `NotificationsController`).
9. Update `HomeController.Error()` to return `ErrorViewModel`.
10. Move `Content/*` → `wwwroot/css/`, `Scripts/*` → `wwwroot/js/`, extract missing
    `bootstrap.css`/`bootstrap.min.css` from the NuGet cache into `wwwroot/css/`, create
    `wwwroot/Uploads/TeachingMaterials/.gitkeep`.
11. Update `Views/Shared/_Layout.cshtml` and the 6 Create/Edit views to use static
    `<link>`/`<script>` tags instead of `@Styles.Render`/`@Scripts.Render`.
12. Update `Views/Shared/Error.cshtml` to the standard ASP.NET Core `ErrorViewModel` template.
13. Remove `Properties/AssemblyInfo.cs` (its values are generic placeholders with no
    project-specific meaning worth preserving) — let the SDK auto-generate assembly info; check
    for duplicate-attribute conflicts during build.
14. `dotnet build` the solution, fix all compiler errors/warnings in one bounded pass
    (All-at-Once strategy — no partial/incremental TFM state).
15. Re-run `discover_test_projects` to confirm no test projects exist (none found so far).
16. Manually smoke-check `dotnet run` boots without startup exceptions if time/environment
    allows (no SQL Server/LocalDB available on this Linux agent — expect `EnsureCreated()` to
    fail at runtime against LocalDB connection string; this is an environment limitation, not a
    code defect, and should be documented rather than treated as a build-blocking failure).
17. Write `progress-details.md` documenting all changes, then `complete_task`.

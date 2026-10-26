# Upgrade Plan — ContosoUniversity to .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project solution — no dependency graph to tier |
| Project Approach | In-place rewrite | Web project has 6 controllers, low complexity, no live-deployment constraint |
| Unsupported Packages | Resolve Inline | Small set of incompatible packages, all with known replacements (built-in ASP.NET Core equivalents or current NuGet versions) |
| Unsupported API Handling | Fix Inline | Breaking changes are System.Web removal — mechanical, well-understood replacements |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach confirmed, isolated System.Web usage |
| Assembly Binding Redirects | Remove | Not needed — modern .NET uses unified assembly versions via NuGet |
| Configuration Migration | Migrate to appsettings.json | Connection string + small custom appSettings move cleanly |
| Nullable Reference Types | Not enabled | Out of scope — avoid unrelated churn across the whole codebase |
| Entity Framework | N/A (already EF Core) | Project already uses EF Core 3.1.32 referenced via raw HintPath; upgrade to a currently-supported EF Core version in place |

## Selected Strategy

**All-At-Once** — the single project (`ContosoUniversity.csproj`) is upgraded in one
atomic operation: SDK-style conversion, TFM retarget to `net10.0`, and ASP.NET Core
hosting-model migration.
**Rationale**: 1 project, no dependency graph, confirmed In-place rewrite approach.

## Project List

- `ContosoUniversity.csproj` — ASP.NET MVC 5 web application (legacy csproj,
  `packages.config`, `System.Web` hosting) → SDK-style, `net10.0`,
  ASP.NET Core MVC hosting model.

## Tasks

### 01-prerequisites-and-sdk-style-conversion: Verify toolchain and convert to SDK-style project

Verify the .NET 10 SDK is installed and usable in this environment (already confirmed
during pre-initialization). Convert `ContosoUniversity.csproj` from the legacy
(non-SDK) web application project format to SDK-style, replacing `packages.config`
with `PackageReference` items, while staying on `net48` for this task (structural
change only — no TFM change yet, per planning rules that keep SDK conversion and
TFM upgrade as separate concerns). Remove VS-only constructs that don't apply to
SDK-style projects (`ProjectTypeGuids`, `FlavorProperties`/`WebProjectProperties`,
`ToolsVersion`, `AssemblyInfo.cs` duplication with SDK-generated attributes, implicit
`Compile`/`Content` globbing replacing explicit `<Compile Include>`/`<Content Include>`
items).

**Research starting points**: current `ContosoUniversity.csproj` has ~40 `<Reference>`
items (many hand-added `HintPath`s to `packages\*` folders for EF Core 3.1.32,
`Microsoft.Data.SqlClient`, `Microsoft.Extensions.*` — these were manually wired
against `packages.config`, not true PackageReference); `packages.config` lists 44
packages. Legacy MSBuild import of `Microsoft.WebApplication.targets` is unavailable
in this Linux CI environment (VS-only), so this project cannot be MSBuild-evaluated
in its current legacy form — reinforcing the need for the SDK-style conversion.

**Done when**: `ContosoUniversity.csproj` is SDK-style (`<Project Sdk="...">`),
`packages.config` is removed, all packages are `PackageReference` items, and the
project still targets `net48` pending the TFM task next.

### 02-aspnet-core-migration: Migrate to .NET 10 / ASP.NET Core hosting model

Retarget `ContosoUniversity.csproj` to `net10.0` and migrate the application from
the `System.Web`/ASP.NET MVC 5 hosting model to the ASP.NET Core hosting model
(direct migration — no `Microsoft.AspNetCore.SystemWebAdapters` shim, per the
confirmed System.Web Adapters option). This is the core task and covers:

- Replace `Global.asax`/`Global.asax.cs` (`HttpApplication.Application_Start`) with
  `Program.cs` top-level statements using `WebApplicationBuilder`/`WebApplication`,
  registering MVC services (`AddControllersWithViews`), Kestrel, and
  `app.MapControllerRoute` (replacing `App_Start/RouteConfig.cs`).
- Replace `App_Start/FilterConfig.cs` global `HandleErrorAttribute` registration with
  ASP.NET Core exception-handling middleware (`UseExceptionHandler`/`UseStatusCodePages`
  in non-development, developer exception page in development).
- Replace `App_Start/BundleConfig.cs` (`System.Web.Optimization` bundling of jQuery,
  jQuery Validation, Modernizr, Bootstrap, respond.js) — there is no ASP.NET Core
  equivalent package; move the static assets (`Content/`, `Scripts/`) under `wwwroot/`
  and reference them directly via `<script>`/`<link>` tags in `_Layout.cshtml`, enabling
  `UseStaticFiles()`.
- Migrate `Controllers/*.cs` (`BaseController`, `HomeController`,
  `NotificationsController`, `StudentsController`, `CoursesController`,
  `InstructorsController`, `DepartmentsController`) from `System.Web.Mvc.Controller`/
  `ActionResult` to `Microsoft.AspNetCore.Mvc.Controller`/`IActionResult`; check each
  for `HttpContext.Current`, `Server.MapPath`, `Session`, `Request.Files`
  (`NotificationsController`/teaching-material upload per `TEACHING_MATERIAL_UPLOAD.md`
  looks likely to use file upload APIs that need `IFormFile`), and `TempData`/`ViewBag`
  usage that differs under Core.
- Migrate `Views/**/*.cshtml` to ASP.NET Core Razor: remove `Views/Web.config` (not
  needed), add `_ViewImports.cshtml` (`@using`, `@addTagHelper`), verify `_ViewStart.cshtml`
  and `_Layout.cshtml` compile against Core's Razor runtime, confirm Html helpers used
  (`Html.ActionLink`, `Html.BeginForm`, validation scripts) have Core equivalents.
- Upgrade EF Core from 3.1.32 (out of support, referenced via manual HintPath) to a
  currently supported EF Core version compatible with `net10.0`, via `PackageReference`
  for `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`,
  `Microsoft.EntityFrameworkCore.Tools`; update `Data/SchoolContext.cs`,
  `Data/DbInitializer.cs`, `Data/SchoolContextFactory.cs` for any EF Core 3.1→10 API
  changes; move database initialization from `Global.asax.cs`
  (`ConfigurationManager.ConnectionStrings` + manual `DbContextOptionsBuilder`) into
  `Program.cs` DI registration (`AddDbContext`) reading from `appsettings.json`.
- Replace `Microsoft.Data.SqlClient` 2.1.4 and its `Microsoft.Data.SqlClient.SNI.runtime`
  native-binary post-build copy step (`CopySQLClientNativeBinaries` MSBuild target) with
  a current `Microsoft.Data.SqlClient` version — modern SqlClient/EF Core SqlServer
  provider no longer needs manual native SNI DLL copying.
- Migrate `Web.config` settings to `appsettings.json`: `DefaultConnection` connection
  string, and the custom `NotificationQueuePath` appSetting consumed by
  `Services/NotificationService.cs` (check whether it depends on `System.Messaging`/MSMQ,
  which is Windows-only and has no first-class cross-platform .NET 10 package — if so,
  document as a known limitation/risk and keep functioning on Windows or adapt to a
  cross-platform mechanism). Remove `Web.config` `<runtime><assemblyBinding>` binding
  redirects entirely (not needed; modern .NET unifies assembly versions through NuGet),
  and remove `Web.Debug.config`/`Web.Release.config` XML transforms in favor of
  `appsettings.{Environment}.json`.
- Update `packages.config`-era client-library packages removed during SDK-style
  conversion (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
  `Microsoft.AspNet.Web.Optimization`, `Microsoft.Web.Infrastructure`, `WebGrease`,
  `Antlr`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`) — all removed/obsoleted
  by the ASP.NET Core hosting model; keep `Newtonsoft.Json` (no requirement in scope to
  migrate to `System.Text.Json`).
- Fix any remaining compilation errors across controllers/views/data access in a single
  bounded pass (per All-at-Once execution guidelines — not an open-ended retry loop).

**Known risks**: `System.Messaging` (MSMQ) usage in `Services/NotificationService.cs`
if present is Windows-only with no modern cross-platform package — flag explicitly
rather than silently stub. `System.Web.Optimization` bundling has no direct Core
replacement — static file serving is the pragmatic substitute given there's no
existing JS/CSS build pipeline. `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`
(Roslyn-based view precompilation on Framework) is not needed under ASP.NET Core's
Razor compilation model.

**Done when**: `ContosoUniversity.csproj` targets `net10.0`, the app starts via
`Program.cs`/`WebApplicationBuilder` with no `System.Web`/`Global.asax` dependency,
all controllers/views compile against `Microsoft.AspNetCore.Mvc`, EF Core is upgraded
to a supported version and the app runs its DB initializer through DI, and
`Web.config` settings are represented in `appsettings.json`.

### 03-final-validation: Build, test, and document remaining risks

Perform final validation for the upgraded solution: restore packages, build with
zero errors and zero warnings in the project touched by this upgrade, run the
existing test suite (if any exists) and fix any failures caused by the migration,
and re-check for known-vulnerable or out-of-support packages (EF Core 3.1.x is out
of support; confirm no such versions remain in the dependency graph after the
upgrade). Document any deferred/out-of-scope items (e.g., MSMQ-based notification
delivery, client-side asset bundling/minification) as follow-up recommendations
rather than blocking issues.

**Done when**: `dotnet build` succeeds with 0 errors/0 warnings, `dotnet test` passes
(or it is documented that no automated tests exist in the repository), and no
known-vulnerable/out-of-support package versions remain referenced by the project.

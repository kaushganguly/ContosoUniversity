# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project solution — no dependency graph to manage. |
| Project Approach | In-place rewrite | 1 web project, 6 controllers, 3392 LOC, Low difficulty assessment — small enough for a direct one-pass rewrite. |
| Unsupported Packages | Resolve Inline | Only 1 package without a known replacement (Microsoft.AspNet.Web.Optimization) — small enough to research inline. |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach confirmed, 0 `HttpContext.Current` usages found. |
| Assembly Binding Redirects | Document and Review Before Removing | 12 redirect entries present (>10 threshold) — review each before removal. |
| Nullable Reference Types | Leave Disabled | No explicit team request to enable; kept out of scope to reduce the size of this migration. |
| Test Coverage | Skip | Per task success criteria: `generateNewUnitTests=false`; no existing test projects in the repo. |

### Selected Strategy
**All-At-Once** — Single project upgraded in one atomic pass.
**Rationale**: 1 project total, .NET Framework detected (net48, non-SDK-style) → All-at-Once per strategy default logic for single-project Framework solutions.

## Project List

- **ContosoUniversity.csproj** — ASP.NET MVC 5 web application (System.Web), non-SDK-style, `packages.config`, targets `net48` → `net10.0`. 45 NuGet packages (24 need upgrade, 2 incompatible/superseded by framework references, 1 with a known security vulnerability — `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1), 83 code files / 3392 LOC, 12 binding-redirect issues (6 mandatory conflicts), uses EF Core 3.1.32 (already EF Core, not EF6), ASP.NET MVC 5/Razor/Web Optimization (bundling), MSMQ notification queue (`NotificationQueuePath` appSetting / `Services/` notification system).

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Confirm the .NET 10 SDK is installed and usable for this upgrade (and that no `global.json` pins an incompatible SDK), then convert `ContosoUniversity.csproj` from the legacy (`ToolsVersion="15.0"`, `ProjectTypeGuids` Web Application, ) project format to SDK-style, on its **current** target framework (`net48`) — a structural change only, not a TFM bump. This includes migrating `packages.config` (45 packages) to `PackageReference` as part of the conversion. Several packages are already provided implicitly by the SDK/framework reference once converted (e.g. `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure`, `System.Buffers`, `System.Memory`, `NETStandard.Library`) — drop these where the conversion tooling identifies them as redundant. Review the 12 binding-redirect entries in `Web.config` (6 flagged as mandatory conflicts against auto-generated versions) and remove any that no longer apply once packages are `PackageReference`-based.

Assessment signals: `Project.0001` (project file needs SDK-style conversion), `Project.0002` (target framework needs to change — handled in task 02), `Binding.0006`/`Binding.0007` (manual redirect conflicts / forced downgrades).

**Done when**: `ContosoUniversity.csproj` is SDK-style (`<Project Sdk="...">`), still targets `net48`, uses `PackageReference` (no `packages.config`), reviewed binding redirects are resolved/removed where no longer needed, and the project still builds on `net48`.

### 02-net10-upgrade-aspnetcore-migration: Upgrade to net10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

Upgrade `ContosoUniversity.csproj` target framework from `net48` to `net10.0` and migrate the ASP.NET MVC 5 (`System.Web`) web application in-place to ASP.NET Core MVC, per the confirmed **Direct Migration to ASP.NET Core APIs** option (no System.Web Adapters shim layer — consistent with 0 `HttpContext.Current` usages found). This is a full-stack migration covering: the project host (`Program.cs`/minimal hosting replacing `Global.asax.cs` and `App_Start/*` — `BundleConfig.cs`, `FilterConfig.cs`, `RouteConfig.cs`), configuration (`Web.config` `appSettings`/`connectionStrings`/`system.web` → `appsettings.json` + `IConfiguration`/`IOptions`; config is simple, no custom sections or environment transforms), dependency injection (the app already partially uses `Microsoft.Extensions.DependencyInjection` in `Global.asax.cs` for EF Core — extend this to the ASP.NET Core built-in DI container), 6 MVC controllers (`BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`), Razor views (including shared layout, client validation via jQuery/jQuery.Validation/jQuery.Unobtrusive.Validation), routing (`App_Start/RouteConfig.cs`, `AreaRegistration`), filters (`App_Start/FilterConfig.cs`), and bundling (`App_Start/BundleConfig.cs`, `System.Web.Optimization`/`Microsoft.AspNet.Web.Optimization` — flagged by the assessment, `Feature.0001`, as not supported in .NET Core; replace with direct `<script>`/`<link>` tags per the confirmed Resolve Inline option).

Also upgrade all NuGet packages for the new TFM: EF Core 3.1.32 → 10.0.15 (all `Microsoft.EntityFrameworkCore.*` packages), `Microsoft.Extensions.*` 3.1.32 → 10.0.15, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (addresses the known security vulnerability flagged by the assessment, `NuGet.0004`), `Newtonsoft.Json` 13.0.3 → 13.0.4, `System.Runtime.CompilerServices.Unsafe` → 6.1.2, `Antlr` 3.4.1.9004 → confirm actual usage and either replace with `Antlr4` 4.6.6 or remove if unused, and drop packages superseded by framework references per `NuGet.0003` (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure`, `NETStandard.Library`, `System.Buffers`, `System.ComponentModel.Annotations`, `System.Memory`, `System.Numerics.Vectors`, `System.Threading.Tasks.Extensions`). `Microsoft.Identity.Client` 4.21.1 is flagged deprecated — confirm it is still actually used before deciding whether to upgrade or remove it.

Research starting points: inventory all `System.Web`, `System.Web.Mvc`, `System.Web.Optimization`, `System.Web.Routing` usages across `Controllers/`, `App_Start/`, `Global.asax.cs`; read `Views/Web.config` (separate from the root `Web.config`) for Razor view engine configuration that needs an ASP.NET Core equivalent; check `NOTIFICATION_SYSTEM_README.md` / `Services/` for the MSMQ notification queue (`NotificationQueuePath` appSetting) — MSMQ is Windows-only and has no first-class .NET 10 package, so confirm how this should carry forward (e.g. an MSMQ-compatible package, or documenting it as a residual Windows dependency) before assuming a particular replacement.

**Done when**: the project targets `net10.0`; all package references are at .NET 10-compatible versions and the known `Microsoft.Data.SqlClient` vulnerability is fixed; ASP.NET MVC 5 constructs are replaced with ASP.NET Core equivalents (`Program.cs`, endpoint routing, native static-asset references instead of bundling, `appsettings.json` configuration, ASP.NET Core DI); `Global.asax(.cs)` and `App_Start/` are removed or reduced to only what cannot move to `Program.cs`; the whole solution builds with 0 errors and 0 warnings; and any existing automated tests pass (none exist today — `generateNewUnitTests` was declined by the user, so none are added).

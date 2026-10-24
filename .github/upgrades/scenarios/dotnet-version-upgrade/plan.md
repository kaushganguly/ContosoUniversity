# Upgrade Plan — ContosoUniversity → .NET 10.0

## Upgrade Options

| Option | Selected | Rationale |
|---|---|---|
| Upgrade Strategy | All-at-Once | Single project in solution |
| Project Approach | In-place | No existing ASP.NET Core host; full in-place migration requested |
| Test Coverage | Skip | `generateNewUnitTests=false`; no existing test project |

### Selected Strategy
**All-At-Once** — All work for the single project proceeds as one upgrade (split into
a prerequisite, a structural SDK-style conversion, the main TFM/hosting/package
upgrade, and final validation — per the "never merge SDK-style conversion with TFM
upgrade" rule).
**Rationale**: 1 project, 1 solution, no test projects, no other dependents. Assessment
found a legacy ASP.NET MVC 5 (`System.Web`) project needing full ASP.NET Core migration
on .NET 10.0.

## Projects In Scope

| Project | Current | Target |
|---|---|---|
| ContosoUniversity.csproj | net48, legacy csproj, `packages.config`, ASP.NET MVC 5 (`System.Web`) | net10.0, SDK-style (`Microsoft.NET.Sdk.Web`), `PackageReference`, ASP.NET Core |

## Tasks

### 01-prerequisites: Verify toolchain and establish baseline

Verify the .NET 10.0 SDK is installed and usable in this environment, confirm there is
no `global.json` pinning an incompatible SDK version, and capture a baseline inventory
of the current application behavior to validate against after migration: the full route
list (`RouteConfig.cs` — one conventional route `{controller}/{action}/{id}` plus the
`{resource}.axd/{*pathInfo}` ignore route), the controller/action inventory (6
controllers, no Web API, no auth, no OWIN), the `Web.config` settings that must carry
forward (`DefaultConnection` connection string, `NotificationQueuePath` app setting),
and the static-asset bundles defined in `BundleConfig.cs`. No `.sln`-level tooling gate
exists beyond the base SDK check since there is only one project.

**Done when**: `.NET 10.0` SDK confirmed installed and selectable for this repo (no
incompatible `global.json`), and the baseline inventory above is recorded in the task's
working notes for later verification.

### 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert the legacy non-SDK-style `ContosoUniversity.csproj` (`ToolsVersion="15.0"`,
`<Project ... xmlns="http://schemas.microsoft.com/developer/msbuild/2003">`,
`packages.config`) to SDK-style format. This is a purely **structural** change — it
does not yet touch the target framework or the ASP.NET Core hosting migration, per the
rule that SDK-style conversion must never be merged with the TFM upgrade task. Migrate
all 44 `packages.config` entries to `<PackageReference>` items (the actual version
bumps and removal of ASP.NET-Framework-only packages happen in the next task — this
task only changes the *mechanism* of referencing packages, preserving current
versions/behavior as closely as the format allows). Remove the old-style web-specific
project elements that have no purpose once the project is SDK-style (`ProjectTypeGuids`,
`IISExpress*` settings can be dropped once the SDK template supersedes them in task 03,
but the `.csproj` format itself — `<Project Sdk="...">`, implicit file globbing, etc. —
changes here).

Known risk: the project currently relies on `Microsoft.WebApplication.targets` (a
Visual Studio component unavailable on this Linux build agent), which is exactly the
import this conversion removes — so this task is also what unblocks building the
project in this CI environment at all.

**Done when**: `ContosoUniversity.csproj` uses the SDK-style `<Project Sdk="...">`
format, `packages.config` is removed, every package is referenced via
`<PackageReference>`, and the project still loads/restores (build may still fail at
this point if TargetFramework hasn't moved yet — full compilation success is validated
in task 03, not here).

### 03-aspnet-core-migration: Upgrade to net10.0 and migrate ASP.NET MVC 5 hosting to ASP.NET Core

Upgrade `ContosoUniversity.csproj`'s `TargetFramework` to `net10.0` with SDK
`Microsoft.NET.Sdk.Web`, and migrate the entire `System.Web`-based ASP.NET MVC 5
hosting model to ASP.NET Core in-place (single project, no side-by-side host — old and
new code live in the same project, there is nothing to proxy). This is the core task
of the upgrade and covers, in order per the `migrating-aspnet-framework-to-core`
orchestration skill (In-Place mode):

- **Project/package updates**: bump `Microsoft.EntityFrameworkCore*` (6 packages, currently
  3.1.32) and `Microsoft.Data.SqlClient` (currently 2.1.4) to versions compatible with
  net10.0; keep `Newtonsoft.Json` (currently 13.0.3, upgrade to latest 13.x — used
  explicitly by `NotificationService` and requested to be retained); remove
  `Microsoft.AspNet.Mvc`/`Razor`/`WebPages`/`Web.Optimization`,
  `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure`,
  `WebGrease`, `Antlr`, `Microsoft.jQuery.Unobtrusive.Validation`,
  `Microsoft.Identity.Client`, `NETStandard.Library`, and the standalone BCL shim
  packages (`System.Buffers`, `System.Memory`, etc.) that are superseded by the net10.0
  shared framework; replace `System.Messaging` with the `MSMQ.Messaging` NuGet package
  (load `migrating-to-msmq-messaging` first) used by `Services/NotificationService.cs`.
- **Entry point and host**: replace `Global.asax`/`Global.asax.cs` with `Program.cs`
  using the minimal `WebApplication` host.
- **Configuration**: migrate `Web.config` (`<connectionStrings>` → `appsettings.json`
  `ConnectionStrings`, `<appSettings>` `NotificationQueuePath` → an options-bound
  `MessageQueueOptions` section) and replace all `ConfigurationManager.*` usage
  (`SchoolContextFactory`, `NotificationService`, `Global.asax.cs`) with `IConfiguration`
  / `IOptions<T>` injected via DI.
- **DI container**: register `SchoolContext` (via `AddDbContext`), `NotificationService`,
  and other services in `Program.cs`; replace the manual `new NotificationService()` /
  static `SchoolContextFactory.Create()` patterns in `BaseController` with constructor
  injection.
- **Controllers** (6: `BaseController`, `HomeController`, `StudentsController`,
  `CoursesController`, `DepartmentsController`, `InstructorsController`,
  `NotificationsController`): change namespaces from `System.Web.Mvc` to
  `Microsoft.AspNetCore.Mvc`; migrate routing (load `migrating-mvc-routing` for
  `RouteConfig.cs` → `Program.cs` `MapControllerRoute`); fix known incompatible APIs —
  `HttpStatusCodeResult` → `StatusCode()`, `HttpNotFound()` → `NotFound()`,
  `JsonRequestBehavior.AllowGet` (drop, no Core equivalent needed), `HttpPostedFileBase`
  → `IFormFile` + `IWebHostEnvironment` (file upload in `CoursesController`), the
  Framework-only `TryUpdateModel(model, prefix, string[] properties)` overload in
  `InstructorsController.Edit` → async expression-based `TryUpdateModelAsync`.
- **Middleware pipeline**: reconstruct equivalent behavior for the (minimal) pipeline —
  global `HandleErrorAttribute` from `FilterConfig.cs` → exception-handling middleware /
  `UseExceptionHandler`; no `HttpModules`/`HttpHandlers` beyond the framework defaults
  were found.
- **Authentication**: not applicable — no auth mechanism present in this app.
- **Views and static assets**: migrate 27 `.cshtml` views — remove
  `@Scripts.Render`/`@Styles.Render` (found in `_Layout.cshtml` and 6 Create/Edit
  views) in favor of direct `<script>`/`<link>` references; add `_ViewImports.cshtml`
  with Tag Helper imports; move `Content/` and `Scripts/` static assets to `wwwroot/`
  and add `app.UseStaticFiles()`.
- **Cleanup**: remove `App_Start/` (`RouteConfig.cs`, `FilterConfig.cs`,
  `BundleConfig.cs`), `Global.asax`/`Global.asax.cs`, `packages.config` remnants (if
  any), and any remaining `System.Web` references.

**Done when**: `ContosoUniversity.csproj` targets `net10.0`; `dotnet build` succeeds
with 0 errors and 0 warnings; the app starts under Kestrel (`dotnet run`, smoke-checked
non-interactively); all 6 controllers compile against `Microsoft.AspNetCore.Mvc`; no
`System.Web` or `System.Messaging` references remain anywhere in the project; routes,
configuration keys, and the notification queue path from the task 01 baseline are all
reachable through their ASP.NET Core equivalents.

### 04-final-validation: Final build/test validation and documentation

Run a full build of the upgraded project, verify zero errors and zero warnings, confirm
no test projects exist in the solution (so `passUnitTests` is vacuously satisfied — no
new tests are generated per `generateNewUnitTests=false`), re-confirm no `System.Web`
package or namespace references remain (`dotnet list package` / source search), and
document any deferred/manual-follow-up items (e.g., MSMQ functional testing requires a
Windows host; bundling/minification is no longer applied, assets are now served
unbundled).

**Done when**: Solution builds cleanly, the acceptance checklist from
`migrating-aspnet-framework-to-core` is satisfied, and `progress-details.md` /
final summary documents the outcome against all four success criteria
(`passBuild`, `generateNewUnitTests`, `passUnitTests`, `securityComplianceCheck`).

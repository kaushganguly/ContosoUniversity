# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Selected Strategy
**All-At-Once** — Single project (ContosoUniversity.csproj) targets .NET Framework; no dependency graph to manage, so the solution is upgraded in one atomic pass rather than tier-by-tier.
**Rationale**: 1 project, net48, "Low" difficulty rating in assessment.md, 7 controllers, 3,392 LOC.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, no dependency graph to manage |
| Project Approach | Web Projects: In-place rewrite | Small project (7 controllers, 3,392 LOC, Low difficulty), no continuous-deployment constraint |
| Unsupported Packages | Resolve Inline | Only 1 package without a direct replacement (Microsoft.AspNet.Web.Optimization) |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small web project, in-place approach, zero `HttpContext.Current` usages in codebase |
| Assembly Binding Redirects | Document and Review Before Removing | 12 redirects present (>10), including 2 flagged conflicts (manual vs auto-generated, forced downgrade) |
| Nullable Reference Types | Leave Disabled | Keep scope focused on framework migration; enable separately afterward |

## Project List

- **ContosoUniversity.csproj** (web application, ASP.NET MVC 5 on .NET Framework 4.8, legacy-style, `packages.config`) — the only project in the solution. Contains Controllers, Views (Razor), Models, EF Core 3.1 `SchoolContext` data layer, `NotificationService` (MSMQ-based), `LoggingService`, and `Global.asax` application startup.

## Tasks

### 01-prerequisites: Verify toolchain and inventory current state

Confirm the .NET 10 SDK is installed and usable for this upgrade, and record a baseline of the current solution before any changes: current target (`net48`), legacy (non-SDK-style) project format, `packages.config` package management, and the 12 assembly binding redirects in `Web.config` (2 flagged as conflicting — `Binding.0006` manual redirect conflicts with auto-generated version, `Binding.0007` forces a version downgrade). No code changes in this task — it only validates environment readiness and captures the pre-upgrade snapshot referenced by later tasks.

**Done when**: .NET 10 SDK confirmed installed and usable (`validate_dotnet_sdk_installation`); baseline state (TFM, project format, package manager, binding redirect list) recorded in this task's notes.

### 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert `ContosoUniversity.csproj` from the legacy (`ToolsVersion`-based) project format to SDK-style, migrating `packages.config` (48 entries) to `PackageReference`, while the project **stays on `net48`** — this is a structural change only, not a framework retarget. This must be a separate, validated step from the TFM/ASP.NET Core migration in task 03, per .NET Framework migration planning rules (SDK conversion and TFM upgrade have different failure modes and must not be conflated). The project currently sets `OutputType=Library` with `ProjectTypeGuids` for an MVC web application — SDK-style conversion must preserve the ability to still build as a legacy ASP.NET MVC app on `net48` immediately after this task, before task 03 retargets it.

**Done when**: `ContosoUniversity.csproj` is SDK-style (`Sdk="Microsoft.NET.Sdk.Web"` or equivalent), all 48 packages reference via `PackageReference`, `packages.config` is removed, and the project still builds and targets `net48`.

### 03-upgrade-to-net10-aspnetcore: Retarget to net10.0 and migrate ASP.NET MVC to ASP.NET Core MVC

Retarget `ContosoUniversity.csproj` to `net10.0` and migrate the full ASP.NET MVC 5 (`System.Web`) application to ASP.NET Core MVC, in place (no side-by-side host, no `Microsoft.AspNetCore.SystemWebAdapters` — see confirmed Project Approach / System.Web Adapters options above). This is the core task and covers:

- **Hosting & startup**: replace `Global.asax.cs` (`Application_Start`, `InitializeDatabase`) with ASP.NET Core `Program.cs`/minimal hosting model; migrate `App_Start/RouteConfig.cs` (routes.MapRoute) to endpoint routing (`MapControllerRoute`); migrate `App_Start/FilterConfig.cs` global filters; remove `App_Start/BundleConfig.cs` entirely — `System.Web.Optimization` bundling/minification is not supported on .NET Core (assessment `Feature.0001`) and must be replaced with direct `<script>`/`<link>` tags (or a modern bundler) referencing content under `wwwroot`.
- **Packages**: update 26 packages flagged "upgrade recommended" including `Microsoft.EntityFrameworkCore*` 3.1.32 → 10.0.x and `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (addresses the one security vulnerability found in assessment). Remove packages whose functionality is now part of the framework reference (e.g. `Microsoft.AspNet.Razor`, `System.Web.Mvc`, `System.Web.WebPages`), and remove the incompatible `Microsoft.AspNet.Web.Optimization` package (resolved inline per the confirmed Unsupported Packages option — no direct replacement package, functionality replaced by static asset references as above). `Microsoft.Identity.Client` 4.21.1 is flagged deprecated — upgrade to latest supported version.
- **Data layer**: `Data/SchoolContext.cs`, `SchoolContextFactory.cs`, `DbInitializer.cs` move from `ConfigurationManager.ConnectionStrings` to `appsettings.json` + `IConfiguration`/options pattern; EF Core 3.1 → 10 API compatibility review.
- **Controllers/Views/Models**: migrate all 7 controllers (`BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`) and their Razor views (Students, Courses, Instructors, Departments, Home, Notifications, Shared) to ASP.NET Core MVC conventions; migrate model binding/validation attributes; `Models/SchoolViewModels` reviewed for any `System.Web`-specific types.
- **Services**: `Services/NotificationService.cs` uses `System.Messaging`/`MessageQueue` (MSMQ) against queue path configured via `appSettings:NotificationQueuePath` — migrate to the `MSMQ.Messaging` NuGet package for .NET Core compatibility and move queue configuration to `appsettings.json`. `Services/LoggingService.cs` reviewed for any `System.Web`/Framework-only dependencies.
- **Configuration**: migrate `Web.config` `appSettings`/`connectionStrings` to `appsettings.json`; remove the 12 assembly binding redirects (not applicable to SDK-style/.NET Core assembly resolution) — the 2 flagged conflicts (`Binding.0006`, `Binding.0007`) should be reviewed first per the confirmed "Document and Review" option to confirm no underlying version conflict is being masked, then removed.
- **Authorization filters**: `FilterConfig.cs` has the global `[Authorize]` filter commented out — confirm whether role-based authorization is implemented elsewhere (controller-level attributes) and preserve equivalent ASP.NET Core `[Authorize]`/policy behavior.

Known risks: no `HttpContext.Current` usage was found in the codebase (low risk for direct migration), but `HttpApplication` lifecycle events, bundling, and MSMQ integration are all Framework-specific and need direct ASP.NET Core replacements. No OData or externally-versioned wire-contract concerns were found (no Web API/OData packages detected).

**Done when**: Project targets `net10.0`; application builds with 0 errors; all Framework-only APIs (`System.Web.*`, `System.Web.Mvc`, `System.Web.Optimization`, `System.Web.Routing`) are removed and replaced with ASP.NET Core equivalents; EF Core and all other packages updated to versions compatible with `net10.0` (including the `Microsoft.Data.SqlClient` security fix); MSMQ notification flow uses `MSMQ.Messaging`; configuration reads from `appsettings.json`.

### 04-final-validation: Build, test, and document follow-ups

Perform a full solution build and run the existing test suite (if any exists — none was found under the current project; confirm during execution), fix any remaining warnings introduced by the migration in files touched by this upgrade (per workflow rule: projects modified should build warning-free), and document any deferred recommendations (e.g., confirming the binding-redirect review from task 03, re-enabling the commented-out global `[Authorize]` filter if appropriate, revisiting Nullable Reference Types later per the confirmed "Leave Disabled" default).

**Done when**: Solution builds with 0 errors and 0 warnings in modified files; all existing tests pass (or absence of tests is explicitly confirmed); deferred recommendations documented in `progress-details.md`.

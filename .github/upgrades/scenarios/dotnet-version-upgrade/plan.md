# Upgrade Plan — ContosoUniversity → .NET 10.0

## Selected Strategy

**All-At-Once** — Single project solution (1 total project); no dependency graph to manage.
**Rationale**: `.NET Framework detected` + `single project` → All-at-Once per the framework-migration strategy override (fixed, no alternatives).

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, no dependency graph to manage |
| Project Approach (Web Projects) | In-place rewrite | 7 controllers, 3,392 LOC, Low complexity per assessment — small enough for a direct one-pass rewrite |
| Unsupported Packages | Resolve Inline | Only 1 package without a known replacement (`Microsoft.AspNet.Web.Optimization`) |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small in-place web project, no `HttpContext.Current` usage found |
| Assembly Binding Redirects | Remove Binding Redirects | Boilerplate NuGet-generated redirects; moot once the `<runtime>` section is dropped entirely in the ASP.NET Core rewrite |
| Nullable Reference Types | Leave Disabled | Kept out of scope to focus the rewrite on the stated requirements; can be a follow-up effort |
| Test Coverage | Skip | Assessment did not recommend it; user's success criteria sets `generateNewUnitTests=false` |

## Project List

| Project | Current | Target | Format |
|---------|---------|--------|--------|
| ContosoUniversity.csproj | net48 (ASP.NET MVC 5, System.Web) | net10.0 (ASP.NET Core MVC) | legacy → SDK-style |

## Tasks

### 01-sdk-style-conversion
Convert `ContosoUniversity.csproj` from the legacy (non-SDK-style) project format to SDK-style, on its current target framework (`net48`), migrating `packages.config` to `PackageReference`. Structural change only — no TFM change, no ASP.NET Core migration yet.
**Done when**: Project file is SDK-style, builds the same way it did before (allowing for the fact the legacy Web Application project type/targets are not meaningfully buildable outside Visual Studio), `packages.config` removed, all package references present as `PackageReference` items.

### 02-upgrade-to-net10-and-migrate-to-aspnetcore-mvc
Upgrade `ContosoUniversity.csproj` target framework to `net10.0` and migrate the application from ASP.NET MVC 5 (System.Web) to ASP.NET Core MVC, in a single atomic pass (all-at-once — in-place web project approach). Scope:
- Retarget to `net10.0`, add ASP.NET Core web SDK (`Microsoft.NET.Sdk.Web`)
- Replace `Global.asax.cs` startup/route/filter/bundle registration with `Program.cs` minimal hosting model
- Migrate all 7 controllers (`BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`) to ASP.NET Core MVC controllers
- Migrate Razor views under `Views/` to ASP.NET Core Razor conventions (`_ViewStart`, `_ViewImports`, tag helpers in place of HTML helpers where encountered)
- Replace `System.Web.Optimization` bundling (`App_Start/BundleConfig.cs`) with ASP.NET Core static files served from `wwwroot` (direct `<script>`/`<link>` tags, no bundling/minification library)
- Migrate `Web.config` `<appSettings>` / `<connectionStrings>` to `appsettings.json` + `IConfiguration`
- Update NuGet dependencies to net10.0-compatible versions, including:
  - `Microsoft.EntityFrameworkCore` family (3.1.32 → 10.0.14) and related (`Microsoft.EntityFrameworkCore.SqlServer`, `.Relational`, `.Abstractions`, `.Analyzers`, `.Tools`)
  - `Microsoft.Extensions.*` family (Configuration, DependencyInjection, Caching, Logging, Options, Primitives) 3.1.32 → 10.0.14
  - `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (addresses CVE-2024-0056 — security vulnerability per assessment)
  - `Antlr` 3.4.1.9004 → `Antlr4` 4.6.6 (no supported version of `Antlr` itself)
  - Remove packages whose functionality is now part of the framework reference: `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`
  - Remove `Microsoft.AspNet.Web.Optimization` (no supported version) — replaced by static files per above
  - Remove the `<runtime><assemblyBinding>` section entirely (binding redirects are not needed/used by SDK-style + modern .NET assembly resolution)
- `App_Start/` (RouteConfig, FilterConfig, BundleConfig) folded into `Program.cs` / removed as superseded by ASP.NET Core equivalents
- Fix all resulting compilation errors in a single bounded pass (build-and-fix, not iterative re-scoping)

**Decomposition note**: this task is expected to be broken down at execution time (e.g., one subtask per controller per the `web-controller-migration-units` hint, plus separate subtasks for bundling/static assets, configuration migration, and EF/DbContext startup wiring) — the plan intentionally does not enumerate controllers/views individually.

**Done when**: Solution targets `net10.0`, `dotnet build` succeeds with 0 errors and 0 warnings, application is ASP.NET Core MVC (no `System.Web` references remain), all NuGet packages listed above are at net10.0-compatible versions, no known security vulnerabilities remain in package references.

### 03-final-validation
Full solution build and test run; confirm no `System.Web`/legacy-framework references remain; confirm no package security vulnerabilities remain; document any deferred recommendations (e.g., Nullable Reference Types left disabled per Upgrade Options).
**Done when**: `dotnet build` succeeds with 0 errors/0 warnings; `dotnet test` reports 0 failures (no test projects exist in this solution, so this is trivially satisfied); assessment-identified vulnerability (`Microsoft.Data.SqlClient` CVE-2024-0056) is resolved.

## Notes

- No test projects exist in this solution — `generateNewUnitTests=false` is honored; `passUnitTests` success criterion has nothing to run against and is trivially satisfied, but the build itself is the primary verification gate.
- Environment note: this Linux build box's .NET 10 SDK does not ship `Microsoft.WebApplication.targets` (a Visual Studio–only component the legacy Web Application project format imports). A local stub file was created outside the repo purely to unblock MSBuild-based assessment tooling before the SDK-style conversion; it has no effect on the repo and becomes irrelevant once the project is SDK-style (SDK-style web projects do not import that target at all).

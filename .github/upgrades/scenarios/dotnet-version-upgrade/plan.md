# Upgrade Plan — ContosoUniversity to .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project in the solution; no dependency graph to manage. |
| Project Approach (Web) | In-place rewrite | Small web project (7 controllers, 3,392 LOC, 🟢 Low difficulty); no continuous-deployment constraint. |
| Unsupported Packages | Resolve Inline | Only 1 package (`Microsoft.AspNet.Web.Optimization`) has no known replacement — small enough to resolve directly. |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | No `HttpContext.Current` usage detected; small project; in-place approach confirmed. |
| Assembly Binding Redirects | Remove Binding Redirects | All 6 redirects follow standard NuGet auto-generated patterns; SDK-style conversion auto-manages resolution. |
| Nullable Reference Types | Leave Disabled | Out of stated scope; avoids unrequested churn. |
| Test Coverage | Skip | Success criteria explicitly sets `generateNewUnitTests: false`. No existing test project in the solution. |

**Selected Strategy: All-At-Once** — The single project is upgraded in one coordinated
pass, split into sequential tasks only to separate structural change (SDK-style
conversion) from API-surface change (TFM retarget + System.Web → ASP.NET Core
migration), per the .NET Framework migration planning rules.
**Rationale**: 1 project, net48, legacy (non-SDK-style) ASP.NET MVC 5 web application;
clear single-project scope with no dependency graph to manage.

## Projects in Scope

| Project | Current | Target | Format |
|---------|---------|--------|--------|
| ContosoUniversity.csproj | net48 | net10.0 | Classic → SDK-style |

## Tasks

### 01-prerequisites: Verify toolchain and establish baseline

Confirm the .NET 10 SDK is installed and compatible, check for a `global.json` (none
currently present at repo root), and record the current build/run state of the
project as a reference point before any structural changes begin. The project
currently targets `net48`, is in classic (non-SDK-style) project format with
`packages.config`, and uses `System.Web` / ASP.NET MVC 5 with EF Core 3.1.32 already
as its data layer (note: this app already uses `Microsoft.EntityFrameworkCore`, not
EF6, so no EDMX/EF6-to-EF-Core migration is needed — only a version bump).

Because this agent's build environment is Linux-based and lacks the Visual Studio
Web Application Project System (`Microsoft.WebApplication.targets`), confirm whether
a baseline build of the untouched legacy project is feasible at all in this
environment (it may require a stub targets file purely to unblock MSBuild evaluation
for read-only tooling, as was needed for assessment). Document this constraint; it
does not block proceeding since the project is being converted to SDK-style in the
next task regardless.

**Done when**: .NET 10 SDK presence is confirmed, and the current project structure
(TFM, project format, package manager) is documented as the starting point.

### 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert `ContosoUniversity.csproj` from the legacy `ToolsVersion="15.0"` / classic
web-application-project format to modern SDK-style (`Microsoft.NET.Sdk`), while
**keeping the target framework at `net48`** for this task — this is a structural
change only, kept separate from the TFM/API-surface change in task 03 per the
.NET Framework migration planning rules (never merge SDK-style conversion with TFM
upgrade). Convert `packages.config` (45 packages) to `PackageReference` items.
Remove the `packages.config` file, the `ProjectTypeGuids`/`ProjectExtensions`
VS web-project-flavor metadata, the `Microsoft.WebApplication.targets` /
`Microsoft.CSharp.targets` imports, and the custom `CopySQLClientNativeBinaries`
/ `MvcBuildViews` MSBuild targets that are no longer needed once packages are
SDK-managed. Let implicit file globbing take over for `Compile`/`Content` items
where possible, keeping only item groups that need explicit non-default behavior
(e.g., `Uploads/TeachingMaterials` content, `Web.config` transforms).

**Known risks**: 41 of 45 packages have some flag in the assessment (upgrade
recommended, deprecated, or "functionality included with framework reference" —
the latter should simply be dropped as explicit references since SDK-style/net48
already provides them implicitly). The project also carries 12 binding-redirect
issues (6 mandatory manual/auto-generation conflicts) in `Web.config` — per the
confirmed "Remove Binding Redirects" option, drop the `<assemblyBinding>` block
entirely as part of this conversion rather than fixing individual redirects.

**Research starting points**: Review the full package list in
`assessment/nuget/aggregate-packages.md` and the per-project detail in
`assessment/projects/ContosoUniversity.md` for the binding redirect conflict table.
The project must still build on `net48` after this task (verify via `dotnet build`
or `msbuild`, noting the Linux environment constraint from task 01).

**Done when**: `ContosoUniversity.csproj` is SDK-style, `packages.config` is removed,
all 45 packages are `PackageReference` items, binding redirects are removed from
`Web.config`, and the project still targets `net48` and builds successfully.

### 03-migrate-to-net10-and-aspnetcore: Retarget to net10.0 and migrate off System.Web

Retarget `ContosoUniversity.csproj` to `net10.0` and migrate the ASP.NET MVC 5 /
`System.Web` application to an ASP.NET Core-compatible hosting model
(`Microsoft.NET.Sdk.Web`, `Microsoft.AspNetCore.Mvc`). Per the confirmed "Direct
Migration to ASP.NET Core APIs" option (no System.Web Adapters shim — no
`HttpContext.Current` usage was detected in the codebase), replace `System.Web`
constructs directly with their ASP.NET Core equivalents.

**Scope / known risks from the assessment**:
- `Global.asax.cs` (`Application_Start`, EF Core database initialization via
  `ConfigurationManager.ConnectionStrings`) must convert to a `Program.cs`
  minimal-hosting-model startup (Feature.1000).
- `App_Start/RouteConfig.cs` (`RouteCollection`/`RouteTable.Routes`) →
  ASP.NET Core endpoint routing (`MapControllerRoute` in `Program.cs`).
- `App_Start/FilterConfig.cs` (`GlobalFilters.Filters`) → ASP.NET Core global MVC
  filter registration.
- `App_Start/BundleConfig.cs` / `System.Web.Optimization` bundling (`BundleConfig`,
  `BundleTable`) is **not supported** in .NET Core (Feature.0001) and must be
  replaced with direct `<link>`/`<script>` tags referencing static files served from
  `wwwroot` (per the confirmed "Resolve Inline" option for the one unsupported
  package, `Microsoft.AspNet.Web.Optimization`, which has no direct replacement).
  Static assets in `Content/` and `Scripts/` need to move to `wwwroot/`.
- `Web.config` → `appsettings.json` / `IConfiguration` (standard auto-migration;
  only 5 `appSettings` keys and 1 connection string — no custom sections,
  encryption, or complex transforms were found, so this is a trivial, fully
  automatic conversion). `Web.Debug.config` / `Web.Release.config` transforms are
  superseded by `appsettings.{Environment}.json`.
- Controllers (`BaseController`, `HomeController`, `NotificationsController`,
  `StudentsController`, `CoursesController`, `InstructorsController`,
  `DepartmentsController`) must move from `System.Web.Mvc.Controller` to
  `Microsoft.AspNetCore.Mvc.Controller` and have their action signatures, routing
  attributes, and result types reviewed for ASP.NET Core compatibility.
- Razor views (`Views/**/*.cshtml`, `_ViewStart.cshtml`, `_Layout.cshtml`) must be
  reviewed for `@Html.*` / `@Url.*` helper differences and `_ViewImports.cshtml`
  introduced.
- `Views/Web.config` (Razor view engine config) is obsolete under ASP.NET Core and
  should be removed.

**Package updates** (from the assessment's NuGet analysis — apply as part of this
task since the TFM change is what makes new package versions resolvable):
- `Microsoft.EntityFrameworkCore*` 3.1.32 → 10.0.14 (also apply to `.Abstractions`,
  `.Analyzers`, `.Relational`, `.SqlServer`, `.Tools`)
- `Microsoft.Extensions.*` (Caching.Abstractions/Memory, Configuration*,
  DependencyInjection*, Logging*, Options, Primitives) 3.1.32 → 10.0.14
- `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (⚠️ **addresses a known security
  vulnerability** — include by default per assessment policy)
- `Newtonsoft.Json` 13.0.3 → 13.0.4
- `System.Collections.Immutable` 1.7.1 → 10.0.14; `System.Diagnostics.DiagnosticSource`
  4.7.1 → 10.0.14; `System.Runtime.CompilerServices.Unsafe` 4.5.3 → 6.1.2;
  `Microsoft.Bcl.AsyncInterfaces` 1.1.1 → 10.0.14
- `Antlr` 3.4.1.9004 → evaluate whether still needed at runtime, or replace with
  `Antlr4` 4.6.6 per the assessment's suggested replacement, or remove if it was
  only a transitive MVC-era dependency no longer required
- Remove packages whose functionality is now provided by the framework reference
  itself once targeting `net10.0` (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`,
  `Microsoft.AspNet.WebPages`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`,
  `Microsoft.Web.Infrastructure`, `NETStandard.Library`, `System.Buffers`,
  `System.ComponentModel.Annotations`, `System.Memory`, `System.Numerics.Vectors`,
  `System.Threading.Tasks.Extensions`) and remove `Microsoft.AspNet.Web.Optimization`
  (incompatible, replaced by static asset references above)
- `Microsoft.Identity.Client` 4.21.1 is flagged deprecated — confirm it is actually
  used (it was not referenced from any App_Start/auth code found during assessment);
  remove if unused, otherwise update to a supported version

**Research starting points**: Read `Global.asax.cs`, `App_Start/*.cs`,
`Web.config`, and one representative controller/view pair before starting. Load the
`migrating-aspnet-framework-to-core` project-type skill (and its satellites:
`migrating-mvc-routing`, `migrating-mvc-http-pipeline`, `migrating-mvc-bundling`,
`migrating-mvc-static-files`, `migrating-mvc-configuration`, `migrating-mvc-controllers`,
`migrating-mvc-razor-views`, `migrating-mvc-model-binding`, `migrating-mvc-validation`)
for the detailed per-concern migration mechanics — this task will likely need to be
broken down into subtasks by concern (startup/hosting, routing, bundling/static
assets, configuration, controllers/views) given the breadth of System.Web surface
area involved.

**Done when**: `ContosoUniversity.csproj` targets `net10.0`, the application starts
under the ASP.NET Core hosting model (`Program.cs`, `Microsoft.NET.Sdk.Web`), all
`System.Web`-only APIs are removed or replaced, all listed package updates are
applied with no remaining net48-only package references, and the project builds
with 0 errors and 0 warnings.

### 04-final-validation: Build, fix warnings, and validate the upgrade

Build the full solution and fix any remaining compilation errors and **all**
warnings in the project (not just newly introduced ones, per the "fix all
warnings" workflow rule). There is no existing test project in this solution
(`ContosoUniversity.sln` contains only the single web project), so "pass unit
tests" has no existing suite to run — document this rather than fabricating
coverage, consistent with the confirmed "Skip" Test Coverage option. Manually
sanity-check that the application's dependency injection, database initialization
(`DbInitializer`), and the previously-identified routes/views are structurally
present and wired in `Program.cs`. Record the final security posture (the
`Microsoft.Data.SqlClient` CVE is resolved by the task 03 package bump) and any
deferred/follow-up recommendations (e.g., optionally migrating `Newtonsoft.Json`
usage to `System.Text.Json`, which was out of scope for this upgrade).

**Done when**: `dotnet build` succeeds for the solution with 0 errors and 0
warnings, and a summary of the upgrade (packages changed, security fixes applied,
deferred recommendations) is recorded.

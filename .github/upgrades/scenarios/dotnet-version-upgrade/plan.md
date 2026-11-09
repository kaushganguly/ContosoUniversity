# Upgrade Plan — ContosoUniversity to .NET 10.0

## Selected Strategy
**All-At-Once** — Single project solution (1 project), no dependency graph to manage. Per the
.NET Framework strategy override, a single-project Framework solution always uses All-at-Once
regardless of project count rules for multi-project solutions.
**Rationale**: 1 project (`ContosoUniversity.csproj`), currently `net48`, old-style csproj with
`packages.config`, ASP.NET MVC 5 web application with 45 NuGet packages (26 need upgrade, 2
incompatible), 12 binding-redirect issues, 0 API compatibility issues. Clear, bounded scope —
no tiering or phasing needed.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project — no dependency graph to manage |
| Project Approach (Web Projects) | In-place rewrite | 6 controllers, ~3.4k LOC, 0 `HttpContext.Current` usages, 0 reported API issues — small, low-complexity web surface |
| Unsupported Packages | Resolve Inline | Only 1 package without a known replacement (Microsoft.AspNet.Web.Optimization); Antlr's replacement (Antlr4) is applied automatically |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach, no `HttpContext.Current` usage detected |
| Assembly Binding Redirects | Remove Binding Redirects | Standard VS-boilerplate auto-generated redirects; no real underlying version conflicts beyond normal NuGet consolidation |
| Nullable Reference Types | Leave Disabled | No explicit team request to enable from day one; keep scope focused on the framework/runtime migration |
| Entity Framework | N/A (already EF Core) | Project already uses EF Core 3.1.32, not EF6 — in-place EF Core version bump only |
| Test Coverage | Skip | Assessment recommends 0 projects for test coverage; user requested `generateNewUnitTests=false` |

## Project List

- **ContosoUniversity.csproj** — ASP.NET MVC 5 web application, `net48`, old-style csproj,
  `packages.config`. Single project in solution; no dependents, no dependencies.

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert `ContosoUniversity.csproj` from the legacy (`ToolsVersion`-based) project format to
SDK-style, while remaining on `net48` for this task (structural change only — no TFM change, no
compilation-breaking API change). This includes migrating `packages.config` entries to
`PackageReference` items in the project file. The assessment found this project is
`Sdk Style = False` with a classic `<Import Project=...Microsoft.CSharp.targets>` / `ProjectTypeGuids`
web-application project format and a `packages.config` with 45 packages.

**Done when**: `ContosoUniversity.csproj` is SDK-style (`Sdk="Microsoft.NET.Sdk.Web"` or
equivalent for this project type while still net48), `packages.config` is removed with all
packages expressed as `PackageReference`, and the project still builds on `net48` with the
legacy MSBuild toolchain (sanity check only — full .NET 10 build happens in the next task).

### 02-upgrade-to-net10-aspnetcore: Upgrade to .NET 10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

Upgrade `ContosoUniversity.csproj` target framework from `net48` to `net10.0` and migrate the
ASP.NET MVC 5 (`System.Web`-based) web application in-place to ASP.NET Core MVC. This is the
core, atomic task — covers TFM update, NuGet dependency updates (including the EF Core 3.1.32 →
10.0.14 bump), configuration system migration, and general API compatibility fixes across
controllers, models, data access, and services.

Scope and known risks from the assessment:
- **Project type**: ASP.NET MVC 5 web app (`Microsoft.AspNet.Mvc` 5.2.9, `Microsoft.AspNet.Razor`,
  `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization` for bundling/minification) —
  all of this is `System.Web`-based and has no direct .NET Core equivalent; migrate to
  `Microsoft.AspNetCore.Mvc`, Razor views under ASP.NET Core conventions, and replace
  `System.Web.Optimization` bundling with static `<link>`/`<script>` tags or an ASP.NET Core
  bundling approach (Feature.0001 in the assessment).
- **Global.asax.cs**: convert `Application_Start` / route and filter / bundle registration from
  `Global.asax.cs` into `Program.cs` minimal hosting and ASP.NET Core middleware pipeline
  (Feature.1000 in the assessment). `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`,
  `App_Start/BundleConfig.cs` all need conversion.
- **Data access / EF Core**: project already uses `Microsoft.EntityFrameworkCore*` 3.1.32 (not
  EF6) — this is an in-place EF Core major-version bump (3.1 → 10), not an EF6-to-Core migration.
  Watch for EF Core 3.1 → 10 behavioral/API changes (e.g., query translation changes, removed
  obsolete APIs) in the `Data/` folder DbContext and repositories.
  Connection string (`DefaultConnection`, LocalDB) moves from `Web.config` `<connectionStrings>`
  to `appsettings.json` and `IConfiguration`.
- **Configuration system migration**: `Web.config` → `appsettings.json` / `IConfiguration` /
  options pattern. Current `Web.config` has a small `<appSettings>` block (5 keys, including
  `NotificationQueuePath` for an MSMQ-backed notification feature in `Services/`) and one
  connection string — low complexity, no custom config sections or transforms.
- **NuGet packages**: 45 total, 26 need upgrade. Notably:
  - `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (security vulnerability per assessment — NuGet.0004).
  - All `Microsoft.EntityFrameworkCore*` and `Microsoft.Extensions.*` packages 3.1.32 → 10.0.14.
  - `Antlr` 3.4.1.9004 → replace with `Antlr4` 4.6.6 (known replacement, apply automatically).
  - `Microsoft.AspNet.Web.Optimization` 1.1.3 — incompatible, no direct replacement; resolve
    inline by removing it and replacing bundling with the ASP.NET Core approach above.
  - `Microsoft.Identity.Client` 4.21.1 — flagged deprecated; evaluate whether it is still in use
    (no auth is currently wired up — `AuthorizeAttribute` is commented out in `FilterConfig.cs`)
    and remove if unused, or update to a supported version if still referenced.
  - Several packages (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.Web.Infrastructure`,
    `System.Buffers`, `System.Memory`, etc.) are made obsolete by the framework reference itself
    and should simply be removed.
- **Binding redirects**: remove the entire `<runtime><assemblyBinding>` block from `Web.config`
  — not needed under .NET Core/.NET 10 assembly resolution, and the assessment flagged 6
  mandatory MSB3836 conflicts between manual redirects and auto-generated ones plus 6 redirects
  forcing version downgrades, all resolved by removal.
- **No authentication wired up** — `AuthorizeAttribute` is commented out in `FilterConfig.cs` and
  no Forms/OWIN/Identity cookie auth is configured, so no auth migration work is required.
- **Views**: Razor `.cshtml` views under `Views/` migrate largely as-is but `@Html.*` /
  `Url.Action` helpers, `_ViewStart.cshtml`, `_Layout.cshtml`, and any `@section` /
  `RenderSection` usage should be checked against ASP.NET Core Razor conventions; client assets
  (`Content/`, `Scripts/`) move to `wwwroot/` and are served via `UseStaticFiles()`.

**Research starting points**: `Data/` folder for the `DbContext` and repository/service
implementations, `App_Start/*.cs` for startup wiring to port into `Program.cs`,
`Controllers/BaseController.cs` for any shared `System.Web`-specific base behavior,
`Services/` for the MSMQ-backed notification service (keep MSMQ usage as-is — not in scope for
this upgrade; only its configuration source moves from `Web.config` to `appsettings.json`),
`PaginatedList.cs` for any `System.Web` dependency.

**Done when**: `ContosoUniversity.csproj` targets `net10.0` and uses `Microsoft.AspNetCore.Mvc`
(no remaining `System.Web` reference), all NuGet packages listed above are resolved (updated,
replaced, or removed) with zero remaining incompatible/deprecated-and-unused packages, binding
redirects are removed from configuration, `Web.config` app settings and connection strings are
migrated to `appsettings.json`, the whole solution builds with 0 errors and 0 warnings, and the
existing test suite (if any) passes.

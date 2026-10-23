# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Selected Strategy

**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 1 project total (`ContosoUniversity.csproj`), no dependency graph to manage. Per
the .NET Framework planning rules, a single-project Framework solution always uses All-at-Once
(Bottom-Up is reserved for 2+ project solutions).

## Scope

| Project | Current TFM | Proposed TFM | Kind | SDK-style |
|---|---|---|---|---|
| ContosoUniversity.csproj | net48 | net10.0 | ASP.NET MVC 5 (System.Web) web app | No → Yes |

The project already uses **EF Core 3.1.32** (not EF6/EDMX), which simplifies the data-access
migration — no Database-First/EDMX conversion is required, only an EF Core version bump.

See `assessment.md` for full package/API/binding-redirect detail.

## Upgrade Options (confirmed — Automatic mode, recommended defaults)

- Project Approach: **In-place rewrite** (single small web project, 6 controllers / 27 views / 3392 LOC)
- System.Web Adapters: **Direct Migration to ASP.NET Core APIs** (0 `HttpContext.Current` usages)
- Unsupported Packages: **Resolve Inline** (WebGrease, Microsoft.AspNet.Web.Optimization — both removed, replaced by direct `<link>`/`<script>` references)
- Assembly Binding Redirects: **Remove**
- Nullable Reference Types: **Leave Disabled** (follow-up effort)
- Test Coverage: **Skip** (success criteria: `generateNewUnitTests: false`)

Full rationale recorded in `scenario-instructions.md`.

## Tasks

1. **01-sdk-style-conversion** — Convert `ContosoUniversity.csproj` to SDK-style format, migrate
   `packages.config` → `PackageReference`, staying on `net48` for this step. Structural change
   only — no TFM/API changes yet.
2. **02-upgrade-to-net10-aspnetcore** — The core task: retarget to `net10.0`, upgrade/replace all
   NuGet packages (EF Core 3.1.32 → 10.x, Microsoft.Data.SqlClient → 7.x, Newtonsoft.Json → 13.0.4,
   remove framework-superseded packages), and migrate the full ASP.NET MVC 5 (`System.Web`) app to
   ASP.NET Core (Program.cs host, configuration, DI, controllers, middleware/Global.asax,
   routing, Razor views/bundling, data access). Uses the `migrating-aspnet-framework-to-core`
   orchestration skill (In-Place mode) and its satellite skills; broken into subtasks at execution
   time by controller/feature area.
3. **03-final-validation** — Full solution build with zero errors/warnings, run test suite,
   verify security vulnerabilities addressed (Microsoft.Data.SqlClient, deprecated packages),
   document any deferred recommendations.

## Not In Scope / Deferred

- Enabling Nullable Reference Types (left disabled, per confirmed option)
- Generating new unit tests (per success criteria `generateNewUnitTests: false`)

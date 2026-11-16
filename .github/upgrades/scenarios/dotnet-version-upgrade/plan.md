# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project solution — no dependency graph to manage. |
| Project Approach | In-place rewrite | Small web project (6 controllers, 3,392 LOC), low-complexity assessment (🟢 Low difficulty, 0 API issues). |
| Unsupported Packages | Resolve Inline | Only 1 package with no known replacement (Microsoft.AspNet.Web.Optimization) — small enough to research inline. |
| Assembly Binding Redirects | Remove | Redirects are standard Visual Studio auto-generated boilerplate; SDK-style projects auto-manage assembly resolution. |
| Nullable Reference Types | Enable | Small codebase (3,392 LOC), single project, low complexity assessment. |

## Strategy

### Selected Strategy
**All-At-Once** — the single project (`ContosoUniversity.csproj`) is upgraded in one atomic operation: SDK-style conversion, TFM retarget to `net10.0`, package updates, and code fixes all happen together given the very small scope.

**Rationale**: 1 project total, `net48` → `net10.0`. Per the .NET Framework migration planning rules, a single-project Framework solution always uses All-at-Once (Bottom-Up is only mandated for 2+ projects).

## Assessment Summary

- **Project**: ContosoUniversity.csproj — `net48`, old-style (`ClassicClassLibrary`/Web Application), `packages.config`
- **Difficulty**: 🟢 Low, 0 API issues, Test Coverage not recommended
- **65 total issues**: 30 Mandatory, 30 Potential, 5 Optional
- **45 NuGet packages**: 19 compatible, 2 incompatible/deprecated, 24 need upgrade
- **Key findings**:
  - `Project.0001` / `Project.0002` — needs SDK-style conversion + TFM change
  - `NuGet.0001` — `Microsoft.AspNet.Web.Optimization` 1.1.3 has no supported version (no direct replacement)
  - `NuGet.0003` — `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure` functionality is included with the framework reference (remove on SDK-style ASP.NET Core style project, replaced by `Microsoft.NET.Sdk.Web` + built-in MVC)
  - `NuGet.0002` — 24 packages need version bumps, including the full `Microsoft.EntityFrameworkCore*` set (3.1.32 → 10.0.15) and `Microsoft.Data.SqlClient` (2.1.4 → 7.1.2, also addresses `NuGet.0004` security vulnerability)
  - `NuGet.0005` — `Microsoft.Identity.Client` 4.21.1 deprecated; `Antlr` 3.4.1.9004 recommended to be replaced by `Antlr4` 4.6.6
  - `Feature.0001` — `System.Web.Optimization` bundling/minification (9 occurrences) is not supported in .NET Core; must be replaced with direct `<link>`/`<script>` tags to static content
  - `Feature.1000` — `Global.asax.cs` application-initialization code must be converted to .NET Core startup (`Program.cs`)
  - `Binding.0006` / `Binding.0007` — 12 binding-redirect issues (6 mandatory manual/auto-generated conflicts, 6 potential version-downgrade redirects); removed entirely once SDK-style/PackageReference is used

## Tasks

### 01-contosouniversity-net10: Convert, retarget, and modernize ContosoUniversity to .NET 10.0

Convert `ContosoUniversity.csproj` from the legacy (non-SDK-style) format to SDK-style (`Microsoft.NET.Sdk.Web`), migrate `packages.config` to `PackageReference`, and retarget from `net48` to `net10.0` — all in a single pass, since this is a single-project solution with a 🟢 Low difficulty rating.

This covers the full ASP.NET MVC 5 + EF Core 3.1-on-.NET-Framework stack migrating to its modern .NET equivalents: ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`, built-in MVC/Razor replacing `Microsoft.AspNet.Mvc`/`Microsoft.AspNet.Razor`/`Microsoft.AspNet.WebPages`), and EF Core bumped from 3.1.32 to 10.0.15 across all `Microsoft.EntityFrameworkCore*` packages. `Global.asax.cs` startup/initialization logic must be ported to the ASP.NET Core hosting model (`Program.cs`, middleware pipeline, DI container registrations) and the file cleaned up afterward. `System.Web.Optimization` bundling/minification (9 occurrences) has no .NET Core equivalent and must be replaced with direct static-asset references (`<link>`/`<script>` tags) to the existing `Content`/`Scripts` files. `Microsoft.AspNet.Web.Optimization` itself is the one package with no supported replacement (Resolve Inline per the confirmed Unsupported Packages option) — remove the reference and inline-fix the bundling code as part of this task. Also replace deprecated/incompatible leaf packages: `Antlr` → `Antlr4` 4.6.6, review `Microsoft.Identity.Client` 4.21.1 (deprecated) for continued need, and bump `Microsoft.Data.SqlClient` 2.1.4 → 7.1.2 (resolves the one flagged security vulnerability, `NuGet.0004`). Remove the 12 assembly binding-redirect entries from `Web.config`/`app.config` (Assembly Binding Redirects = Remove) since SDK-style projects manage assembly resolution automatically. Enable `<Nullable>enable</Nullable>` on the converted project (Nullable Reference Types = Enable) and address resulting compiler warnings as part of the same pass, per the "fix all warnings" workflow rule. Review Web.config / application configuration (connection strings, custom `<appSettings>`, MSMQ/notification or SQL dependencies visible in `Services/`, `Models/`, `Data/`) for migration to the ASP.NET Core configuration system (`appsettings.json`) where still required by code that survives the port.

Research starting points: `Global.asax.cs` for app-start logic (areas, routes, bundles, filters registration), `App_Start/` for `BundleConfig`/`RouteConfig`/`FilterConfig`, `Views/` for Razor view references to bundles (`Scripts.Render`/`Styles.Render`), `Data/` and `Models/` for the EF `DbContext` and migrations usage pattern, `Services/` for any `System.Web`-specific APIs (e.g., `HttpContext.Current`) that need ASP.NET Core equivalents, and `Web.config` for connection strings, `<appSettings>`, and the binding-redirect block to remove.

**Done when**: `ContosoUniversity.csproj` is SDK-style, targets `net10.0`, all package references are updated per the assessment's recommendations (no incompatible/deprecated packages remaining unaddressed), all binding redirects are removed, `<Nullable>enable</Nullable>` is set with no outstanding nullable warnings, `Global.asax.cs` logic is fully ported to the ASP.NET Core hosting model and cleaned up, `System.Web.Optimization` bundling is replaced with direct asset tags, and the whole solution builds with 0 errors and 0 warnings. Any existing automated tests in the repository pass.

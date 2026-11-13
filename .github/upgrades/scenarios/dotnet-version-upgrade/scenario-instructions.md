# Scenario Instructions — dotnet-version-upgrade

## Scope

- Solution: `/home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln`
- Project: `ContosoUniversity.csproj` (ASP.NET MVC, .NET Framework 4.8, non-SDK-style, packages.config)
- Target Framework: **net10.0**
- Scope of migration: SDK-style conversion, System.Web MVC → ASP.NET Core MVC, web.config → appsettings.json, NuGet/package updates, API compatibility fixes.

## User Preferences

### Execution Style

- **Flow Mode: Automatic** — do not pause for user review/approval at any stage. Only stop if genuinely blocked (missing info, ambiguous destructive decision).
- `generateNewUnitTests = false` — do not author new unit tests as part of this task.
- Success criteria: build passes, existing unit tests pass, security/compliance check passes.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite

### Compatibility
- Unsupported Packages: Resolve Inline (2 incompatible: Antlr → Antlr4, Microsoft.AspNet.Web.Optimization → removed/replaced with native static asset references)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects
- Nullable Reference Types: Enable Nullable Reference Types

## Strategy
**Selected**: All-at-Once
**Rationale**: Single project solution (ContosoUniversity.csproj), .NET Framework 4.8, non-SDK-style — no dependency graph to manage, so framework-migration planning rules select All-at-Once (fixed for single-project Framework solutions).

### Execution Constraints
- Single atomic upgrade — SDK-style conversion is a separate task from the TFM/ASP.NET Core migration task (never merge these per framework-migration planning rules), but both apply to the one project
- In-place rewrite of the web project — System.Web MVC replaced entirely by ASP.NET Core MVC in one pass; no side-by-side scaffold/migrate tasks
- Validate full solution build + existing tests after the migration task (no existing test project in repo today — `generateNewUnitTests=false` per user request, so "tests pass" is vacuously satisfied unless/until a test project exists)
- Load `migrating-aspnet-framework-to-core` skill (In-Place mode) for the core migration task; load satellite skills just-in-time per its loading guide
- Security compliance: Microsoft.Data.SqlClient (2.1.4 → ≥7.1.2) has a known vulnerability and must be upgraded as part of package work; re-verify with a package vulnerability check before completing the migration task

## Decisions

- Source control: working branch `upgrade/net10-migration` created from `main` before initializing the scenario (clean working tree at the time, only untracked `obj/`).
- Environment note: this Linux build agent's .NET SDK (10.0.404) was missing the bundled
  `Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets` file that the legacy
  (non-SDK-style) `ContosoUniversity.csproj` conditionally imports via `$(VSToolsPath)`. A minimal stub
  targets file was created at that path (via sudo) so MSBuild/Roslyn-based tooling could evaluate the
  legacy project. This stub is irrelevant once the project is converted to SDK-style / ASP.NET Core,
  since the import is conditioned out for SDK-style projects.

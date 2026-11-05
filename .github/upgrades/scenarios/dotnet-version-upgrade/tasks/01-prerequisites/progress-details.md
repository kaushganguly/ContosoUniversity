# Task 01 — Prerequisites and Baseline

## Status: Completed (executed manually — see Known Infrastructure Limitation in scenario-instructions.md)

## Findings

- **.NET SDKs installed**: 8.0.133/206/319/427, 9.0.123/205/320, 10.0.114/204/303/403.
  Target `net10.0` is fully supported (10.0.403 is the active SDK).
- **No `global.json`** at the repo root — no SDK pinning to worry about; the default
  (latest installed, 10.0.403) is used.
- **Current project state** (documented before any changes):
  - `ContosoUniversity.csproj`: legacy `ToolsVersion="15.0"` classic web-application
    project format, `TargetFrameworkVersion=v4.8`, `packages.config` with 45 packages.
  - Uses `System.Web` / ASP.NET MVC 5, with `Microsoft.EntityFrameworkCore` 3.1.32
    (EF Core, not EF6 — no EDMX/EF6 migration needed, only a version bump).
  - No existing test project in `ContosoUniversity.sln` (single-project solution).
  - No `global.json`.
- **Build environment constraint**: this Linux CI agent lacks the Visual Studio Web
  Application Project System component (`Microsoft.WebApplication.targets`), which the
  legacy project's `.csproj` imports unconditionally. A read-only stub targets file was
  created at
  `/usr/share/dotnet/sdk/10.0.403/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`
  purely to unblock MSBuild *evaluation* for assessment tooling — this constraint is
  moot once the project converts to SDK-style (task 02), which drops that import
  entirely, so no further workaround is needed afterward.
- A legacy build was not attempted as a true baseline (classic web-app-project builds
  require the VS web tooling which isn't present here, and the project is going to be
  entirely restructured in task 02 regardless). The informational assessment
  (`assessment.md`) stands in as the pre-upgrade baseline reference instead.

## Done when (criteria from plan.md)

- [x] .NET 10 SDK presence confirmed (10.0.403 installed).
- [x] Current project structure (TFM, project format, package manager) documented above.

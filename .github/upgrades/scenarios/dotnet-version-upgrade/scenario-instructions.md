# Scenario Instructions — dotnet-version-upgrade

## Scope

- Repo: ContosoUniversity (kaushganguly/ContosoUniversity)
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Current: .NET Framework 4.8, legacy (non-SDK-style) ASP.NET MVC web application project
- Target Framework: net10.0 (.NET 10, LTS, EOL 2028-11-14)

## Requirements (from task)

- SDK-style project file conversion
- Target framework update to net10.0
- ASP.NET MVC to ASP.NET Core migration
- NuGet package modernization
- Configuration / API compatibility fixes

## Success Criteria

- passBuild: true
- generateNewUnitTests: false
- passUnitTests: true
- securityComplianceCheck: true

## User Preferences

### Execution Style

- Flow Mode: **Automatic** — do not pause for user confirmation at any stage; only stop if genuinely blocked. Proceed end-to-end through assessment, planning, and execution.

### Source Control

- Git repo detected. Working branch created: `modernize-upgrade-net10-20261102-091032` (from `main`, which was clean).
- Commit strategy: commit at logical checkpoints during execution (default).

### Technical Preferences

- Target framework confirmed: net10.0 (per task requirements — user-specified, matches recommended LTS target; skipped confirmation per Automatic mode pre-init-skip rule since parameters were already fully specified in the initial request).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (single, low-complexity web project: 6 controllers, 3392 LOC, 🟢 Low difficulty)

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package — Microsoft.AspNet.Web.Optimization — has a known replacement: static tags / ASP.NET Core bundling approach)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small project, in-place approach, no widespread HttpContext.Current usage detected)

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects (standard VS-boilerplate redirects; not applicable once project is SDK-style/.NET 10)
- Nullable Reference Types: Enable Nullable Reference Types (small codebase ≤5,000 LOC, 1 project, low-complexity assessment)

## Decisions

- Environment note: this Linux build agent was missing `Microsoft.WebApplication.targets` (normally provided by Visual Studio / MSBuild.Microsoft.VisualStudio.Web.targets) which is required to evaluate the legacy ASP.NET MVC .csproj via MSBuild. Fixed by installing the `MSBuild.Microsoft.VisualStudio.Web.targets` NuGet package contents into `/usr/share/dotnet/sdk/10.0.403/Microsoft/VisualStudio/v18.0/` so MSBuild tooling (used by upgrade-dotnet MCP tools) can evaluate the project. This is a local environment fix, not a repo change.

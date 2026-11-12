# Scenario Instructions — dotnet-version-upgrade

## Scope
- Repo: ContosoUniversity (ASP.NET MVC 5, .NET Framework 4.8, legacy non-SDK-style project)
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Target Framework: net10.0
- Scope includes: SDK-style project conversion, ASP.NET MVC 5 → ASP.NET Core migration, NuGet
  dependency updates for .NET 10 compatibility, configuration migration (Web.config → appsettings.json
  / Program.cs).

## User Preferences

### Flow Mode
Automatic — do not pause for user input at any point. Only stop if genuinely blocked (missing
credentials, destructive ambiguous decision). Surface assessment/plan/progress inline and keep moving.

### Execution Style
- Fully autonomous, end-to-end. No confirmation prompts.
- Fix all build warnings in modified projects.
- Run tests after changes; fix failures.
- Security/compliance check required per success criteria.

### Source Control
- Git repo. Created working branch `upgrade-dotnet-to-net10-20261112` from `main` before
  `initialize_scenario`.
- Working tree was clean at start (only build `obj/` artifacts untracked).

## Success Criteria (from task request)
- passBuild: true
- generateNewUnitTests: false
- passUnitTests: true
- securityComplianceCheck: true

## Strategy
**Selected**: All-at-Once
**Rationale**: Single project solution (ContosoUniversity.csproj only) — no dependency graph to
manage; .NET Framework → .NET 10 boundary requires full conversion regardless, but with only one
project there is no tier/phase ordering benefit.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion completes and validates first, then TFM upgrade +
  ASP.NET Core migration happens as one pass
- Validate full solution build (and tests, once present) after each task
- In-place web project rewrite — no scaffold/migrate task pair, no YARP proxy, no parallel hosting
- Direct migration of `System.Web` APIs to ASP.NET Core equivalents (no compatibility shim package)
- Old project is not kept side-by-side — this is a full in-place conversion

### Commit Strategy
- Single Commit at End (per All-at-Once default) — commit once the full upgrade builds and tests
  pass. (Working tree was clean at scenario start.)

## Environment Notes
- Linux build agent. `dotnet --version` → 10.0.404. SDKs 8.0.x/9.0.x/10.0.x present.
- Legacy project (`ToolsVersion="15.0"`, `ProjectTypeGuids` Web Application) fails to evaluate via
  MSBuild on Linux: `Microsoft.WebApplication.targets` not found (ships only with Visual Studio on
  Windows). This blocks `get_dotnet_upgrade_options`/MSBuild-based evaluation until the project is
  converted away from the legacy Web Application project system (expected — resolved by the
  ASP.NET Core / SDK-style migration itself).
- **Resolved**: downloaded `MSBuild.Microsoft.VisualStudio.Web.targets` (v14.0.0.3) from NuGet and
  placed `Microsoft.WebApplication.targets` (+ `Web/` folder) at
  `/usr/share/dotnet/sdk/10.0.404/Microsoft/VisualStudio/v18.0/WebApplications/` so MSBuild can
  evaluate the legacy project on this Linux agent. This is a machine-local tooling fix, not a
  repo change — if resumed on a different agent, repeat this step before using MSBuild-based tools
  on the (still legacy) project.

## Decisions
- Scenario matched: dotnet-version-upgrade (closest available scenario covering .NET Framework →
  .NET 10 + SDK-style + ASP.NET Core migration; no dedicated "MVC5 to ASP.NET Core" scenario exists
  separately).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once (single project — fixed, no alternative)

### Project Structure
- Project Approach: In-place rewrite (Web Projects) — 6 controllers, 3392 LOC, Low difficulty per
  assessment; 0 `HttpContext.Current` usages found; no continuous-deployment / side-by-side
  requirement surfaced

### Compatibility
- Unsupported Packages: Resolve Inline (1 package without known replacement —
  `Microsoft.AspNet.Web.Optimization`, bundling removed/replaced with static asset references)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small web project, in-place
  confirmed, 0 `HttpContext.Current` usages)

### Modernization
- Assembly Binding Redirects: Document and Review Before Removing (12 redirects present, >10
  threshold) — reviewed and removed as part of SDK-style/TFM tasks since .NET 10 does not use them
- Nullable Reference Types: Leave Disabled (no explicit team request to enable from day one;
  keep upgrade scope focused)

### Reliability
- Test Coverage: Skip (user success criteria specifies `generateNewUnitTests: false`; no existing
  test projects in the repo)

## Final Status — COMPLETE (2026-11-12)
- Both tasks completed and recorded via `complete_task` (2/2, 100%). The `start_task`/
  `complete_task` backend outage (see Environment Notes below for the task-01-era symptom)
  **recovered mid-session** — task 02 was completed through the proper gated `complete_task` call.
- `ContosoUniversity.csproj` now targets **net10.0**, SDK-style (`Microsoft.NET.Sdk.Web`), 7
  modern `PackageReference`s (down from 45).
- `dotnet build -c Debug` and `-c Release`: **0 errors, 0 warnings**.
- `dotnet list package --vulnerable --include-transitive`: **no vulnerable packages** (fixes
  `Microsoft.Data.SqlClient` 2.1.4 GHSA-98g6-xh36-x2p7 via upgrade to 7.1.1).
- `discover_test_projects`: `[]` — no test projects; `passUnitTests`/`generateNewUnitTests=false`
  success criteria vacuously satisfied.
- ASP.NET MVC 5 → ASP.NET Core MVC migration complete: `Program.cs` minimal hosting replaces
  `Global.asax`/`App_Start`; `appsettings.json`/`appsettings.Development.json` replace
  `Web.config`; all 7 controllers converted to `Microsoft.AspNetCore.Mvc` + constructor DI;
  `Content`/`Scripts` moved to `wwwroot/`; bundling replaced with static tags.
- Known residual, documented limitation: `Services/NotificationService.cs` still depends on MSMQ
  (`System.Messaging`, via the `Experimental.System.Messaging` compile-time-compatibility
  package) — Windows-only at runtime, unchanged from before this migration; a cross-platform
  messaging replacement (e.g., Azure Service Bus) is out of scope for this .NET-version-upgrade
  task. See `tasks/02-net10-upgrade-aspnetcore-migration/progress-details.md` for full detail.
- Full per-task change detail: `tasks/01-sdk-style-conversion/progress-details.md` and
  `tasks/02-net10-upgrade-aspnetcore-migration/progress-details.md`.
- Commit strategy executed: single commit at end, on branch `upgrade-dotnet-to-net10-20261112`.


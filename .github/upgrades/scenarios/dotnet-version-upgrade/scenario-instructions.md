# Scenario Instructions — dotnet-version-upgrade

## Scope
- Repository root: /home/runner/work/ContosoUniversity/ContosoUniversity
- Solution: ContosoUniversity.sln
- Project: ContosoUniversity.csproj (ASP.NET MVC 5, .NET Framework 4.8)
- Target framework: net10.0
- Migration: ASP.NET MVC 5 → ASP.NET Core MVC, legacy csproj → SDK-style, EF6 → EF Core,
  Web.config → appsettings.json / modern configuration, general API compatibility fixes.

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user review/approval at any stage. Only stop for
  genuine hard blocks (missing info, destructive ambiguous decisions).
- generateNewUnitTests: false (do not generate new unit tests)
- Success criteria: build must pass, existing unit tests must pass, security compliance check true.

## Decisions
- Working branch `upgrade/dotnet10` created from `main` (clean tree at start) before scenario init.
- Fixed missing legacy "Microsoft.WebApplication.targets" MSBuild import on this Linux build agent by
  extracting it from NuGet package `MSBuild.Microsoft.VisualStudio.Web.targets` v14.0.0.3 into
  `/usr/share/dotnet/sdk/10.0.403/Microsoft/VisualStudio/v18.0/WebApplications/` so assessment tooling
  (which evaluates the legacy .csproj via MSBuild) could run. This only affects the local build agent,
  not the repo.
- User explicitly requested Automatic flow mode with no pauses for input at any point in this session.
  Upgrade Options confirmation gate (normally blocking) is surfaced informationally below and NOT
  blocked on, per that explicit instruction.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once (single project solution — no dependency graph to manage)

### Project Structure
- Project Approach:
  - Web Projects: In-place rewrite (6 controllers, ~3.4k LOC, 0 `HttpContext.Current` usages, 0 API
    issues reported — small, low-complexity web surface; no continuous-deployment constraint stated)

### Compatibility
- Unsupported Packages: Resolve Inline (only 1 package without a known replacement —
  Microsoft.AspNet.Web.Optimization; Antlr already has a known replacement (Antlr4) applied automatically)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small project, in-place approach, no
  `HttpContext.Current` usage detected)
- Assembly Binding Redirects: Remove Binding Redirects (standard VS-boilerplate auto-generated
  redirects, no major-version-jump conflicts)

### Modernization
- Nullable Reference Types: Leave Disabled (no explicit team request to enable from day one; keep
  scope focused on the framework/runtime migration)
- Entity Framework: Not applicable — project already uses EF Core 3.1.32 (not EF6), upgrading in
  place to EF Core 10

### Reliability
- Test Coverage: Skip (assessment recommends 0 projects for test coverage; user set
  generateNewUnitTests=false)

## Strategy
**Selected**: All-at-Once
**Rationale**: Single project solution (`ContosoUniversity.csproj`) — no dependency graph to
manage; per the .NET Framework strategy override, a single-project Framework solution always
uses All-at-Once.

### Execution Constraints
- Single atomic upgrade after SDK-style conversion — update TFM, bump/replace/remove all NuGet
  packages, and fix all resulting compile errors in one bounded pass (not an iterative
  build-fix-rebuild loop)
- SDK-style conversion (Task 01) MUST complete and build on `net48` before the TFM/ASP.NET Core
  migration task (Task 02) starts — these are never merged, per .NET Framework migration rules
- Validate full solution build (0 errors, 0 warnings) and run the existing test suite as part of
  Task 02's Done-when criteria — no separate validation task needed
- Project Approach = In-place rewrite: the whole web project is migrated in Task 02, not split
  into scaffold/migrate tasks (that pattern is only for Side-by-side)
- Commit Strategy: Single Commit at End (matches All-at-Once — one atomic upgrade, one commit)

## Execution Tooling Note

`start_task('01-sdk-style-conversion')` failed repeatedly (7 attempts across ~7 minutes of
backoff: 15s, 60s, 90s, 30s, 60s, 120s) with:
"plan.md exists but could not be parsed into tasks ... restore its internal LLM client" —
an internal failure of the Upgrade MCP server's plan-parsing LLM client, not a plan.md
formatting issue (verified against the canonical template) nor a transient blip.
Per explicit user direction, execution proceeded **manually** outside the task-tracking tool:
tasks 01 and 02 from `plan.md` are executed directly with `convert_project_to_sdk_style` and
manual code edits/build validation, without `start_task`/`complete_task` calls. `tasks.md`
checkboxes are updated by hand to reflect real progress. If `start_task` starts working again
in a later session, reconcile state with it before resuming tool-driven execution.


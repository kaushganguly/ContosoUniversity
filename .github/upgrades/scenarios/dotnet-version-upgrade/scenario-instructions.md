# Scenario Instructions — dotnet-version-upgrade

## Scope
Upgrade ContosoUniversity ASP.NET MVC 5 (.NET Framework 4.8, System.Web hosting) to .NET 10.0,
including:
- SDK-style project file conversion
- Migration from System.Web/ASP.NET MVC 5 hosting model to ASP.NET Core hosting model
- NuGet modernization: packages.config → PackageReference, EF6 → EF Core (and related packages)
- Resolve API compatibility issues across controllers, views, data access code

## User Preferences

### Flow Mode
**Automatic** — do not pause for user input/review at any stage. Only pause if genuinely blocked
(missing info, ambiguous decision with major consequences, or unresolved error after reasonable
retries). Surface assessment/plan/progress inline, then keep going.

### Technical Preferences
- Target framework: **net10.0** (current LTS, EOL 2028-11-14)
- generateNewUnitTests = false — do not generate new unit tests beyond what's needed to validate
- passUnitTests = true — existing/produced tests must pass
- securityComplianceCheck = true — no known vulnerable packages after upgrade

### Source Control
- Git repo. Created working branch `upgrade/dotnet10` from `main` before `initialize_scenario`.
- Working tree was clean at start.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web project, 6 controllers, low complexity)

### Compatibility
- Unsupported Packages: Resolve Inline (small set, all have known replacements)
- Unsupported API Handling: Fix Inline
- System.Web Adapters: Direct Migration to ASP.NET Core APIs
- Assembly Binding Redirects: Remove (not needed on modern .NET, unified assembly versions)

### Modernization
- Configuration Migration: Migrate to appsettings.json (connection string + custom settings)
- Nullable Reference Types: Not enabled (out of scope — avoid unrelated churn across all files)
- Entity Framework: N/A — already EF Core; upgrade EF Core 3.1.32 → EF Core 10.x in place

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project solution (`ContosoUniversity.csproj`) — no dependency graph to tier; In-place rewrite confirmed for the web project.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion (task 01) stays on net48 (structural only, no TFM change); TFM + hosting-model migration (task 02) is the API-surface change; never conflate the two
- No existing automated tests in the repo — final validation task relies on `dotnet build` (0 errors/0 warnings) as the primary gate; `generateNewUnitTests=false` per success criteria, so no new test projects are created
- Fix all compilation errors in one bounded pass per task — not an open-ended retry loop
- Direct migration from System.Web to ASP.NET Core APIs (no compatibility shim package)

## Decisions
- Proceeding directly through Assessment → Planning → Execution without pausing for review,
  per Automatic flow mode and since task requirements fully specify target framework and scope.
- `generate_dotnet_upgrade_assessment` could not MSBuild-evaluate the legacy (non-SDK) web
  application project on this Linux environment (missing `Microsoft.WebApplication.targets`,
  a Visual Studio–only import). Assessment was completed manually by reading the project files
  directly; see assessment.md for details. This is an environment/tooling limitation, not a
  user decision point, so execution proceeds without pausing.
- Upgrade Options were derived from the task's explicit requirements and assessment signals
  and are being surfaced (not blocked on) per Automatic flow mode — see plan.md `## Upgrade
  Options` for the confirmed set and rationale.
- Commit Strategy: Single Commit at End (matches All-at-Once per planning rules).
- **Tool outage**: `start_task` fails on every attempt with "plan.md exists but could not
  be parsed into tasks" — confirmed to be a backend plan-parser/LLM-client issue, not a
  plan.md content/format problem (reproduced with a minimal single-task plan.md, which
  also failed identically). Per Automatic mode ("only pause when genuinely blocked"),
  this is a tooling outage outside agent control, not a user decision point — proceeding
  with direct execution of plan.md's tasks, tracked via the session's own todo list, and
  will retry `start_task`/`complete_task` periodically to resync official state.

## Final Completion Summary

All three plan tasks completed via **manual execution** (MCP `start_task`/`complete_task`
backend remained unavailable — "plan.md could not be parsed... restore its internal LLM
client" — for the entire session, confirmed via isolated minimal-plan test to be an
infrastructure outage, not a plan.md formatting issue; retried periodically, including once
more after finishing all code changes, with no change in outcome). Progress was tracked via
the session's SQL `todos` table instead, and is reflected here and in `tasks.md`.

### What changed
- Converted `ContosoUniversity.csproj` from legacy/`packages.config` style to SDK-style
  (`Microsoft.NET.Sdk.Web`), targeting `net10.0`.
- Removed `Global.asax(.cs)`, `App_Start/*`, `Properties/AssemblyInfo.cs`,
  `Views/Web.config`, `Web.Debug.config`, `Web.Release.config`, `packages.config`.
- Added `Program.cs` (top-level statements, minimal hosting model) replacing
  `Global.asax` + `App_Start` (routing, DI, DB init, exception handling, static files).
- Added `appsettings.json` / `appsettings.Development.json` replacing `Web.config`
  app/connection settings.
- Rewrote `Data/SchoolContextFactory.cs` as an `IDesignTimeDbContextFactory` reading
  `appsettings.json`.
- Rewrote all 6 controllers (`BaseController`, `Home`, `Students`, `Courses`,
  `Instructors`, `Departments`, `Notifications`) from `System.Web.Mvc` to
  `Microsoft.AspNetCore.Mvc` (`IActionResult`, `NotFound()`, `BadRequest()`,
  constructor DI, `IFormFile` file upload in `CoursesController`,
  `TryUpdateModelAsync` in `InstructorsController`).
- Rewrote `Services/NotificationService.cs`: replaced Windows-only MSMQ
  (`System.Messaging`, no modern/cross-platform NuGet package exists) with an
  in-memory `ConcurrentQueue`-backed singleton, same public API — documented
  limitation: notifications do not persist across app restarts/instances.
- Deleted empty dead file `Services/LoggingService.cs`.
- Moved `Content/` and `Scripts/` to `wwwroot/` (ASP.NET Core static file convention).
- Fixed `Views/Shared/_Layout.cshtml` and 8 Create/Edit views: replaced
  `@Styles.Render`/`@Scripts.Render` (System.Web.Optimization, no Core equivalent)
  with literal `<link>`/`<script>` tags.
- Rewrote `Views/Shared/Error.cshtml` (removed `System.Web.Mvc.HandleErrorInfo`
  model and `HttpContext.Current`).
- Added `Views/_ViewImports.cshtml` (tag helpers, model namespaces).
- Added direct `PackageReference` to `System.Security.Cryptography.Pkcs` 10.0.14 to
  remediate a known moderate/high severity vulnerability (NU1902/NU1903) pulled in
  transitively via `Microsoft.Data.SqlClient` 7.1.1.
- Added `.gitignore` (none existed previously) to exclude `bin/`, `obj/`, `.vs/`.

### Validation results
- `dotnet restore`: clean, 0 warnings (after pinning `System.Security.Cryptography.Pkcs`).
- `dotnet build` (project and solution): **Build succeeded — 0 Warning(s), 0 Error(s).**
- `dotnet list package --vulnerable --include-transitive`: **no vulnerable packages.**
- No test projects exist in the repository (`generateNewUnitTests=false` honored;
  `passUnitTests=true` is vacuously satisfied — no automated tests exist to run).

### Success criteria status
- `passBuild=true` → ✅ met.
- `generateNewUnitTests=false` → ✅ honored (no new test projects created).
- `passUnitTests=true` → ✅ vacuously met (no existing test projects found).
- `securityComplianceCheck=true` → ✅ met (EF Core upgraded 3.1.32 → 10.0.14;
  `Microsoft.Data.SqlClient` 7.1.1; no vulnerable packages reported).

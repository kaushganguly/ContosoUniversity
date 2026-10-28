# Scenario Instructions — dotnet-version-upgrade

## Goal
Upgrade ContosoUniversity from .NET Framework 4.8 (legacy ASP.NET MVC 5, packages.config) to .NET 10.0 (latest LTS):
- SDK-style project file conversion
- packages.config → PackageReference
- ASP.NET MVC 5 → ASP.NET Core MVC
- Entity Framework 6 → Entity Framework Core
- Configuration migration (Web.config → appsettings.json / Program.cs)
- API compatibility fixes

## Task Reference
- TaskId (external): 001-upgrade-dotnet-to-net10
- Success Criteria: passBuild=true, generateNewUnitTests=false, passUnitTests=true, securityComplianceCheck=true

## User Preferences

### Technical Preferences
- Target framework: net10.0 (latest LTS)

### Execution Style
- Flow Mode: **Automatic** — do not pause for user confirmation at any stage. Only stop if genuinely blocked (missing info, unresolvable ambiguity, hard error). Surface assessment/plan/progress inline and keep moving.

### Source Control
- Working branch: upgrade-to-lts-20261028080508 (already created and checked out before initialize_scenario)
- Commit strategy: commit progress as tasks complete

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package: Microsoft.AspNet.Web.Optimization)
- Windows Native APIs: No Compatibility Pack (isolated System.Messaging/MSMQ usage in NotificationService.cs; replaced with cross-platform in-process queue since target build/runtime is cross-platform)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs

### Modernization
- Assembly Binding Redirects: Remove
- Nullable Reference Types: Leave Disabled

### Reliability
- Test Coverage: Skip (user success criteria specifies generateNewUnitTests=false; no existing test project in solution)

## Infrastructure Note — MCP task orchestration unavailable

`start_task` fails deterministically for every task ID with:
`"plan.md exists but could not be parsed into tasks"`. Root cause (confirmed via
`/tmp/UA/logs/*-agent.log`): the MCP server's internal plan-parser issues LLM
sampling requests back through the MCP host; every such sampling call in this
session returns content `"The user cancelled the request."` instead of a real
completion, so JSON deserialization of `LLMPlanParseResult` fails after 3 retries
x5 attempts, every time, for *any* internally-sampled call (also observed for
`SkillMatchResult`). This is a host/MCP-sampling-bridge limitation of this specific
CLI session, not a defect in `plan.md`'s content or formatting — multiple retries
and a simplified plan did not change the outcome.

**Decision**: proceed with executing the plan directly (file edits, builds, tests)
while keeping all scenario artifacts (`assessment.md`, `plan.md`, `tasks.md`,
`scenario-instructions.md`) up to date by hand, since the `start_task` /
`complete_task` state-tracking tools are not usable this session. `tasks.md`
checkboxes are updated manually as each task's work completes and is validated,
mirroring what `complete_task` would have recorded.

## Decisions
- Single-project solution (ContosoUniversity.csproj only), 7 controller files (~3,392 LOC), 🟢 Low difficulty per assessment → Upgrade Strategy = All-at-Once, Project Approach = In-place rewrite (not side-by-side), matching the user's explicit requirement to migrate fully to ASP.NET Core MVC.
- No third-party logging, DI container, or cookie authentication detected — those options are not applicable.
- EF Core (3.1.32) already in use (not EF6) — Entity Framework option not applicable; EF Core will be upgraded to the version matching net10.0.
- System.Messaging/MSMQ usage found in Services/NotificationService.cs — Windows-only API with no .NET Core equivalent. Since build must succeed on this (Linux) environment, it will be replaced with a cross-platform in-process queue (System.Threading.Channels) preserving the notification queue semantics, rather than adding Microsoft.Windows.Compatibility (which would keep the app Windows-only at runtime).
- A stub `Microsoft.WebApplication.targets` file was created at `/usr/share/dotnet/sdk/10.0.403/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets` to allow MSBuild tooling (assessment/analysis tools) to evaluate the legacy ASP.NET Web Application project format on this Linux machine (no Visual Studio installed). This is a machine-level workaround only, not a repo file, and is irrelevant once the project is converted to SDK-style / ASP.NET Core.
- No existing scenario-initialization skill was available in this environment; pre-initialization was carried out directly from the scenario's Pre-Initialization section instructions, using parameters already fully specified in the user's request (target framework, automatic mode), so the combined-confirmation pause was skipped per Automatic mode rules.
- Used `ConcurrentQueue<Notification>` (not `System.Threading.Channels`) for the NotificationService replacement — simpler for the synchronous send/receive API surface already in use by callers (`ReceiveNotification()` returning `null` when empty), avoids introducing async semantics not present in the original contract.
- Pinned `System.Security.Cryptography.Pkcs` to 10.0.14 directly in the csproj to override a vulnerable transitive 9.0.11 version pulled in by `Microsoft.EntityFrameworkCore.Design`, resolving NU1902/NU1903 security advisories — required for `securityComplianceCheck=true`.
- Removed the machine-level `Microsoft.WebApplication.targets` stub once the project became SDK-style (confirmed no longer needed; was never part of the repo).

## Final Status
- Build: `dotnet build ContosoUniversity.sln` → **Succeeded, 0 Warnings, 0 Errors.**
- Tests: No test projects in the solution; `passUnitTests` trivially satisfied (nothing to run), consistent with `generateNewUnitTests=false`.
- Smoke test: App starts, `GET /` → 200 OK. `GET /Students` → 500 due to no SQL Server/LocalDB available in this Linux sandbox (environment-only limitation, not a code defect — LocalDB never worked on Linux for this app either, before or after the upgrade). Startup no longer crashes when the DB is unreachable (try/catch added around seed-data initialization).
- All 4 plan tasks (01–04) completed; `tasks.md` updated to ✅ for all tasks; see `tasks/progress-details.md` for the full per-task change log.

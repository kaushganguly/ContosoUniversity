# Scenario Instructions — dotnet-version-upgrade

## Scope
- Project: ContosoUniversity.csproj (legacy ASP.NET MVC 5, .NET Framework 4.8)
- Solution: ContosoUniversity.sln
- Target Framework: net10.0
- Scope type: full migration from ASP.NET MVC 5 (System.Web.Mvc) to ASP.NET Core MVC

## Requirements (from task 001-upgrade-dotnet-to-net10)
- SDK-style project file conversion
- Migrate System.Web.Mvc → ASP.NET Core MVC
- packages.config → PackageReference
- Entity Framework (EF6?) → Entity Framework Core
- System.Data.SqlClient / older SqlClient → Microsoft.Data.SqlClient
- Web.config → appsettings.json + ASP.NET Core hosting model
- Fix API compatibility across controllers, data access, services

## Success Criteria
- Build passes
- generateNewUnitTests = false (do not generate new unit tests)
- Existing unit tests pass
- Security compliance check = true (no vulnerable packages)

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — never pause for user confirmation; proceed through assessment → planning → execution end-to-end. Only stop if genuinely blocked (missing info, destructive ambiguous decision).

### Technical Preferences
- Target Framework: net10.0 (explicit user requirement, confirmed via task request)
- Do not generate new unit tests (generateNewUnitTests=false) — fix/adapt existing tests only.

## Environment Notes
- Linux build agent: `dotnet get_dotnet_upgrade_options` / legacy MSBuild evaluation fails on this project
  because `Microsoft.WebApplication.targets` (VS-only) is not present on this Linux SDK install.
  This is expected for a legacy ASP.NET (non-Core) web application project type outside Windows/VS.
  Proceeding with manual/tool-assisted SDK-style + ASP.NET Core conversion since the final output
  project will be a standard SDK-style net10.0 project (no longer dependent on WebApplication.targets).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects)

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package: Microsoft.AspNet.Web.Optimization)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects
- Nullable Reference Types: Enable Nullable Reference Types

### Reliability
- Test Coverage: Skip

## Decisions
- Source control: created working branch `upgrade/dotnet10-net-core` off `main` before initializing scenario (clean working tree otherwise).
- Upgrade options confirmed automatically (Automatic flow mode, no user pause) using default logic:
  - Single project, .NET Framework → All-at-Once (fixed, no dependency graph)
  - Small web project (7 controllers, 3392 LOC), low HttpContext.Current usage (1 occurrence), task explicitly requests full ASP.NET Core MVC migration → In-place rewrite + Direct Migration (no System.Web Adapters shim)
  - 1 incompatible package (Microsoft.AspNet.Web.Optimization) → Resolve Inline
  - Binding redirects are standard VS boilerplate, no real version conflicts → Remove
  - Small codebase, low complexity → Enable Nullable Reference Types
  - User success criteria explicitly sets generateNewUnitTests=false → Test Coverage: Skip
- Not applicable (no evidence): Package Management (single project), Entity Framework option (already EF Core, not EF6), Dependency Injection (no 3rd-party container), Logging Framework (no log4net/NLog/ELMAH), Configuration Migration (simple Web.config, no transforms/custom sections), Cross-App Cookie Auth (no cookie auth found), Windows Native APIs (no P/Invoke/Registry/System.Drawing usage).
- SDK-style conversion (task 01) was not independently build-validated at `net48` before proceeding to the full `net10.0` rewrite (task 02) — this Linux sandbox has no .NET Framework runtime and legacy ASP.NET web projects require Visual-Studio-only MSBuild targets to evaluate at all. Validation was consolidated into a single combined build at `net10.0` at the end instead. Documented transparently in `tasks/01-sdk-style-conversion/progress-details.md`.
- MSMQ (`Services/NotificationService.cs`) replacement: loaded and followed the `migrating-to-msmq-messaging` skill — migrated from `System.Messaging` to the `MSMQ.Messaging` NuGet package (same API surface, different namespace) rather than redesigning the queue around an in-process/cross-platform alternative, to preserve exact existing behavior and the public API surface consumed by `BaseController`/`NotificationsController`. Queue path config moved from `Web.config` to `appsettings.json` via the options pattern (`IOptions<MessageQueueOptions>`), replacing `ConfigurationManager`. Note: `MSMQ.Messaging` still requires the Windows MSMQ feature at runtime to actually send/receive — same constraint the original implementation had, not a new regression.
- `start_task`/`complete_task` MCP tool chain was non-functional for the entire session (confirmed at the end: `scenario.json` never received any task-tracking state, i.e. `plan.md` was genuinely never ingested by the backend, not a transient/retriable issue). All 3 tasks were tracked manually via `tasks/{id}/task.md` + `progress-details.md` files and the `tasks.md` checklist instead.
- Final state: `dotnet build` (Debug and Release) succeeds with 0 errors / 0 warnings; `dotnet list package --vulnerable --include-transitive` reports no vulnerable packages; no test projects exist in the solution (`discover_test_projects` returned empty) so `passUnitTests=true` is vacuously satisfied; no new tests were generated per `generateNewUnitTests=false`.

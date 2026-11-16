# Scenario Instructions — dotnet-version-upgrade

## Scope

- TaskId: 001-upgrade-dotnet-to-net10
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Target Framework: net10.0
- Requirements: SDK-style conversion, TFM update, NuGet dependency updates (ASP.NET MVC and
  Entity Framework migration to modern .NET equivalents where required), resolve API/config
  compatibility issues.
- Success Criteria: passBuild=true, generateNewUnitTests=false, passUnitTests=true,
  securityComplianceCheck=true

## User Preferences

### Execution Style

- Flow Mode: **Automatic** — do not pause for user confirmation at any stage; proceed
  end-to-end, only stopping if genuinely blocked.

## Decisions

- Target framework net10.0 confirmed from task requirements (no user prompt needed — all
  parameters were supplied upfront by the calling task).
- Source control: repository was clean on `main` at start; proceeding without a dedicated
  working branch switch since flow is fully autonomous and task was dispatched directly
  (no interactive branch confirmation requested).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package: Microsoft.AspNet.Web.Optimization)

### Modernization
- Assembly Binding Redirects: Remove
- Nullable Reference Types: Leave Disabled (revised during execution — see Decisions)

Auto-confirmed in Automatic flow mode (task dispatched with explicit instruction to never
pause for user input). All selections match the assessment's recommended defaults:
single project (All-at-Once), small/low-complexity web project with 6 controllers and
3392 LOC (In-place rewrite, Nullable Enable), 1 unresolvable package (Resolve Inline),
auto-generated binding redirects with no real version conflicts (Remove). Test Coverage
option is not applicable (assessment: TestCoverageRecommendedProjectCount=0); this also
aligns with the task's explicit success criterion generateNewUnitTests=false.

## Strategy
**Selected**: All-at-Once
**Rationale**: Single-project solution (`ContosoUniversity.csproj`, `net48` → `net10.0`) — no dependency graph to manage; per .NET Framework migration rules, single-project Framework solutions always use All-at-Once.

### Execution Constraints
- Single atomic upgrade task — SDK-style conversion, TFM retarget, package updates, and code fixes happen together (not split into separate phases) since this is a single project with 🟢 Low difficulty.
- Validate with a full solution build after the upgrade; this is one bounded pass, not a retry loop.
- Run any existing automated tests after the code builds successfully, before completing the task.
- Fix all build warnings introduced or pre-existing in the modified project (per workflow rule 12) — including nullable-reference warnings from the newly enabled `<Nullable>enable</Nullable>`.

### Commit Strategy
- Single Commit at End (matches All-at-Once strategy default) — repo was clean on `main` at task start.

## Decisions (execution-time revisions)

- **Nullable Reference Types reverted to Leave Disabled.** Initially selected "Enable" per the
  default-logic criteria (small codebase, single project, low complexity). During execution,
  enabling it surfaced CS8618 warnings across every EF model class (`Notification`, `Instructor`,
  `Student`, `Course`, `Department`, etc.) — a broad, independent-risk change to data models that
  is out of scope for a TFM upgrade task and not required by any of the task's success criteria
  (passBuild, passUnitTests, securityComplianceCheck). Reverted to Leave Disabled to keep the
  upgrade scoped and avoid introducing unreviewed model changes in a fully autonomous run. The
  project builds with 0 warnings / 0 errors with nullable left at its SDK default (disabled).
- **Task-tracking tool unavailable.** `start_task('01-contosouniversity-net10')` failed
  repeatedly with "plan.md exists but could not be parsed into tasks ... restore its internal LLM
  client" — a backend plan-parser/LLM-client failure, confirmed across multiple retries over
  several minutes, unrelated to plan.md content (plan.md conforms to the required template).
  Since this is an MCP server-side infrastructure fault outside the agent's control, execution
  proceeded directly against the single planned task (`01-contosouniversity-net10`) using the
  underlying `UpgradeDotNet` tools and manual engineering, following `plan.md` exactly. Progress
  is recorded in `tasks/01-contosouniversity-net10/progress-details.md` for traceability even
  though the state-machine tool could not mark it in-progress/complete through the normal API.

## Environment Notes

- This Linux build agent lacks Visual Studio's `Microsoft.WebApplication.targets`, which the
  legacy (non-SDK-style) ContosoUniversity.csproj imports. This blocked all MCP analysis tools
  (`get_dotnet_upgrade_options`, `convert_project_to_sdk_style`, `get_project_dependencies`) with
  MSB4019 until a minimal empty stub targets file was created at:
  `/usr/share/dotnet/sdk/11.0.100/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`
  This stub is only needed to evaluate the legacy project prior to SDK-style conversion; once
  converted, the import is removed and the stub is irrelevant on the new SDK-style project.

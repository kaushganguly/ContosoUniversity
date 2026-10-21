# Scenario Instructions — dotnet-version-upgrade

## Task
- TaskId: 001-upgrade-dotnet-to-net10
- Description: Upgrade ContosoUniversity from .NET Framework 4.8 to .NET 10.0
- Requirements: SDK-style conversion, target framework update to net10.0, migration from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC equivalents, NuGet package updates for .NET 10 compatibility, resolve API/configuration incompatibilities.
- Success Criteria: passBuild=true, generateNewUnitTests=false, passUnitTests=true, securityComplianceCheck=true

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user review at any stage. Only stop if genuinely blocked.
- No new unit tests should be generated (generateNewUnitTests=false). Existing tests (if any) must pass.

### Technical Preferences
- Target framework: net10.0
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: ContosoUniversity.csproj (ASP.NET MVC 5 / .NET Framework 4.8, non-SDK style)

## Decisions
- Working branch `upgrade/dotnet10` created from `main` before initializing scenario (git repo, clean working tree).
- Proceeding directly with Assessment stage without pausing, per Automatic mode and explicit user instruction.
- `generate_dotnet_upgrade_assessment` could not evaluate the project (MSBuild `Microsoft.WebApplication.targets`
  missing in this Linux sandbox — a VS-only web-project import). `assessment.md` was produced manually instead.
- Wire-contract gate (`migrating-webapi-odata`) evaluated for `NotificationsController` JSON endpoints:
  recorded NOT APPLICABLE — internal-only AJAX endpoint, no OData/Atom, no custom serializer, no documented
  external consumer. System.Text.Json will preserve CLR (PascalCase) property names to match the existing
  front-end JS (`notifications.js`), per the content-negotiation skill's recommended recipe.

## Upgrade Options
- **Upgrade Strategy**: All-at-Once — selected: single-project solution, no project-to-project dependencies
  (non-negotiable per the .NET Framework migration override rule for single-project solutions).
- **Project Approach** (ASP.NET Framework web project): In-place rewrite — selected by default given explicit
  user requirement ("migration from ASP.NET MVC 5/System.Web to ASP.NET Core MVC equivalents"), single small
  project (~2,000 LOC), fully automatic/non-interactive CI run with no need to run two hosts side-by-side.
- **Test Coverage**: Skip — `generateNewUnitTests=false` requested; no existing test projects in the solution.

## Strategy
**Selected**: All-At-Once (single project, in-place ASP.NET Framework → ASP.NET Core migration)
**Rationale**: Single-project solution; .NET Framework migration override mandates All-at-Once for
single-project solutions. In-place Project Approach chosen because the user explicitly requested full
conversion to ASP.NET Core MVC, not a side-by-side run.

### Execution Constraints
- Single atomic task covering: SDK-style conversion + TFM upgrade + full ASP.NET Core MVC rewrite
  (merged per the "very small solution" adaptation rule — 1 project).
- Follow the `migrating-aspnet-framework-to-core` skill's In-Place mode phase sequence: baseline capture →
  project file/SDK → entry point/host → configuration → DI → controllers → middleware → views → cleanup/verification.
- Validate with a full solution build after the upgrade (single bounded pass; fix all compile errors before
  declaring done).
- No old project to keep alive / no YARP proxy (in-place, not side-by-side).
- No test projects exist — `passUnitTests` success criterion is satisfied by the absence of failing tests;
  do not generate new tests (`generateNewUnitTests=false`).

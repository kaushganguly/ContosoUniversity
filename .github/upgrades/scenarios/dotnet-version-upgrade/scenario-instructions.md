# Scenario Instructions — dotnet-version-upgrade

## Scope

- Solution: `ContosoUniversity.sln`
- Project: `ContosoUniversity.csproj` (ASP.NET MVC 5 web app, .NET Framework 4.8, legacy/non-SDK-style project)
- Target Framework: `net10.0`
- Requirements:
  - Convert `ContosoUniversity.csproj` to SDK-style project format
  - Migrate from classic ASP.NET MVC (System.Web) to ASP.NET Core MVC
  - Update target framework monikers
  - Update NuGet dependencies to .NET 10.0-compatible versions

## Success Criteria

- passBuild = true
- generateNewUnitTests = false
- passUnitTests = true
- securityComplianceCheck = true

## Preferences

### Flow Mode

**Automatic** — do not pause for user review at any stage (assessment, planning, breakdown, or execution). Only pause if genuinely blocked (missing info, ambiguous decision with major consequences). Surface artifact paths inline and keep proceeding.

### Source Control

- Git repo detected; working tree was clean (only untracked `obj/`) at start.
- Created and switched to working branch `modernize-upgrade-net10-20261029-081613` before calling `initialize_scenario`.

### Technical Preferences

- Target framework: net10.0 (user explicitly requested; this is a hard requirement, not a suggestion from `get_dotnet_upgrade_options`).
- `get_dotnet_upgrade_options` could not evaluate the legacy web project on this Linux build agent (missing `Microsoft.WebApplication.targets`, a Windows/VS-only MSBuild import) — this is expected for non-SDK ASP.NET MVC web projects on Linux and does not block the upgrade. Proceeding using assessment/planning/execution tools which operate on file contents directly.

## Upgrade Options

| Option | Selected | Rationale |
|---|---|---|
| Upgrade Strategy | All-at-Once | Single project (1 project total) + targets .NET Framework → All-at-Once is the non-negotiable strategy per framework-migration planning rules. |
| Project Approach (web project) | In-place | User explicitly requested transforming the existing `ContosoUniversity.csproj` in place (SDK-style conversion + MVC-to-Core migration of the same project), not a side-by-side YARP scaffold. No new Core project is created; the old project is directly converted. |
| Test Coverage | Skip | `generateNewUnitTests=false` is an explicit success criterion; no test projects exist in the repo today. |

## Decisions

- No separate confirmation pause was done before `initialize_scenario`: the user's initial request already specified target framework (net10.0), full scope (SDK-style conversion + MVC->Core migration), and explicit Automatic flow mode with no pausing. All required pre-init parameters were already provided.
- `start_task` consistently fails with "plan.md exists but could not be parsed into tasks ... restore its internal LLM client" regardless of plan.md formatting (tried both prose task list and explicit `**NN-slug**:` IDs) — this is an MCP backend/infra failure (its own internal LLM client), not a plan-content issue. Per its own error text ("Do not regenerate or reformat the plan solely in response to this error"), reformatting plan.md further was not attempted again.
- Given the backend task-tracking tool (`start_task`/`complete_task`/`break_down_task`) is unusable in this environment, task progress is tracked manually: a SQL `todos` table (ids matching plan.md task IDs) plus this file and `progress-details.md` per task, so the artifacts stay consistent with what the tool-driven flow would have produced and a future session can resume via `get_state` + these files.
- `generate_dotnet_upgrade_assessment` / `get_dotnet_upgrade_options` could not evaluate the legacy project (missing `Microsoft.WebApplication.targets`, Windows/VS-only) — assessment.md is a mostly-empty shell; `plan.md`'s "Assessment Note" section carries the real (manually-gathered) analysis instead.
- Dropped `Microsoft.Identity.Client` entirely during Task 03 (was a direct, unused `packages.config` leftover with zero code references) and added an explicit pin on `System.Security.Cryptography.Pkcs` 10.0.14 to remediate a moderate/high NuGet advisory pulled in transitively at 9.0.18 — final build has 0 NuGet advisory warnings, satisfying `securityComplianceCheck=true`.
- Task 03/04 complete: `dotnet build ContosoUniversity.sln -warnaserror` and `dotnet publish -c Release` both succeed with 0 warnings/0 errors. No test projects exist in the repo (confirmed by search), so `passUnitTests=true`/`generateNewUnitTests=false` are trivially satisfied. Runtime smoke test confirms DI/MVC/routing pipeline initializes correctly; it fails only at DB-seed time due to `LocalDB not supported on this platform` (expected — no SQL Server available in this Linux sandbox; original app had the same LocalDB dependency). Full details in `progress-details.md`.

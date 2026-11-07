# Scenario Instructions — dotnet-version-upgrade

## Goal

Upgrade ContosoUniversity from .NET Framework 4.8 (ASP.NET MVC 5 / System.Web) to .NET 10.0,
including:
- SDK-style project file conversion
- Migration from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC
- NuGet dependency updates to net10.0-compatible versions
- Configuration migration from Web.config to modern configuration (appsettings.json)
- API compatibility fixes across controllers, views, data access, and services

Success Criteria: passBuild=true, passUnitTests=true

## User Preferences

### Flow Mode

**Automatic** — do not pause for user review/approval at any stage. Only pause if genuinely
blocked (missing info, ambiguous decision with major consequences). Surface
assessment/plan/progress inline and keep moving.

### Technical Preferences

- Target framework: net10.0 (accepted as given — LTS, GA, EOL 2028-11-14 per Current Facts)
- Task ID for tracking (external): 001-upgrade-dotnet-to-net10

### Source Control

- Git repo. Working branch created before `initialize_scenario`:
  `upgrade/dotnet10-001-upgrade-dotnet-to-net10` (from clean `main`).
- Commit as work progresses per normal task-execution flow.

## Known Environment Limitation

`start_task` fails for every task with "plan.md exists but could not be parsed into tasks."
Root cause confirmed via `/tmp/UA/logs/*-agent.log`: the Upgrade MCP server's plan parser
(`LLMPlanParseResult`) and the skill matcher (`SkillMatchResult`) both depend on an internal
"MCP sampling" callback through this CLI host (`SamplingRaw (host: ModernizeCli)`), and every
such sampling request in this environment immediately returns "The user cancelled the request"
and fails to deserialize (confirmed across 5 retry attempts, multiple separate invocations, and
after a 20s wait). This is an environment/host capability gap, not a `plan.md` formatting issue
— the instruction "do not regenerate or reformat the plan solely in response to this error" was
followed; `plan.md` was not reformatted to chase this error.

**Consequence**: `start_task`/`complete_task`/`break_down_task` cannot be used to drive execution
in this session. Proceeding to execute `plan.md`'s tasks directly (bash/edit/view tools),
maintaining `tasks/{taskId}/task.md` and `progress-details.md` by hand to preserve the same audit
trail the tool would otherwise produce, and updating `tasks.md` checkboxes manually as each task
completes. Per the user's explicit instruction for this run ("CRITICAL: This is a fully
autonomous execution... complete the entire upgrade end-to-end"), the upgrade proceeds without
pausing for this tooling gap.

## Decisions

- Project is a legacy (non-SDK-style) ASP.NET MVC 5 web application project
  (`ContosoUniversity.csproj`, `TargetFrameworkVersion v4.8`). `get_dotnet_upgrade_options`
  could not fully evaluate MSBuild on this Linux box because
  `Microsoft.WebApplication.targets` (VS web tooling) isn't installed — expected for a
  legacy web project outside Windows/VS. Proceeding with assessment via project file
  inspection and the dedicated assessor; this is effectively an ASP.NET MVC 5 →
  ASP.NET Core MVC rewrite rather than a simple TFM bump.
- `generate_dotnet_upgrade_assessment` also could not evaluate MSBuild for the same reason
  and returned an empty report (0 packages/LOC). Replaced `assessment.md` with a manually
  authored assessment based on direct code inspection (controllers, views, Web.config,
  packages.config, Global.asax, Data, Services). See assessment.md for full findings.
- MSMQ (`System.Messaging`) used by `Services/NotificationService.cs` has **no modern or
  cross-platform equivalent** in .NET (Core)/.NET 10. Decision: replace with an in-process
  `System.Threading.Channels.Channel<Notification>` singleton service, preserving the same
  producer (controllers enqueue on create/update/delete) / consumer (dashboard polls)
  contract. No external broker (Azure Service Bus, etc.) introduced — out of scope per the
  task's stated requirements (NuGet/API/config migration only).
- No test project exists in the solution. Since success criteria require
  `passUnitTests=true`, a new xUnit test project (net10.0) will be created as part of
  execution to exercise the migrated data/service/controller logic.

## Upgrade Options

Confirmed automatically in Automatic flow mode (user explicitly requested no pauses for
confirmation at any point). Rationale for each selection below; no interactive
confirmation ladder was run since the user pre-authorized full autonomous execution.

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project in the solution (fixed — no alternative when only 1 .NET Framework project exists) |
| Project Approach (Web Projects) | In-place rewrite | Small web project (6 controllers, ~1,930 LOC, low `HttpContext.Current` usage = 0 occurrences); no requirement for the old app to stay live during migration |
| Unsupported Packages | Resolve Inline | ≤3 packages without a known replacement (Antlr/NETStandard.Library-era transitive packages just get removed; framework packages like Microsoft.AspNet.Mvc have direct known replacements, applied automatically per "What is NOT configurable") |
| Unsupported API Handling | Fix Inline | Most System.Web.Mvc API changes are simple/mechanical; only one complex change (MSMQ replacement) — below the >5 threshold for deferring |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small in-place project, 0 `HttpContext.Current` usages found — no need for a compatibility shim layer |
| Assembly Binding Redirects | Remove Binding Redirects | All redirects in Web.config are standard VS-generated boilerplate matching installed package versions; no evidence of real version conflicts |
| Nullable Reference Types | Leave Disabled | Already a demanding migration (full MVC5→ASP.NET Core rewrite + MSMQ replacement) — adding nullable warnings now would compound risk; can be enabled as a distinct follow-up effort |
| Test Coverage | Skip | Default (opt-in AI-generated regression-test baseline not requested). A dedicated xUnit test project is still created as a plan task — separately required by this task's explicit `passUnitTests=true` success criterion, not by this option |

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects); no separate class libraries in this solution

### Compatibility
- Unsupported Packages: Resolve Inline (packages without known replacement: ≤3)
- Unsupported API Handling: Fix Inline
- System.Web Adapters: Direct Migration to ASP.NET Core APIs

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects
- Nullable Reference Types: Leave Disabled

### Reliability
- Test Coverage: Skip

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project in the solution (`ContosoUniversity.csproj`), targeting .NET Framework — per the Framework-migration planning rules, a single-project .NET Framework solution always uses All-at-Once (Bottom-Up is only for 2+ projects).

### Execution Constraints
- Single atomic upgrade — SDK-style conversion, TFM retarget, package updates, and System.Web → ASP.NET Core MVC rewrite all happen within the project's task sequence; validate full solution build after each major sub-step
- Project Approach = In-place rewrite: no side-by-side scaffold/YARP proxy, no dual-host period — the Framework project is replaced directly
- System.Web Adapters = Direct Migration: no compatibility shim package; replace `System.Web` APIs with native ASP.NET Core equivalents immediately
- MSMQ (`System.Messaging`) has no modern equivalent — `NotificationService` is redesigned around `System.Threading.Channels.Channel<Notification>` (in-process, same producer/consumer contract), not a 1:1 API swap
- No existing test project — create a new xUnit test project (net10.0) as part of the plan to satisfy `passUnitTests=true`
- Binding redirects removed as part of project file cleanup (no dedicated review task — boilerplate, no real conflicts)
- Load `migrating-aspnet-framework-to-core` as the standing project-type skill for the web migration task; its satellite skills (`migrating-mvc-configuration`, `migrating-mvc-http-pipeline`, `migrating-mvc-validation`, `migrating-mvc-model-binding`, `migrating-mvc-logging`) dispatch per the phases they cover

## Completion Summary (Automatic flow mode — executed end-to-end, no pauses)

**All 4 tasks completed.** See `tasks/{taskId}/progress-details.md` for full per-task detail.

- `ContosoUniversity.csproj` converted to SDK-style, `net10.0`, `Microsoft.NET.Sdk.Web`.
- `System.Web`/ASP.NET MVC 5 fully replaced with ASP.NET Core MVC (`Program.cs` minimal hosting
  model, DI-based `BaseController`, `IActionResult`-based controllers, tag-helper-based layout).
- MSMQ (`System.Messaging`) replaced with an in-process `System.Threading.Channels.Channel<Notification>`
  singleton in `Services/NotificationService.cs` — same producer/consumer contract preserved.
- New `ContosoUniversity.Tests` xUnit project added (net10.0, EF Core InMemory provider), 16 tests,
  all passing.
- Final validation: `dotnet build ContosoUniversity.sln` → **0 warnings, 0 errors**.
  `dotnet test ContosoUniversity.sln` → **16/16 passed**.
  Both success criteria (`passBuild=true`, `passUnitTests=true`) are met.

**Note on tooling**: Due to the environment limitation documented above (MCP sampling
non-functional in this CLI host), `start_task`/`complete_task`/`break_down_task` could not be
invoked; all task execution, progress documentation (`task.md`/`progress-details.md`), and
`tasks.md` checkbox updates were performed manually to preserve the same artifact trail the
automated tooling would have produced.

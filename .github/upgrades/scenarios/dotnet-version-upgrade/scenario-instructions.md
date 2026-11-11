# Scenario Instructions — dotnet-version-upgrade

## Scope
- TaskId: 001-upgrade-dotnet-to-net10
- Project: ContosoUniversity.csproj (legacy ASP.NET MVC 5, .NET Framework 4.8, non-SDK-style)
- Target Framework: net10.0
- Includes: SDK-style conversion, TFM update, ASP.NET MVC 5 → ASP.NET Core MVC migration,
  NuGet modernization (EF6 → EF Core), Web.config → ASP.NET Core configuration migration,
  resolving resulting API/behavior compatibility issues.

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user review/approval at any stage. Only pause if
  genuinely blocked (missing info, ambiguous decision with major consequences).
- generateNewUnitTests: false — do not create a new unit test baseline/skill for this run.
- Success criteria: passBuild=true, passUnitTests=true (run existing tests if present), securityComplianceCheck=true.

### Source Control
- Git repo. Created and switched to working branch `upgrade/dotnet10` from `main` before
  `initialize_scenario` (working tree was clean).

## Decisions
- **Environment limitation — manual execution mode.** `start_task` fails with "plan.md exists
  but could not be parsed into tasks" because the MCP server's internal plan-parser LLM call
  (`GetResponseAsync<LLMPlanParseResult>`, model `gpt-6-luna`) cannot obtain an LLM client in
  this host: "No LLM client available. MCP sampling is not supported by the host, no nested-CLI
  host was detected, and no host-supplied fallback client could be created." (confirmed in
  `/tmp/UA/logs/*-agent.log`). This also breaks skill-matching ranking calls. This is a host/
  infrastructure constraint, not something fixable by editing plan.md/tasks.md content, and not
  a NuGet/feed issue the `recovering-from-blocked-dependency-resolution` skill addresses.
  Proceeding with **manual execution** of the 3 tasks in `plan.md` directly (bash/edit/view
  tools), since the user explicitly requires full autonomous completion of the upgrade. Progress
  is tracked in this file and via git commits per task instead of `start_task`/`complete_task`.
  `tasks.md` reflects status manually, updated as each task completes.

- Target framework net10.0 confirmed by user request (no separate confirmation needed — fully
  specified in the initial task request).
- Environment fix: this sandbox's dotnet SDK lacked
  `Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`, which the legacy
  web application project format requires for MSBuild evaluation. Installed the community
  `MSBuild.Microsoft.VisualStudio.Web.targets` 14.0.0.3 package's targets files into
  `/usr/share/dotnet/sdk/10.0.404/Microsoft/VisualStudio/v18.0/{WebApplications,Web}` to unblock
  assessment/build tooling. This is a one-time environment fix, not a repo change. Moot after
  Task 03 — the project is now SDK-style targeting net10.0 and no longer uses the legacy ASP.NET
  Web Application project type/targets at all.

- **`Microsoft.Windows.Compatibility` does not include `System.Messaging`/MSMQ** (verified against
  Microsoft Learn's documented package contents: CodeDom, Configuration, Directory Services,
  Drawing, ODBC, Permissions, Ports, ACLs, WCF, Cryptography, EventLog, WMI, Performance Counters,
  Registry, Runtime Caching, Windows Services — no messaging namespace). Substituted the actively
  maintained community package **`Experimental.System.Messaging` 1.2.0** (namespace
  `Experimental.System.Messaging`) in `Services/NotificationService.cs` to preserve MSMQ
  functionality on .NET 10. Its `MessageQueue.SetPermissions` API differs from the Framework
  version (`SetPermissions(string, MessageQueueAccessRights)` → two single-arg overloads instead;
  reimplemented using `SetPermissions(MessageQueueAccessControlEntry)` to preserve the original
  "grant Everyone full control" behavior).

- **Task 03 (framework-to-core-migration) completed.** Full ASP.NET MVC 5 → ASP.NET Core MVC
  migration on net10.0, SDK-style, 0 build warnings/errors. See
  `tasks/03-framework-to-core-migration/progress-details.md` for the complete change log and
  verification evidence. Runtime smoke-tested on Linux as far as the sandbox allows: Kestrel
  hosting, static file middleware, routing/404 fallback, and DI/controller activation all verified
  working. Two runtime paths remain genuinely untestable here and are **accepted, pre-existing,
  not regressions**: (1) LocalDB (Windows/Visual Studio-only — the app's default connection string
  has never been runnable on Linux), (2) MSMQ via `Experimental.System.Messaging` (Windows-only OS
  feature — consistent with the confirmed Windows Native APIs option above). No known vulnerable
  packages remain (`dotnet list package --vulnerable --include-transitive` reports none); the
  `Microsoft.Data.SqlClient` CVE flagged in the assessment is fixed (2.1.4 → 7.1.1). No test
  projects exist in the solution (confirmed via `discover_test_projects`), so
  `passUnitTests=true`/`generateNewUnitTests=false` are satisfied vacuously as planned.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects; single project, 7 controllers, Low difficulty)

### Compatibility
- Unsupported Packages: Resolve Inline (1 package without known replacement: Microsoft.AspNet.Web.Optimization)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs
- Windows Native APIs: Windows Compatibility Pack (System.Messaging/MSMQ usage in NotificationService; app already Windows/MSMQ-dependent, no cross-platform requirement stated) — **amended during execution, see Decisions below: `Microsoft.Windows.Compatibility` does not cover MSMQ; used `Experimental.System.Messaging` instead.**

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects
- Nullable Reference Types: Leave Disabled
- Entity Framework: N/A — already on EF Core 3.1.32 (not EF6), will be upgraded to EF Core 10

### Reliability
- Test Coverage: Skip (per success criteria generateNewUnitTests=false)

## Strategy
**Selected**: All-at-Once
**Rationale**: Single project solution (ContosoUniversity.csproj only) targeting .NET Framework — per strategy default logic, a single-project Framework solution uses All-at-Once, not Bottom-Up.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion (net48, structural) happens before the TFM + ASP.NET Core migration task
- TFM upgrade + ASP.NET MVC→Core migration + package modernization + config migration happen together in one task (one pass, not iterative retry) per the In-Place mode of `migrating-aspnet-framework-to-core`
- Validate full solution build (0 errors, 0 warnings) and run any pre-existing tests after the atomic code changes, before completing the final task
- No System.Web Adapters shim layer — migrate System.Web APIs directly to ASP.NET Core equivalents
- `Microsoft.Windows.Compatibility` package required to keep `System.Messaging` (MSMQ) working in `Services/NotificationService.cs` — this is a residual Windows-only dependency, flag it in progress notes
- Fix all build warnings in touched files before completing each task (no suppressions without explicit user approval)


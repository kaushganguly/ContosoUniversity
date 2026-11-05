# Scenario Instructions — dotnet-version-upgrade

## Scope

- Repo: ContosoUniversity
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Current: .NET Framework 4.8, legacy (non-SDK-style) ASP.NET MVC project using System.Web
- Target Framework: net10.0
- Scope of work: SDK-style conversion + migration off System.Web/ASP.NET MVC to an ASP.NET Core-compatible model + NuGet dependency updates + API compatibility fixes

## Preferences

### Flow Mode

**Automatic** — do not pause for user review at any stage (assessment, planning, breakdown, or between tasks). Only pause if genuinely blocked (missing info, ambiguous decision with major consequences, or unrecoverable error). Surface artifact paths inline and keep moving.

### Execution Style

- Generate no new unit tests (success criteria: `generateNewUnitTests: false`)
- Must pass build (`passBuild: true`)
- Must pass existing unit tests (`passUnitTests: true`)
- Security/compliance check required (`securityComplianceCheck: true`)

### Source Control

- Git repo, working branch: `upgrade/dotnet10-20261105` (created from `main`, which was clean at start)
- Commit strategy: commit at logical checkpoints during execution

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects)

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs
- Assembly Binding Redirects: Remove Binding Redirects

### Modernization
- Nullable Reference Types: Leave Disabled

### Reliability
- Test Coverage: Skip

## Strategy
**Selected**: All-at-Once
**Rationale**: Single project (ContosoUniversity.csproj), net48, legacy non-SDK-style
ASP.NET MVC 5 web app — no dependency graph to manage.

### Execution Constraints
- SDK-style conversion (task 02) must stay on `net48` — never merge with the TFM/API
  surface change in task 03 (different failure modes: structural vs compilation/API).
- Task 03 (TFM retarget + System.Web → ASP.NET Core migration) is expected to be
  broken down into subtasks by concern (startup/hosting, routing, bundling/static
  assets, configuration, controllers/views) — load `migrating-aspnet-framework-to-core`
  and its satellite skills before starting.
- Direct Migration to ASP.NET Core APIs (no System.Web Adapters shim) — replace
  `System.Web` APIs with native ASP.NET Core equivalents immediately, no compatibility
  layer.
- `System.Web.Optimization` bundling has no package replacement — replace with direct
  static asset references (`wwwroot`), per the confirmed "Resolve Inline" option.
- Remove all binding redirects from `Web.config` during SDK-style conversion (task 02)
  rather than fixing individual redirect version conflicts.
- Security fix: bump `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 as part of task 03 package
  updates (addresses a known CVE) — do not defer.
- No existing test project in the solution — "pass unit tests" has no suite to run;
  do not fabricate tests (Test Coverage option = Skip, `generateNewUnitTests: false`).
- Fix all build warnings in the project before completing task 04, not just newly
  introduced ones.

## Known Infrastructure Limitation

`start_task` is currently failing with:
`Cannot start '01-prerequisites': plan.md exists but could not be parsed into tasks.
... restore its internal LLM client ...`

This reproduces even against a minimal single-task plan.md, across multiple retries
and after a cooldown wait, so it is an MCP-server-side plan-parser/LLM-client failure,
not a plan.md formatting issue (confirmed by testing a trivial single-task plan — same
error). Per the tool's own guidance, the plan is NOT being regenerated/reformatted in
response to this.

**Decision**: proceeding with direct manual execution of plan.md's tasks (01-04) using
general-purpose edit/bash/view tools, since the MCP task-tracking layer
(`start_task`/`complete_task`) is unavailable in this environment. Progress is still
recorded per-task under `tasks/{taskId}/progress-details.md` to preserve the audit
trail the workflow expects, and `tasks.md` checkboxes are updated manually to reflect
real progress. `start_task` will be retried opportunistically; if it recovers,
subsequent tasks will use it normally.

## Decisions

- Target framework confirmed as net10.0 per explicit user request (TaskId 001-upgrade-dotnet-to-net10). No alternate framework versions considered.
- Note: MSBuild evaluation of the legacy .csproj currently fails on this Linux build agent because `Microsoft.WebApplication.targets` (a Visual Studio-only target, `$(VSToolsPath)/WebApplications/Microsoft.WebApplication.targets`) is not present. This is expected on non-Windows / non-VS agents for legacy web app project format. The SDK-style conversion step removes this dependency; proceed directly to SDK-style conversion as part of execution rather than blocking on this tool error.
- **Wire-Contract Gate outcome** (task 03, `migrating-webapi-odata` skill prerequisite):
  `NotificationsController`'s two JSON endpoints (`GetNotifications`, `MarkAsRead`) were
  evaluated and found **NOT APPLICABLE** — their only consumer is same-repo
  `Scripts/notifications.js` (migrated to `wwwroot/js/notifications.js` in the same
  task), not an external/independently-versioned client. Full evidence recorded in
  `.github/upgrades/wire-compatibility.md`. As defense-in-depth, the original PascalCase
  JSON field casing was still preserved via `JsonSerializerOptions.PropertyNamingPolicy
  = null` in `Program.cs`, so the unmodified `notifications.js` keeps working under
  ASP.NET Core's `System.Text.Json` (whose default is camelCase, unlike MVC5's
  `JavaScriptSerializer`).
- **MSMQ → Azure Service Bus decision** (task 03): `Services/NotificationService.cs`
  used `System.Messaging.MessageQueue` (MSMQ), which has no supported equivalent on
  .NET 10 (Windows-only legacy API, not a cross-platform/Linux-only limitation — there
  is no modern `System.Messaging` package at all). Followed the repository's
  `migrate-msmq-to-azure-service-bus` skill: rewrote the service on
  `Azure.Messaging.ServiceBus` + `Azure.Identity` (`DefaultAzureCredential`), a single
  queue, no Event Hubs/Event Grid/Storage Queues. `ServiceBus:Namespace` is currently an
  unset/placeholder config value — the feature will not function at runtime until a
  real Azure Service Bus namespace is provisioned and the app identity is granted
  **Azure Service Bus Data Sender/Receiver** (infrastructure/provisioning step, out of
  this code-upgrade task's scope).

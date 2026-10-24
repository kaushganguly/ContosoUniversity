# Scenario Instructions — dotnet-version-upgrade

## Parameters

- Repository root: /home/runner/work/ContosoUniversity/ContosoUniversity
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project(s): /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Target Framework: net10.0 (LTS, GA, EOL 2028-11-14)
- Scope: Full project — SDK-style conversion + System.Web (ASP.NET MVC 5) → ASP.NET Core hosting migration + NuGet dependency updates (EF Core, Microsoft.Data.SqlClient, Microsoft.Extensions.*, Newtonsoft.Json, related packages) + fix resulting API/config compatibility issues across controllers, data access, models, services, views.
- Success Criteria: passBuild=true, generateNewUnitTests=false, passUnitTests=true, securityComplianceCheck=true

## Preferences

### Flow Mode

**Automatic** — do not pause for user review at any stage (assessment, planning, breakdown, execution). Only pause if genuinely blocked (missing info, ambiguous decision with major consequences). Surface artifact paths inline and keep moving.

### Source Control

- Git repo detected, working tree was clean on `main`.
- Created and switched to working branch `upgrade/dotnet10` before `initialize_scenario`.

### Technical Preferences

- Target framework: net10.0 (explicitly requested by user).
- No existing unit test project found yet (to confirm during assessment) — `generateNewUnitTests=false`, so do not create new test projects/tests; only ensure any existing tests still pass.

## Upgrade Options

| Option | Selected | Rationale |
|---|---|---|
| Upgrade Strategy | All-at-Once | Single project in solution — per planning edge-case rule and the .NET Framework strategy-override table ("Single project (1 project total) → All-at-Once"), regardless of the general Framework-solution default of Bottom-Up |
| Project Approach | In-place | No existing ASP.NET Core host/project to migrate into incrementally; single web project; user explicitly requested full migration, not a side-by-side window |
| Test Coverage | Skip | Success criteria specifies `generateNewUnitTests=false`; no existing test project to extend |

Confirmed automatically (Automatic flow mode; user's initial request already specified the complete scope — target framework, SDK-style conversion, hosting migration, package updates). No pause.

## Strategy

**Selected**: All-at-Once
**Rationale**: Single project solution (`ContosoUniversity.csproj` only, no other projects/tests). Per the dotnet-version-upgrade planning edge case ("Single Project → Use All-at-Once strategy, this also applies to single .NET Framework projects"), this overrides the general multi-project Framework rule (which would otherwise mandate Bottom-Up).

### Execution Constraints
- Single atomic upgrade — SDK-style conversion done as its own task (structural, stays off the TFM change) before the TFM/hosting upgrade task, per "SDK-style conversion must never be merged with TFM upgrade"
- One bounded build-and-fix pass for the main upgrade task — not an open-ended retry loop
- Validate full project build after the upgrade task, then run final validation (no test project exists, so `passUnitTests` is satisfied vacuously)
- Follow `migrating-aspnet-framework-to-core` (In-Place mode) phase order during the main upgrade task: project file/SDK → entry point/host → configuration → DI container → controllers → middleware pipeline → (auth — N/A, none present) → views/static assets → cleanup/verification
- Load `migrating-to-msmq-messaging` before touching `NotificationService` (System.Messaging → MSMQ.Messaging)
- Load `migrating-mvc-routing` before touching `RouteConfig.cs` → `Program.cs` endpoint routing
- Load `converting-to-sdk-style` for the SDK-style conversion task

### Environment Notes

- Linux build agent: legacy `Microsoft.WebApplication.targets` (Visual Studio web app build targets) is NOT available in this environment, so MSBuild-based inspection of the legacy non-SDK csproj (`get_dotnet_upgrade_options`) fails with an import error. This is expected for a System.Web-based ASP.NET MVC 5 project on Linux. Proceeded directly to SDK-style/ASP.NET Core conversion based on explicit user requirements rather than relying on that tool's output.
- `start_task`/`complete_task`/`break_down_task` also fail in this environment (MCP internal "sampling" calls to the host LLM return the literal string "The user cancelled the request." instead of JSON, breaking the plan-parser). Both issues are infrastructure/environment problems, not something resolvable by editing `plan.md`/task content. Workaround used throughout: hand-maintained `tasks.md` + `tasks/{taskId}/task.md` + `tasks/{taskId}/progress-details.md`, each clearly annotated with this note for future-session transparency.

## Gate Records

### Wire-compatibility gate (`migrating-webapi-odata` skill) — `NotificationsController.GetNotifications()`

**Finding**: `wwwroot/Scripts/notifications.js` (the only consumer) reads **PascalCase**
JSON properties (`notification.Operation`, `.CreatedAt`, `.Message`, `.CreatedBy`) — the
shape produced by ASP.NET MVC 5's legacy `JavaScriptSerializer`. ASP.NET Core's default
`System.Text.Json` serializer uses camelCase, which would silently break this client.

**Decision: PASS with mitigation, not STOP.** Not an external/separately-hosted
consumer with a contract outside our control — it's the in-repo client migrated in the
same pass. No OData/Atom/public API contract involved.

**Mitigation**: `Program.cs` → `AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null)`
preserves the original PascalCase casing project-wide. `notifications.js` required zero
changes. Verified live via `GET /Notifications/GetNotifications`.

Full detail in `tasks/03-aspnet-core-migration/task.md`.

## Final Summary

Scenario complete — all 4 tasks ✅. Results against the requested success criteria:

| Criterion | Result |
|---|---|
| `passBuild=true` | ✅ `dotnet build` → 0 Warnings, 0 Errors |
| `generateNewUnitTests=false` | ✅ respected — no test project created |
| `passUnitTests=true` | ✅ N/A — solution has no test project; runtime correctness instead verified via a live SQL Server smoke test (DB seeding, all page routes, POST create flows incl. file upload, JSON casing) |
| `securityComplianceCheck=true` | ✅ `dotnet list package --vulnerable --include-transitive` → no vulnerable packages |

Known/deferred items carried forward (pre-existing or structurally unavoidable, not
regressions — see `tasks/03-aspnet-core-migration/task.md` for full detail):
- MSMQ (`MSMQ.Messaging`) is Windows-only at runtime — same constraint existed before
  this migration (`System.Messaging`/MSMQ has no Linux implementation).
- `~/Content/bootstrap.css` was referenced by the old bundle but never existed in the
  repo — pre-existing gap.
- `System.Web.Optimization` bundling/minification has no ASP.NET Core equivalent —
  views now reference pre-minified files directly.
- `executionTimeout="3600"` from the old `Web.config` has no direct Kestrel
  action-level equivalent — not reproduced; flag for follow-up if long-running
  request support becomes a requirement.

No commits were made automatically; all changes are on branch `upgrade/dotnet10` as
working-tree changes, ready for the user to review/commit.

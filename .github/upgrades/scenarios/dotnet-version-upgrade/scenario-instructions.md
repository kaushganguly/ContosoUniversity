# Scenario Instructions — dotnet-version-upgrade

## Scenario Parameters
- Repository: /home/runner/work/ContosoUniversity/ContosoUniversity
- Solution: ContosoUniversity.sln
- Project: ContosoUniversity.csproj (ASP.NET MVC 5, non-SDK-style, .NET Framework 4.8)
- Target Framework: net10.0
- Migration scope: SDK-style conversion, ASP.NET MVC 5 → ASP.NET Core MVC, NuGet dependency updates, configuration migration, API compatibility fixes
- Success Criteria: passBuild=true, passUnitTests=true

## Preferences

### Flow Mode
Automatic — do not pause for user review/approval at any stage. Only pause if genuinely blocked
(missing info, ambiguous decision with major consequences). Surface artifacts and keep moving.

### Execution Style
- Fully autonomous end-to-end execution requested by user/orchestrator (CI-style run).
- Accept tool defaults/suggested target framework and options without user confirmation.

### Technical Preferences
- Target framework: net10.0 (explicitly requested)

## Source Control
- Working branch: upgrade/dotnet10 (created from main before initialize_scenario)
- Commit strategy: commit as work progresses (no explicit user instruction given; default to committing at task completion boundaries)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects)

### Compatibility
- Unsupported Packages: Resolve Inline (Microsoft.AspNet.Web.Optimization has no Core equivalent; removed/replaced inline — small count)
- Windows Native APIs: No Compatibility Pack (System.Messaging/MSMQ is an isolated usage in NotificationService.cs with a clear cross-platform path; Compatibility Pack does not support MSMQ at all)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small web project, ≤10 controllers, in-place approach)

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects (SDK-style + ASP.NET Core eliminates web.config/binding redirects entirely)
- Nullable Reference Types: Enable Nullable Reference Types (small codebase ≤5,000 LOC, single project, low complexity assessment)

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project solution (ContosoUniversity.csproj) — no dependency graph to manage. Assessment shows Low difficulty, 0 API issues, 12 binding-redirect issues, 26 packages needing upgrade.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion is a separate task from the TFM/MVC-to-Core migration task (framework migration rule: never merge these)
- Validate full solution build after the SDK-style conversion task, then again after the MVC-to-Core migration task
- Testing (new unit test project) comes after the core migration task completes and builds with 0 errors
- No multi-targeting, no tiering — this is a single project

## Environment Notes
- Linux build environment: MSBuild legacy web project evaluation fails because
  `Microsoft.WebApplication.targets` (VS-only import) is not present. This affects
  `get_dotnet_upgrade_options` / any tool needing to evaluate the original non-SDK-style
  .csproj via normal MSBuild. Plan around this — rely on SDK-style conversion tool and direct
  file inspection as needed; validate with `dotnet build` once project is SDK-style.
- **MCP `start_task` is permanently broken in this environment** ("plan.md exists but could
  not be parsed into tasks... restore its internal LLM client"), confirmed via 6+ retries
  across the whole session, including after full task completion. Workaround used for this
  entire scenario: executed tasks directly via bash/dotnet CLI/file edits instead of the
  `start_task`/`complete_task` MCP lifecycle; `plan.md`/`tasks.md` kept manually in sync as
  documentation, and `tasks/{taskId}/progress-details.md` written by hand for each task.
- **LocalDB/MSMQ are Windows-only features, unavailable in this Linux sandbox.** Confirmed via
  runtime smoke test: `DbInitializer.Initialize` → `EnsureCreated()` throws
  `PlatformNotSupportedException` against the LocalDB connection string. Resolution:
  (1) `Program.cs` wraps the DB-seed call in try/catch so the app still starts; (2) the new
  xUnit test project uses EF Core's InMemory provider exclusively, so `passUnitTests` has zero
  dependency on a reachable SQL Server/LocalDB instance; (3) `NotificationService` (MSMQ) was
  already designed in task 02 to no-op gracefully when the queue can't be created/opened.
  None of this blocks `passBuild=true` or `passUnitTests=true` — both are satisfied and
  verified in this sandbox.

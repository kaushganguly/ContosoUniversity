# Scenario Instructions — dotnet-version-upgrade

## Scope
- Repository: /home/runner/work/ContosoUniversity/ContosoUniversity
- Solution: ContosoUniversity.sln
- Project: ContosoUniversity.csproj
- Source: Legacy ASP.NET MVC 5 on .NET Framework 4.8, non-SDK-style, packages.config
- Target Framework: net10.0
- Scope of upgrade: SDK-style conversion + ASP.NET Framework MVC → ASP.NET Core MVC migration + package modernization (EF Core upgrade, Newtonsoft→as needed, Microsoft.Data.SqlClient) + Web.config → appsettings.json/Program.cs configuration migration

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for confirmation at any stage; only pause if genuinely blocked. (User explicitly requested fully autonomous execution.)
- generateNewUnitTests: false — do not create new unit test projects/tests unless required to validate behavior.
- Success criteria: passBuild=true, passUnitTests=true, securityComplianceCheck=true

### Technical Preferences
- Target framework confirmed as net10.0 (current LTS, EOL 2028-11-14) per user request — no alternate version offered.

## Source Control
- Git repo: yes
- Working branch: upgrade/net10-migration (created from main, which was clean)
- Commit strategy: commit after each completed task validates successfully

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite

### Modernization
- Test Coverage: Skip

## Notes
- MSBuild tooling on this Linux build agent cannot load the legacy non-SDK-style web project directly
  (`Microsoft.WebApplication.targets` not present on Linux) — dedicated assessor/tools that depend on
  project load may be degraded; proceed with manual/agent-driven analysis of the csproj, packages.config,
  Web.config, Global.asax, Controllers, Views, Models, Data, Services directly.
- `start_task`/`complete_task` for `001-upgrade-dotnet-to-net10` fail in this session with
  "plan.md exists but could not be parsed into tasks ... restore its internal LLM client" — an
  MCP workflow-engine infrastructure issue unrelated to plan.md formatting (confirmed by retrying
  after reformatting, and again after the migration was fully complete). Task execution was carried
  out manually, directly against the plan, with this file and assessment.md/plan.md kept as the
  record of work performed.

## Status: COMPLETE (executed manually due to MCP tooling limitations above)
- Migration to net10.0 / ASP.NET Core MVC complete for the single `ContosoUniversity` project.
- `dotnet build` (project and solution): **0 Warnings, 0 Errors**.
- `dotnet test`: no test projects exist in the repo — vacuously passes (generateNewUnitTests=false, as requested).
- Security: pinned transitive `System.Drawing.Common`/`System.Security.Cryptography.Pkcs` (pulled in
  indirectly by `MSMQ.Messaging` → `System.DirectoryServices`) to 10.0.13 to resolve NU1902/NU1903/NU1904
  vulnerability advisories reported by `dotnet restore`; restore is now clean of vulnerability warnings.
- Runtime smoke test performed in this sandbox using a temporary Dockerized SQL Server 2022 container
  (not committed/persisted): EF Core created the schema, all 7 controllers' Index/Create pages returned
  HTTP 200, a full Students/Create POST (with antiforgery token) persisted a row and was retrievable via
  search, static assets (`wwwroot/Content`, `wwwroot/Scripts`) served correctly, and the
  `/Notifications/GetNotifications` JSON endpoint responded correctly after MSMQ was gracefully disabled
  (see below). Test container and test appsettings were removed after validation.
- Known environment-inherent limitation (not a migration regression): `Services/NotificationService.cs`
  depends on `MSMQ.Messaging`, a Windows-only wrapper over MSMQ. The original .NET Framework 4.8 app had
  the same hard Windows/MSMQ dependency (and could never run on Linux at all). The service constructor
  now catches queue-initialization failures and disables notifications gracefully instead of crashing
  every request, so the app is resilient when MSMQ is absent (e.g., Linux/containers) — on Windows with
  MSMQ installed, behavior is unchanged from the original.

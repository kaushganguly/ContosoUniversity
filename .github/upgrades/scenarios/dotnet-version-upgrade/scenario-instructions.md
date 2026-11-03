# Scenario Instructions: dotnet-version-upgrade

## Goal
Upgrade ContosoUniversity from .NET Framework 4.8 (ASP.NET MVC 5 / System.Web) to .NET 10.0
(ASP.NET Core MVC), including:
- SDK-style project conversion
- Migration from ASP.NET MVC 5 (System.Web) to ASP.NET Core MVC
- NuGet dependency updates (Entity Framework -> EF Core, System.Data.SqlClient -> Microsoft.Data.SqlClient)
- Configuration migration from Web.config to appsettings.json
- Resolution of resulting API compatibility issues

## Parameters
- Target Framework: net10.0
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Input mode: solution

## Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user review/approval at any stage. Only stop if genuinely blocked.

### Technical Preferences
- Use latest stable / supported NuGet package versions compatible with net10.0 (no explicit versions requested by user).
- EF Core replaces Entity Framework 6 (Database First / Code First, whichever is in use) where feasible.
- Microsoft.Data.SqlClient replaces System.Data.SqlClient.
- Web.config settings (connection strings, appSettings) migrated to appsettings.json.

## Environment Notes
- Execution environment is Linux. The legacy ASP.NET MVC5 project requires
  `Microsoft.WebApplication.targets` (VS-only, Windows-only component) which is NOT available here —
  `get_dotnet_upgrade_options` fails to evaluate the legacy project for this reason. This confirms the
  project must be converted away from the legacy Web Application project system as part of the
  ASP.NET Core migration (new SDK-style web project has no such dependency).

## Strategy
**Selected**: All-at-Once (single project, single task — no phasing needed per Step 4 edge case)
**Rationale**: Solution contains exactly one project (ContosoUniversity.csproj), a legacy
ASP.NET MVC 5 (System.Web) web application. This is fundamentally a rewrite (System.Web →
ASP.NET Core), not an incremental TFM bump, so all changes are made atomically in one task.

### Execution Constraints
- Single atomic upgrade — convert project to SDK-style (Microsoft.NET.Sdk.Web) targeting net10.0,
  migrate all source at once; validate full solution build + tests after.
- Automated assessment tooling (`generate_dotnet_upgrade_assessment`,
  `convert_project_to_sdk_style`, `get_dotnet_upgrade_options`) cannot evaluate this project on
  this Linux CI host because the legacy csproj imports `Microsoft.WebApplication.targets`
  (Visual Studio/Windows-only, no NuGet equivalent). Assessment and SDK conversion were therefore
  performed manually via direct source inspection (see task.md for findings) rather than via
  those MCP tools.
- `System.Messaging` (MSMQ), used by `Services/NotificationService.cs`, has no cross-platform
  .NET (Core) equivalent — it is a Windows-only API not available in net10.0. Replaced with an
  in-process, thread-safe queue (`System.Collections.Concurrent.ConcurrentQueue<Notification>`)
  preserving the existing `NotificationService` public surface (`SendNotification`,
  `ReceiveNotification`, `MarkAsRead`, `Dispose`) so controllers/views require no behavior changes
  beyond the swapped transport. This is an API-compatibility resolution, not a scope change to
  Azure Service Bus (out of scope for this task).
- No test project exists in the repository; `passUnitTests=true` is satisfied vacuously
  (`dotnet test` finds zero test projects / exits successfully) unless a test project is added.

## Success Criteria
- passBuild = true (solution builds with `dotnet build`)
- passUnitTests = true (all unit tests pass with `dotnet test`)

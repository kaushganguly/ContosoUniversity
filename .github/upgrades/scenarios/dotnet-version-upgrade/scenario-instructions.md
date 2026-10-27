# Scenario: dotnet-version-upgrade

## Goal

Upgrade ContosoUniversity from .NET Framework 4.8 (ASP.NET MVC 5) to .NET 10.0 (ASP.NET Core MVC).

- Convert `ContosoUniversity.csproj` to SDK-style, targeting `net10.0`.
- Migrate from ASP.NET MVC 5 (System.Web, Global.asax, App_Start) to ASP.NET Core MVC.
- Update incompatible NuGet packages (MVC/WebPages/Razor/Optimization -> ASP.NET Core equivalents,
  EF6 -> Microsoft.EntityFrameworkCore).
- Migrate Web.config settings to modern configuration (appsettings.json / Program.cs).
- Resolve API compatibility issues across controllers, views, models, services.

## Success Criteria

- [ ] passBuild=true — solution builds with 0 errors/warnings
- [ ] generateNewUnitTests=false — do not add new test projects/tests
- [ ] passUnitTests=true — existing unit tests (if any) pass
- [ ] securityComplianceCheck=true — no known vulnerable packages

## Preferences

### Flow Mode

**Automatic** — do not pause for user review at any stage (assessment, planning, breakdown,
or between tasks). Only pause if genuinely blocked (missing info, unresolved ambiguous decision
with major consequences). Print artifact paths inline and keep moving.

### Source Control

- Git repo: yes
- Working branch: created before `initialize_scenario` (see git log for branch name)
- Commit strategy: commit at logical checkpoints during execution

### Technical Preferences

- Target framework: net10.0 (GA, LTS)
- Project style: SDK-style csproj
- Web stack target: ASP.NET Core MVC (Controllers + Views, Kestrel, `Program.cs` minimal hosting)
- ORM target: Microsoft.EntityFrameworkCore (latest stable compatible with net10.0)
- No new unit tests should be generated per success criteria.

## Upgrade Options

| Option | Selected | Rationale |
|---|---|---|
| Upgrade Strategy | All-at-Once (single project, in-place rewrite) | Only one project in the solution; user explicitly requested migrating the existing project from ASP.NET MVC 5 to ASP.NET Core MVC in place (not side-by-side) |
| Package Management | SDK-style / PackageReference | Required for net10.0; `convert_project_to_sdk_style` tool cannot load this legacy Web Application project on Linux (missing `Microsoft.WebApplication.targets`, a Visual-Studio-on-Windows-only component) — csproj will be rewritten to SDK-style by hand |
| Test Coverage | Skip | Success criteria explicitly sets `generateNewUnitTests=false`; no pre-existing test project in the solution |

## Decisions

- **Assessment tooling blocked**: `generate_dotnet_upgrade_assessment` / `get_dotnet_upgrade_options`
  fail to load `ContosoUniversity.csproj` because the legacy Web Application project type requires
  `Microsoft.WebApplication.targets`, shipped only with Visual Studio on Windows — unavailable on this
  Linux agent. Proceeded with a manual assessment (direct source review) documented in `assessment.md`.
- **MSMQ / System.Messaging replacement**: `System.Messaging` (MSMQ) has no supported, cross-platform
  equivalent in .NET Core/.NET 10 (the Windows-only MSMQ API cannot run on Linux CI or Linux prod).
  Replaced `NotificationService`'s MSMQ-backed queue with an in-process thread-safe queue
  (`ConcurrentQueue<Notification>`) wrapped in a singleton service, preserving the existing public
  API surface (`SendNotification`, `ReceiveNotification`, `MarkAsRead`, `Dispose`) and behavior
  (FIFO queue of pending notifications polled by the Notifications dashboard).

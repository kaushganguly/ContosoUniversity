# Scenario Instructions — dotnet-version-upgrade

## Scope
Upgrade ContosoUniversity ASP.NET MVC 5 project from .NET Framework 4.8 to .NET 10.0.
- SDK-style project file conversion
- Migration from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC
- NuGet dependency updates (including Entity Framework Core)
- Configuration migration from Web.config to ASP.NET Core configuration system
- API compatibility fixes

## Target Framework
net10.0

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user input/review at any stage. Surface assessment/plan/progress inline and keep going. Only stop on hard blockers.
- generateNewUnitTests: false (do not generate new unit tests)
- Success criteria: passBuild=true, passUnitTests=true (existing tests), securityComplianceCheck=true

### Technical Preferences
- No explicit package version preferences given — use latest supported/stable versions per assessment tooling.

## Source Control
- Git repo. Working branch: `upgrade/dotnet10-aspnetcore` created from `main` (clean working tree) before `initialize_scenario`.

## Upgrade Options

### Strategy
- Upgrade Strategy: **All-at-Once** — single project (1 total), no dependency graph to manage.

### Project Structure
- Project Approach: **In-place rewrite** — small web project (7 controllers, ~3.5k LOC), low complexity (no auth, no session, no custom HttpModules/Handlers, conventional routing only), acceptable downtime assumed (sample/dev app, no live-traffic constraint stated).

### Compatibility
- Unsupported Packages: **Resolve Inline** — small number of packages without a direct replacement (MVC5/System.Web-only packages are dropped as part of the architecture change; EF Core/SqlClient have direct newer-version replacements).
- Unsupported API Handling: **Fix Inline** — in-place rewrite of a small app; no large batch of complex API changes expected.
- System.Web Adapters: **Direct Migration to ASP.NET Core APIs** — small project, in-place approach, no `HttpContext.Current` usage found.
- Windows Native APIs option: not applicable via generic trigger list; MSMQ (`System.Messaging`) usage will be handled via the dedicated `migrating-to-msmq-messaging` skill (migrate to `MSMQ.Messaging` package, Windows-only, .NET-compatible).

### Modernization
- Assembly Binding Redirects: **Remove Binding Redirects** — standard VS-generated redirects, no real version conflicts expected after SDK-style conversion.
- Nullable Reference Types: **Leave Disabled** — not explicitly requested by user; keep scope focused on the framework/stack migration.

### Reliability
- Test Coverage: **Skip** — user explicitly requested `generateNewUnitTests=false`.

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project (1 total) — .NET Framework migration override rule fixes strategy to All-at-Once with no dependency graph to manage.

### Execution Constraints
- Single bounded pass: update project file, packages, code; then build and fix all compilation errors in one pass (not iterative drip-fixing).
- In-place rewrite — no side-by-side scaffold/migrate split, no YARP proxy, no old project retained.
- No authentication/session/custom HttpModules/Handlers present — skip those satellite migrations.
- MSMQ (`System.Messaging`) usage in `NotificationService` migrates to `MSMQ.Messaging` package (Windows-only but .NET-compatible) — direct API swap, not an architectural change.
- No existing test project in solution — `passUnitTests=true` success criterion is satisfied by there being no test regressions (no test project to run); do not generate new tests.

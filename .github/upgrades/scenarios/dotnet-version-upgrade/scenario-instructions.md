# Scenario Instructions — dotnet-version-upgrade

## Scope
Upgrade ContosoUniversity from .NET Framework 4.8 (ASP.NET MVC 5 / System.Web) to .NET 10.0, including:
- SDK-style project file conversion
- Migration from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC
- NuGet dependency updates, migrating from packages.config to PackageReference
- API compatibility fixes

Target Framework: net10.0

## Success Criteria
- passBuild=true
- generateNewUnitTests=false
- passUnitTests=true
- securityComplianceCheck=true

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user confirmation at any stage. Only pause if genuinely blocked (missing info, ambiguous destructive decision).

### Source Control
- Git repo detected, working tree was clean on `main`.
- Created and switched to working branch `upgrade/net10-dotnet-version-upgrade` before `initialize_scenario`.

## Decisions
- Target framework confirmed as net10.0 directly from user request (no pause needed — all required parameters were already provided).

## Upgrade Options

| Category | Option | Selected | Why |
|---|---|---|---|
| Strategy | Upgrade Strategy | **All-at-Once** | Single project in solution — no dependency graph to manage |
| Project Structure | Project Approach (Web) | **In-place rewrite** | Small web project (6 controllers, ~1,890 LOC), no continuous-deployment constraint stated, low complexity outside the MSMQ risk item |
| Project Structure | Package Management (CPM) | N/A — not applicable | Single-project solution; CPM overhead not justified |
| Compatibility | System.Web Adapters | **Direct Migration to ASP.NET Core APIs** | In-place approach confirmed; zero `HttpContext.Current` usages found; small project |
| Compatibility | Windows Native APIs | **No Compatibility Pack** | Isolated usage (1 file: `Services/NotificationService.cs` using `System.Messaging`/MSMQ); clear cross-platform alternative (in-memory `System.Threading.Channels`-based queue); app should be container/Linux-capable |
| Compatibility | Unsupported Packages | **Resolve Inline** (handled as part of framework migration) | MVC5/WebPages/Optimization/Antlr/WebGrease packages are removed outright as part of the System.Web → ASP.NET Core rewrite, not individually replaced |
| Modernization | Entity Framework | N/A — not applicable | Already on EF Core 3.1.32, not EF6 |
| Modernization | Configuration Migration | **Auto-migrate** (trivial case, proceeds automatically) | Only standard `appSettings`/`connectionStrings` in Web.config |
| Modernization | Assembly Binding Redirects | **Remove** | Standard NuGet-generated redirects, no evidence of real version conflicts |
| Modernization | Dependency Injection | N/A — not applicable | No third-party IoC container in use |
| Modernization | Logging Framework | N/A — not applicable | No third-party logging framework in use |
| Modernization | Nullable Reference Types | **Leave Disabled** | Not explicitly requested by user; avoids unrelated scope creep during the framework migration |
| Reliability | Test Coverage | **Skip** | `generateNewUnitTests=false` explicitly required by task success criteria |

Automatic mode: options resolved from assessment/project signals and proceeded without pausing (all required parameters were already determinable; no destructive ambiguous decision required user input).

## Execution Constraints
- Strategy: All-at-Once, single project, single pass — no tiering.
- SDK-style conversion and TFM/framework upgrade are merged into one task (Adaptation Rule for 1-2 project solutions), but may still be broken into execution-time subtasks.
- Controllers must each be migrated as their own subtask (6 controllers > 5 → MUST per `web-controller-migration-units` hint). Order: simplest first (Home), auth-dependent last (none detected — no auth in this app).
- MSMQ/`System.Messaging` replacement (`system-messaging-replacement` hint, MUST) is isolated as its own subtask. Decision: replace with an in-process `System.Threading.Channels`-based queue (no external broker — app has no durability requirement stated, and Windows Native APIs option selected "No Compatibility Pack").
- Static asset bundling (`web-bundling-and-static-assets` hint) is isolated as its own subtask: move Content/Scripts to `wwwroot`, drop `System.Web.Optimization`/`WebGrease`/`Antlr`.
- Configuration migration (Web.config → appsettings.json) folds into the main task (trivial case — standard appSettings/connectionStrings only).
- No DI container migration needed (no third-party container in use).
- No auth migration needed (no FormsAuthentication/Identity/OWIN detected in reviewed files).
- No EF6→EF Core migration needed (already on EF Core 3.1.32) — only package version bump.
- Test Baseline: not enabled (`generateNewUnitTests=false`; no existing test projects).



# Scenario Instructions — dotnet-version-upgrade

## Scope
- Repo root: /home/runner/work/ContosoUniversity/ContosoUniversity
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Target framework: net10.0
- Source: .NET Framework 4.8, legacy ASP.NET MVC (System.Web-based), packages.config

## Required Work (from user task)
- Convert project to SDK-style
- Migrate packages.config → PackageReference
- Update NuGet dependencies to net10.0-compatible versions
- Migrate ASP.NET MVC (System.Web) code/config to ASP.NET Core equivalents
- Pass build
- Pass unit tests (do not generate new tests)
- Security compliance check

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user review/approval at any stage. Only pause if genuinely blocked (missing info, ambiguous decision with major consequences).
- No confirmation prompts; proceed end-to-end.

### Technical Preferences
- Target framework: net10.0 (explicitly requested by user)
- Project format: SDK-style (explicitly requested)
- Package management: PackageReference (explicitly requested)

## Upgrade Options

- Strategy: **All-at-Once** — single project in solution; simplified plan, no phasing needed.
- Project Structure > Project Approach:
  - Web Projects: **In-place rewrite** — single ASP.NET MVC web project, 6 controllers (≤10), low complexity assessment (🟢 Low), user explicitly requested full migration to ASP.NET Core (not incremental/side-by-side).
  - Class Libraries: N/A (single project, no separate class libraries)
  - System.Web Libraries: N/A
- Compatibility > Unsupported Packages: **Resolve Inline** — 2 packages without framework-included replacement (Antlr → Antlr4, Microsoft.AspNet.Web.Optimization → removed/replaced with static asset references); small count, resolved within the same task.
- Compatibility > System.Web Adapters: **Direct Migration to ASP.NET Core APIs** — small web project, in-place approach confirmed, no widespread `HttpContext.Current` usage expected; full one-pass migration aligns with user's explicit request.
- Reliability > Test Coverage: **Skip** — user's success criteria explicitly set `generateNewUnitTests: false`.
- Modernization > Nullable Reference Types: **Leave Disabled** — not explicitly requested by user; avoids extra noise during migration (can be enabled later as a separate effort).

Not applicable (and not evaluated further): Package Management/CPM (single project), Windows Native APIs (no P/Invoke signals), Cross-App Cookie Authentication (no cookie auth — app is "NoAuth" per connection string name, no `<authentication>` element), Configuration Migration (simple config, 5 appSettings keys, no custom sections), Logging Framework (no third-party logging package), Dependency Injection (no third-party DI container), Assembly Binding Redirects (handled as part of SDK-style conversion; manual redirects will be removed per assessment), Entity Framework (already on EF Core 3.1, not EF6).

## Strategy
**Selected**: All-At-Once (single project — per .NET Framework migration override, single-project
solutions always use All-at-Once)
**Rationale**: 1 project, net48 → net10.0, low complexity assessment, no dependency graph to order.

### Execution Constraints
- Single atomic project — no tiering/phasing; SDK-style conversion and TFM/ASP.NET Core migration are
  still kept as **separate tasks** (never merged) per .NET Framework migration planning rules.
- Validate full build after SDK-style conversion (still on net48) before starting the net10.0/ASP.NET
  Core migration task.
- Validate full solution build (0 errors, 0 warnings) after the net10.0/ASP.NET Core migration task.
- In-place rewrite for the web project — no side-by-side scaffold/migrate tasks, no
  `Microsoft.AspNetCore.SystemWebAdapters` compatibility shims; migrate System.Web usage directly to
  ASP.NET Core APIs.
- Resolve the 2 incompatible packages (Antlr, Microsoft.AspNet.Web.Optimization) inline within the
  migration task — no deferred stub/follow-up tasks.
- No test-generation stage (Test Coverage = Skip); run existing tests after migration per success
  criteria (`passUnitTests: true`).
- Commit Strategy: **After Each Task** (safe default; each task validates independently).

## Decisions
- Working branch `upgrade/dotnet10` created from `main` before scenario initialization (git repo, clean tree).
- Environment note: Linux CI container; legacy MSBuild `Microsoft.WebApplication.targets` is not present (VS-only import), so some legacy-project MSBuild evaluations may emit import warnings. This is expected given the project is being migrated away from the legacy web application project system entirely (to ASP.NET Core SDK-style), so it is not a blocker for this scenario.

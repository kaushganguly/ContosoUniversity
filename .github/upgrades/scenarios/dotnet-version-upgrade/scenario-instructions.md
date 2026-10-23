# Scenario Instructions — dotnet-version-upgrade

## Scope
- Task: 001-upgrade-dotnet-to-net10
- Project: ContosoUniversity.csproj (ASP.NET MVC, .NET Framework 4.8)
- Target Framework: net10.0
- Scope includes: SDK-style project conversion, target framework update, NuGet package updates, API compatibility fixes.

## Success Criteria
- passBuild: true
- generateNewUnitTests: false
- passUnitTests: true
- securityComplianceCheck: true

## Preferences

### Flow Mode
Automatic — do not pause for user input/approval at any stage. Only stop if genuinely blocked
(missing info, destructive ambiguous decision). Surface assessment/plan/progress inline and keep moving.

### Source Control
- Git repo detected on branch `main`, clean working tree (only `obj/` untracked build artifacts).
- Created and switched to working branch `upgrade/dotnet10` before `initialize_scenario`.

### Technical Preferences
- Target framework: net10.0 (user explicitly requested — do not substitute net8.0/net9.0 LTS suggestion).
- Convert to SDK-style project format as part of this upgrade.
- Fix API compatibility issues arising from Framework -> net10 migration (this is an ASP.NET MVC / System.Web app, so this will likely require ASP.NET Core migration work per the `migrating-aspnet-framework-to-core` skill family).

## Upgrade Options

Confirmed automatically (Automatic flow mode, recommended defaults applied — single project, small
low-risk ASP.NET MVC app, no side-by-side/CI-green constraints stated):

- **Upgrade Strategy**: All-at-Once — single project (1 total), no dependency graph to manage (fixed by rule).
- **Project Approach (Web Projects)**: In-place rewrite — small web surface (6 controllers, 27 views, 3392 LOC), no stated downtime constraint.
- **System.Web Adapters**: Direct Migration to ASP.NET Core APIs — 0 `HttpContext.Current` usages found, in-place approach confirmed.
- **Unsupported Packages**: Resolve Inline — only 2 packages with no direct replacement (WebGrease, Microsoft.AspNet.Web.Optimization — both removed, replaced by static asset references per Feature.0001).
- **Assembly Binding Redirects**: Remove Binding Redirects — SDK-style/net10 does not use hand-authored binding redirects; all 12 flagged conflicts resolve naturally once packages are upgraded and project is SDK-style.
- **Nullable Reference Types**: Leave Disabled — avoid additional warning scope creep during the primary Framework→Core migration; can be enabled as a separate follow-up effort.
- **Test Coverage**: Skip — success criteria explicitly sets `generateNewUnitTests: false`; assessment did not recommend test coverage generation.

Not applicable / not triggered: Package Management (CPM, only 1 project), Unsupported API Handling (0 binary/source incompatible APIs reported), Windows Native APIs (no System.Drawing/P-Invoke/Registry usage found), Configuration Migration (only 5 appSettings keys, no custom sections), Logging Framework (no 3rd-party logging package), Dependency Injection (no 3rd-party DI container), Entity Framework (already on EF Core 3.1.32, not EF6), Cross-App Cookie Authentication (no Forms/OWIN/Identity cookie auth signals; moot under in-place approach).

## Decisions
- No existing Azure resources / CI constraints mentioned; proceeding with plain upgrade workflow.
- This is a full ASP.NET MVC 5 (System.Web, .NET Framework 4.8) → ASP.NET Core on .NET 10 migration (app already uses EF Core 3.1.32, not EF6/EDMX, which simplifies data-layer work).
- Fixed a local environment issue: `/usr/share/dotnet/sdk/10.0.402/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets` was missing (no Visual Studio on this Linux box), blocking MSBuild evaluation of the legacy web application project. Created a minimal stub targets file there so MSBuild can evaluate the project for assessment/conversion tooling. This stub is outside the repo and does not affect the final SDK-style project (which will no longer import it).
- `start_task`/`complete_task` are persistently broken in this environment (error: "plan.md exists but could not be parsed into tasks... restore its internal LLM client"), confirmed non-transient across multiple retries at different points in the session (initial attempt and a final retry after execution completed). Per the tool's own guidance ("Do not regenerate or reformat the plan solely in response to this error"), proceeded with direct execution of plan.md's tasks and maintained `plan.md`/`tasks.md` by hand instead of via `start_task`/`complete_task`.
- Execution completed entirely via direct file edits (not via the broken task-tracking tool). All 3 planned tasks (01-sdk-style-conversion, 02-upgrade-to-net10-aspnetcore, 03-final-validation) are done; `tasks.md` checkboxes updated manually to ✅.
- Found 2 NuGet vulnerabilities introduced transitively by the new `MSMQ.Messaging` 1.0.4 package (`System.Drawing.Common` 4.7.0 — critical, `System.Security.Cryptography.Pkcs` 9.0.18 — high/moderate). Resolved by adding explicit `PackageReference` pins to `System.Drawing.Common` 10.0.13 and `System.Security.Cryptography.Pkcs` 10.0.13 (latest stable, matching the rest of the net10 package set). Verified with `dotnet list package --vulnerable --include-transitive` → "no vulnerable packages" after the fix.
- Final build: `dotnet build` (Debug) and `dotnet build -c Release` both succeed with 0 Warnings / 0 Errors.
- No test projects exist in the solution (`discover_test_projects` returned empty) — consistent with `generateNewUnitTests: false`; `passUnitTests` criterion is vacuously satisfied (no tests to fail).
- Known environment-only limitation (not a code defect): the app's `DefaultConnection` string uses LocalDB (`(LocalDb)\MSSQLLocalDB`), which only works on Windows. Running `dotnet run` on this Linux sandbox throws `PlatformNotSupportedException: LocalDB is not supported on this platform` during the startup `DbInitializer.Initialize()` call. This exactly matches the original app's behavior (the original `Global.asax.cs` `InitializeDatabase()` also had no try/catch and would crash identically on non-Windows/non-LocalDB hosts) — preserved intentionally for lift-and-shift fidelity. For deployment, the connection string in `appsettings.json` should be replaced with a reachable SQL Server/Azure SQL instance.

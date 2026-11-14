# Scenario Instructions: dotnet-version-upgrade

## Scenario Parameters

- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Project(s): ContosoUniversity.csproj (ASP.NET MVC Web Application, legacy project format)
- Current Target Framework: net48 (.NET Framework 4.8)
- Target Framework: net10.0
- Input Mode: solution

## Preferences

### Flow Mode
Automatic — do not pause for user review at any stage (assessment, planning, breakdown, or
execution). Only pause if genuinely blocked (missing info, ambiguous decision with major
consequences, unrecoverable error). Print artifact paths inline and keep moving.

### Source Control
- Git repo detected, working tree was clean on `main`.
- Created working branch: `upgrade/dotnet10-net10`
- Commit strategy: commit at logical checkpoints (not required to pause for review)

### Execution Style
- Accept all defaults; no user confirmation checkpoints.
- Fix all build warnings in modified projects.
- Must pass build and all unit tests (success criteria: passBuild=true, passUnitTests=true).

## Decisions

- Target framework confirmed as net10.0 per explicit user request (TaskId
  001-upgrade-dotnet-to-net10).
- SDK-style conversion required as part of this upgrade (explicit user requirement).
- Environment note: This Linux build agent's dotnet SDK (11.0.100) resolves
  `$(VSToolsPath)` to a non-existent path, causing
  `Microsoft.WebApplication.targets` import failures that block ALL MSBuild-based
  MCP tool analysis of the legacy ASP.NET MVC web application project. Worked
  around by creating a minimal stub targets file at
  `/usr/share/dotnet/sdk/11.0.100/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`
  (imports `Microsoft.CSharp.targets`, declares harmless no-op `_WPPCopyWebApplication`/
  `MvcBuildViews` targets) so the legacy project evaluates correctly for
  assessment/conversion tools. This stub will no longer matter after SDK-style
  conversion (SDK-style projects do not import this file), but keep it in place
  machine-wide in case any tool re-evaluates the legacy format during execution.
- Discovered: `Services/NotificationService.cs` uses `System.Messaging` (MSMQ),
  not available as a BCL namespace on .NET 10. No automated test project exists
  in the solution (single-project solution, confirmed via `.sln` inspection), so
  no test currently exercises this code path — build success is the binding
  constraint, not test behavior. Resolution: this is a **known package
  replacement** (per `migrating-to-msmq-messaging` skill) — swap
  `System.Messaging` for the `MSMQ.Messaging` NuGet package (near drop-in API,
  same type names under a new namespace), move queue configuration from
  `web.config`/`ConfigurationManager` to `appsettings.json`/`IOptions`. Applied
  automatically as a mechanical package swap, not treated as a Windows
  Compatibility Pack decision.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects — only project in solution)

### Compatibility
- Unsupported Packages: Resolve Inline (3 packages resolved via known replacements: Antlr → Antlr4 4.6.6; Microsoft.AspNet.Web.Optimization → replace bundling with static tags/content references; System.Messaging → MSMQ.Messaging package, per migrating-to-msmq-messaging skill)
- Unsupported API Handling: Fix Inline (System.Web.Mvc/System.Web.* surface removed entirely on .NET 10 — migrate to ASP.NET Core MVC)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small project, ≤10 controllers, 0 `HttpContext.Current` usages found, in-place approach confirmed)

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects (standard NuGet-generated redirects, SDK-style auto-manages assembly resolution)
- Nullable Reference Types: Enable Nullable Reference Types (small codebase, 3392 LOC, 1 project, low-complexity assessment)

Not applicable / skipped (no signal): Package Management/CPM (single project),
Configuration Migration (trivial web.config — 5 appSettings keys, no custom
sections/transforms/encryption), Logging Framework (no 3rd-party logging
library), Dependency Injection (no 3rd-party DI container), Entity Framework
option (already on EF Core, not EF6), Cross-App Cookie Authentication (app uses
Windows/IIS authentication per docs, not Forms/cookie auth), Test Coverage
(assessment made no test-coverage recommendation).

## Strategy
**Selected**: All-at-Once
**Rationale**: Single-project solution (1 project) — no dependency graph to manage.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion (task 01) completes and validates
  (builds on net48) before the TFM/ASP.NET Core migration (task 02) starts
- Task 02 executes the `migrating-aspnet-framework-to-core` skill's steps
  sequentially in **in-place mode** (no task boundaries between steps — project
  file/SDK → entry point/host → configuration → DI → controllers → middleware →
  views/static assets → cleanup/verification)
- No side-by-side scaffold/migrate split, no YARP proxy, no old-project
  retention — this is a direct in-place rewrite; nothing to delete afterward
- Load `migrating-to-msmq-messaging` satellite for the `System.Messaging` →
  `MSMQ.Messaging` package swap in `Services/NotificationService.cs`
- Load `migrating-mvc-routing`, `migrating-mvc-controllers`,
  `migrating-mvc-model-binding`, `migrating-mvc-validation` satellites as
  needed during the controllers phase (conventional routing via
  `RouteConfig.cs`, standard MVC controllers, DataAnnotations validation —
  no WebAPI/OData, no custom model binders detected so far, confirm during
  baseline capture)
- Load `migrating-mvc-razor-views` for the views/static-assets phase (bundling
  removal, `Content/`/`Scripts/` → `wwwroot/`)
- No authentication/authorization migration needed — no `FormsAuthentication`,
  Membership provider, OWIN auth, or `web.config` `<authorization>` rules found;
  app runs unauthenticated (`BaseController` hardcodes `userName = "System"`)
- No automated test project exists in the solution — "all tests pass" success
  criterion is satisfied vacuously; validate instead via solution build (0
  errors, 0 warnings) and application startup
- Fix all build warnings in the project, including new nullable-reference
  warnings introduced by enabling `<Nullable>enable</Nullable>`
- Validate full solution build after the upgrade task completes

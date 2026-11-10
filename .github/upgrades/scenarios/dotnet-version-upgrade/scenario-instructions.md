# Scenario Instructions — dotnet-version-upgrade

## Goal

Upgrade ContosoUniversity from .NET Framework 4.8 to .NET 10.0, including:
- SDK-style project file conversion
- Target framework update to net10.0
- Migration from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC
- NuGet package modernization (packages.config → PackageReference, updated versions)
- Resolution of resulting API compatibility issues

## Success Criteria

- passBuild = true
- generateNewUnitTests = false
- passUnitTests = true
- securityComplianceCheck = true

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for user confirmation at any stage. Only stop if genuinely blocked.
- Fully autonomous execution requested; accept all tool defaults.

### Technical Preferences
- Target framework: net10.0 (LTS)

## Decisions

- Pre-initialization confirmation skipped: user's initial request already specified target
  framework (net10.0) and full scope (SDK-style conversion + ASP.NET Core MVC migration +
  NuGet modernization), and explicitly requested fully autonomous (Automatic) execution with
  no pauses.
- Source control: working branch `upgrade/dotnet10-net-core-mvc` created from `main` before
  `initialize_scenario` was called (repo was clean aside from an untracked `obj/` build
  artifact directory, which was removed).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-At-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects: In-place rewrite — single, small web project, ≤10 controllers (7), Low complexity per assessment, no continuous-deployment/coexistence requirement stated; user explicitly requested direct MVC5→ASP.NET Core MVC conversion)

### Compatibility
- Unsupported Packages: Resolve Inline (2 incompatible packages — Antlr→Antlr4 and Microsoft.AspNet.Web.Optimization→static asset links — both have known replacements identified by the assessment)
- Unsupported API Handling: Not applicable (0 binary/source incompatible APIs reported)
- Windows Native APIs: No Compatibility Pack (single isolated usage: `Services/NotificationService.cs` uses `System.Messaging`/MSMQ via a `System.Messaging` framework reference; Microsoft.Windows.Compatibility does not include `System.Messaging`, so the compat pack would not help here regardless. Resolved instead via the `migrating-to-msmq-messaging` skill: replace with the `MSMQ.Messaging` NuGet package, same API surface, different namespace)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small web project, In-place approach confirmed, no widespread `HttpContext.Current` usage)

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects (12 redirects, all standard NuGet/VS-auto-generated patterns tied to packages being upgraded or removed; no hand-authored entries; redirects become moot once the project is SDK-style)
- Nullable Reference Types: Leave Disabled (small/low-complexity codebase, but no explicit team request to enable nullable from day one — enable separately as a later, distinct effort)

### Reliability
- Test Coverage: Skip (user-specified success criteria: generateNewUnitTests=false)

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project (`ContosoUniversity.csproj`) currently on .NET Framework 4.8 — per the .NET Framework migration planning rule, a single-project Framework solution always uses All-At-Once (no dependency graph to tier).

### Execution Constraints
- Single atomic upgrade — SDK-style conversion is a separate task from the TFM/ASP.NET Core migration task (never merged), but both happen within one project, one pass
- Validate full solution build (and existing tests) after the TFM/ASP.NET Core migration task, before completing it
- No tier ordering, no phased rollout, no side-by-side scaffolding — In-place rewrite means the Framework MVC5 project is directly replaced by the ASP.NET Core MVC project files
- MSMQ (`System.Messaging`) usage in `Services/NotificationService.cs` must be migrated to `MSMQ.Messaging` (NuGet) per the `migrating-to-msmq-messaging` skill — queue config moves from `web.config`/`ConfigurationManager` to `appsettings.json`/Options pattern
- Security vulnerability fix is mandatory and included by default: `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1

## Environment Notes

- This Linux build environment's .NET SDK installs define `$(VSToolsPath)` but do not ship
  `Microsoft.WebApplication.targets`, which the legacy (non-SDK-style) ASP.NET MVC csproj
  imports. This breaks MSBuild evaluation of the legacy project entirely (even for read-only
  tooling) until the project is converted to SDK-style.
- Workaround applied: extracted `tools/VSToolsPath/WebApplications/Microsoft.WebApplication.targets`
  (and siblings) from the `MSBuild.Microsoft.VisualStudio.Web.targets` NuGet package (v14.0.0.3)
  and copied them into
  `/usr/share/dotnet/sdk/<version>/Microsoft/VisualStudio/v18.0/WebApplications/` for every
  installed SDK version, so MSBuild can evaluate the legacy project. This is a machine-local,
  non-repo workaround (not committed) — required only until the project is converted to
  SDK-style project format (which removes the `Microsoft.WebApplication.targets` import).

## Execution Log / Final Status

### MCP Task Tracking Limitation
- `AppModUpgrade-start_task` failed on every attempt (for `01-sdk-style-conversion`,
  re-checked again after Task 02 completion) with: "plan.md exists but could not be parsed
  into tasks" — a backend plan-parser error independent of plan.md's actual content/format
  (plan.md was authored per the `plan-generation` skill template and never modified in
  response to this error, per the tool's own guidance).
- Workaround: executed all tasks directly (file edits, builds, commits) using `plan.md`/
  `tasks.md` as the authoritative source of truth, and updated `tasks.md` manually after
  each task completed since `complete_task` could not be reached without a successful
  `start_task` call first.

### Task 01 — SDK-style conversion (net48): ✅ Done — commit `669552b`
### Task 02 — net10.0 + ASP.NET Core MVC migration: ✅ Done — commit `34a4187`
- `dotnet build` succeeds solution-wide: 0 Warning(s), 0 Error(s)
- `dotnet publish -c Release` succeeds cleanly
- Deviation from plan.md: `Antlr` was removed outright rather than replaced with `Antlr4`
  (confirmed via repo-wide grep that nothing consumes it — it was dead/unused scaffolding,
  same for `WebGrease` and `Microsoft.Identity.Client`)
- Discovered ASP.NET Core ships a built-in `Html.ActionLink` (`HtmlHelperLinkExtensions`)
  with full signature compatibility with the old System.Web.Mvc API — no shim or view
  changes were needed for ActionLink call sites (a custom shim was initially written, then
  removed after it caused CS0121 ambiguous-call errors against the native method)

### Task 03 — Security & package compliance validation: ✅ Done
- `dotnet list package --vulnerable --include-transitive` → no vulnerable packages
- `dotnet list package --deprecated --include-transitive` → no deprecated packages
- `dotnet list package --outdated` → no updates available (all packages current)
- Pinned `System.Drawing.Common` and `System.Security.Cryptography.Pkcs` to `10.0.14` to
  override vulnerable transitive versions pulled in by `MSMQ.Messaging` →
  `System.DirectoryServices` (this is what eliminated the NU1902/NU1903/NU1904 build warnings)
- No remaining `System.Web`/`System.Messaging` code references (one benign explanatory code
  comment mentions `System.Web.Mvc` JSON behavior for context, not a dependency)
- `Microsoft.Data.SqlClient` confirmed at `7.1.1` (previously-flagged NU1903 vulnerability resolved)

### Success Criteria Final Status
- passBuild=true — ✅ verified (`dotnet build`/`dotnet publish` both succeed, 0 errors/0 warnings)
- generateNewUnitTests=false — ✅ honored (no test projects created; none existed previously)
- passUnitTests=true — ✅ vacuously satisfied (no test projects exist in the repository, before
  or after migration)
- securityComplianceCheck=true — ✅ verified (no vulnerable/deprecated/outdated packages)

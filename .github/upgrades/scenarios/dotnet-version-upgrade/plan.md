# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

### Selected Strategy
**All-At-Once** — Single project (`ContosoUniversity.csproj`), all upgraded in one pass.
**Rationale**: 1 project total, currently .NET Framework 4.8. Per the .NET Framework
migration planning rule, a single-project Framework solution always uses All-At-Once —
there is no dependency graph to tier.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-At-Once | Single project, no dependency graph to manage |
| Project Approach (Web Projects) | In-place rewrite | Small project (7 controllers, ~2k LOC), Low complexity per assessment, no coexistence/continuous-deployment requirement; user explicitly requested direct MVC5→ASP.NET Core MVC conversion |
| Unsupported Packages | Resolve Inline | Only 2 incompatible packages, both with known replacements identified by the assessment |
| Windows Native APIs | No Compatibility Pack | Single isolated `System.Messaging` (MSMQ) usage; Microsoft.Windows.Compatibility does not cover `System.Messaging` anyway — resolved via dedicated MSMQ migration skill instead |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small web project, In-place approach, low `HttpContext.Current` usage |
| Assembly Binding Redirects | Remove Binding Redirects | Standard auto-generated redirects tied to packages being upgraded/removed; moot once SDK-style |
| Nullable Reference Types | Leave Disabled | No explicit team request to enable from day one; deferred as a later effort |
| Test Coverage | Skip | User-specified success criteria: generateNewUnitTests=false |

## Project

| Project | Current TFM | Target TFM | Format | Type |
|---------|-------------|------------|--------|------|
| ContosoUniversity.csproj | net48 | net10.0 | Legacy (packages.config) → SDK-style | ASP.NET MVC 5 web app (System.Web) |

## Assessment Highlights

- 45 NuGet packages: 19 already compatible, 24 need upgrade, 2 incompatible
  (`Antlr` → replace with `Antlr4`; `Microsoft.AspNet.Web.Optimization` → replace
  bundling with static `<link>`/`<script>` tags, per `Feature.0001`)
- Security vulnerability: `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (included by default)
- `Microsoft.EntityFrameworkCore*` 3.1.32 → 10.0.14 (already EF Core, not EF6 — no EDMX migration needed)
- 12 binding-redirect entries in `Web.config` (6 mandatory) — removed as part of SDK-style/TFM work
- `Global.asax.cs` application-initialization code must convert to ASP.NET Core startup (`Feature.1000`)
- `System.Web.Optimization` bundling in use (`Feature.0001`)
- `Services/NotificationService.cs` uses `System.Messaging` (MSMQ) — not flagged by the
  assessment tool (framework assembly reference, not a NuGet package), discovered during
  planning. Requires the `migrating-to-msmq-messaging` skill (`System.Messaging` →
  `MSMQ.Messaging` NuGet package, same API surface/different namespace; queue config
  moves from `web.config` to `appsettings.json` via the Options pattern)
- `Microsoft.Identity.Client` 4.21.1 is deprecated but appears unreferenced in source
  (no `using Microsoft.Identity` found) — verify during execution and remove if unused

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity to SDK-style project format

Convert `ContosoUniversity.csproj` from the legacy (non-SDK-style, `packages.config`)
project format to SDK-style, while **staying on `net48`** for this task. This is a
structural change only — no TFM change, no ASP.NET Core migration yet. Convert
`packages.config` to `PackageReference` as part of this conversion. The project currently
imports `Microsoft.WebApplication.targets` for the legacy web-application build; after
SDK-style conversion this import and the related `ProjectTypeGuids`/web-specific MSBuild
plumbing are no longer needed and should be removed since the project is moving off
`System.Web` entirely in the next task.

**Done when**: `ContosoUniversity.csproj` is SDK-style, references are `PackageReference`-based,
`packages.config` is removed, and the project still builds on `net48` with no new errors
introduced by the conversion itself.

### 02-aspnetcore-migration: Upgrade to .NET 10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

Upgrade `ContosoUniversity.csproj` target framework from `net48` to `net10.0` and migrate
the application from ASP.NET MVC 5 / `System.Web` to ASP.NET Core MVC (in-place rewrite —
no side-by-side host, no System.Web Adapters). This is the core task and covers:

- Replacing `Global.asax.cs` startup/application-lifecycle code with ASP.NET Core
  `Program.cs` hosting/middleware setup
- Converting `System.Web.Routing`/`RouteConfig.cs` routes to ASP.NET Core endpoint routing
- Replacing `System.Web.Optimization` bundling with static asset references (wwwroot,
  `<link>`/`<script>` tags), per assessment `Feature.0001`
- Migrating controllers, views, filters, model binding, and validation to their
  ASP.NET Core MVC equivalents
- Migrating `Microsoft.EntityFrameworkCore*` packages from 3.1.32 to 10.0.14 and updating
  `DbContext` configuration/registration to the ASP.NET Core DI/hosting model
  (`appsettings.json` + `IConfiguration`, replacing `ConfigurationManager`/`web.config`
  connection strings)
- Resolving the 2 incompatible packages inline: `Antlr` → `Antlr4`, remove
  `Microsoft.AspNet.Web.Optimization` (superseded by the bundling replacement above)
- Updating the remaining 24 packages flagged for upgrade in the assessment (notably
  `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 to resolve the reported security vulnerability,
  and `Newtonsoft.Json` → 13.0.4)
- Migrating `Services/NotificationService.cs` off `System.Messaging` using the
  `migrating-to-msmq-messaging` skill: replace with `MSMQ.Messaging`, move
  `NotificationQueuePath` from `Web.config`/`ConfigurationManager` to `appsettings.json`
  via the options pattern + DI
- Removing the now-obsolete assembly binding redirects from `Web.config`
  (`#skill:migrating-mvc-routing`, `#skill:migrating-mvc-http-pipeline`,
  `#skill:migrating-mvc-validation`, `#skill:migrating-mvc-model-binding` as applicable
  to the controllers/views actually touched)
- Checking whether `Microsoft.Identity.Client` is actually used anywhere in source;
  remove the deprecated package if it is dead weight

**Research starting points**: inventory all `Controllers/*.cs`, `Views/**/*.cshtml`,
`App_Start/*.cs`, `Global.asax.cs`, and `Web.config` sections before starting; confirm
no authentication/authorization is configured (none found in assessment — `AuthorizeAttribute`
usage is commented out in `App_Start/FilterConfig.cs`), so no auth-migration skill is
required.

**Done when**: the whole solution builds with 0 errors and 0 warnings on `net10.0`, all
existing automated tests pass, no `System.Web`/`System.Messaging` references remain, no
incompatible or vulnerable packages remain, and the app's existing functionality
(Students/Courses/Instructors/Departments CRUD, notifications) is preserved.

### 03-security-compliance-validation: Final security and package compliance check

Run a full dependency vulnerability/compliance pass across the upgraded project
(`dotnet list package --vulnerable --include-transitive`, plus a check that no
deprecated packages remain) to satisfy the `securityComplianceCheck` success
criterion. This is distinct from the build/test validation already covered in
task 02's Done-when criteria.

**Done when**: `dotnet list package --vulnerable --include-transitive` reports no
vulnerable packages, and no deprecated packages remain referenced in the project.

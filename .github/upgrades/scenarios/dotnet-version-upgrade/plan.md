# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

### Selected Strategy
**All-At-Once** — The solution has a single project (`ContosoUniversity.csproj`), so it is upgraded
in one atomic pass rather than phased/tiered.
**Rationale**: 1 project, 🟢 Low assessment difficulty, ~3,392 LOC, 7 controller files. No
dependency graph to manage.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project — no dependency graph to tier |
| Project Approach (Web) | In-place rewrite | Small web project (7 controllers, ≤10k LOC), low complexity, full ASP.NET Core migration explicitly requested |
| Unsupported Packages | Resolve Inline | Only 1 package without a direct replacement (Microsoft.AspNet.Web.Optimization), with a known resolution path (static asset tags) |
| Windows Native APIs | No Compatibility Pack | Isolated System.Messaging/MSMQ usage in one file with a clear cross-platform alternative; build target is cross-platform (Linux CI) |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small web project, in-place approach confirmed, low HttpContext.Current usage |
| Assembly Binding Redirects | Remove | Auto-generated redirects; .NET Core does not need them |
| Nullable Reference Types | Leave Disabled | Not requested; keep scope focused on the framework migration |
| Test Coverage | Skip | Success criteria specifies generateNewUnitTests=false; no existing test project |

## Projects

| Project | Current TFM | Target TFM | Type | SDK-Style |
|---------|------------|-----------|------|-----------|
| ContosoUniversity.csproj | net48 | net10.0 | ASP.NET MVC 5 Web Application (System.Web) → ASP.NET Core MVC | No → Yes |

## Tasks

### 01-prerequisites: Verify toolchain and prepare for upgrade

Confirm the .NET 10 SDK is installed and usable, capture a pre-upgrade baseline (current build
state, since the legacy project cannot be built/run on this Linux environment without Visual
Studio, so baseline is a source/structure snapshot rather than a green build), and record the
assessment's package/API findings that execution will act on (45 NuGet packages — 26 need
upgrade/replacement, 2 incompatible; 12 binding-redirect issues; MSMQ/System.Messaging usage;
`System.Web.Optimization` bundling in `App_Start/BundleConfig.cs`).

**Done when**: .NET 10 SDK confirmed available; assessment findings reviewed and understood;
no blocking unknowns remain before structural changes begin.

### 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert the project file from the legacy (non-SDK-style, `packages.config`) format to SDK-style,
on the **current** `net48` target framework (structural change only — no TFM change in this
task). This includes migrating `packages.config` entries to `PackageReference` items. This task
is deliberately kept separate from the TFM/framework upgrade task below so that structural
project-file failures are isolated from API-surface/compilation failures.

**Done when**: `ContosoUniversity.csproj` is SDK-style (`<Project Sdk="...">`), `packages.config`
is removed, all package references exist as `PackageReference` items, and the project still
targets `net48` at the end of this task.

### 03-upgrade-to-net10-aspnetcore: Migrate to .NET 10.0 and ASP.NET Core MVC

Upgrade the project's target framework to `net10.0` and migrate the application in-place from
ASP.NET MVC 5 (`System.Web`) to ASP.NET Core MVC. Scope:

- Replace `System.Web`-based hosting (`Global.asax`, `Application_Start`, `web.config`
  `<system.web>`/`<system.webServer>` pipeline) with ASP.NET Core's `Program.cs` minimal hosting
  model, middleware pipeline, and routing.
- Migrate controllers, views, filters, and model binding to ASP.NET Core MVC equivalents; replace
  `System.Web.Optimization` bundling (`App_Start/BundleConfig.cs`) with direct `<link>`/`<script>`
  tags or a modern bundler, per assessment Feature.0001.
- Upgrade Entity Framework Core from 3.1.32 to the version aligned with `net10.0`, and update
  `DbContext` configuration/registration to ASP.NET Core DI (`AddDbContext` in `Program.cs`)
  instead of `web.config` connection strings read via `ConfigurationManager`.
- Migrate configuration from `Web.config` (`<appSettings>`, `<connectionStrings>`) to
  `appsettings.json` and the ASP.NET Core configuration/options system.
- Resolve incompatible/upgraded NuGet packages per assessment (remove packages whose
  functionality is now part of the framework reference; replace `Antlr` → `Antlr4` if still
  needed after bundling removal; drop `Microsoft.AspNet.Web.Optimization` per the bundling
  replacement above; update `Microsoft.EntityFrameworkCore*`, `Microsoft.Extensions.*`,
  `Microsoft.Data.SqlClient`, `Newtonsoft.Json`, `Microsoft.Bcl.*` to `net10.0`-compatible
  versions).
- Remove hand-authored/auto-generated assembly binding redirects (no longer needed on .NET
  Core's assembly-loading model).
- Replace the `System.Messaging`/MSMQ-based `NotificationService` (Windows-only API, no .NET
  Core equivalent) with a cross-platform in-process queue implementation (e.g.
  `System.Threading.Channels`) that preserves the existing notification queueing semantics and
  public surface used by `NotificationsController` and `LoggingService`.
- Fix any remaining API-compatibility issues surfaced by the build (binary/source incompatible
  APIs, if any appear beyond what assessment currently reports as 0).

**Done when**: `ContosoUniversity.csproj` targets `net10.0`; the project builds with the
ASP.NET Core MVC stack (no `System.Web` references remain); EF Core is upgraded; configuration
reads from `appsettings.json`; the MSMQ dependency is replaced with a cross-platform
implementation; `dotnet build` succeeds with 0 errors and 0 warnings for the project.

### 04-final-validation: Build, test, and document remaining recommendations

Run a full build of the solution and fix any remaining compilation issues. Since there is no
existing test project, run and confirm application startup/manual smoke expectations are
documented (no automated tests to execute per `generateNewUnitTests=false`). Document any
deferred/non-blocking recommendations (e.g., further modernization of `Content/`/static asset
pipeline, adopting `Microsoft.Extensions.Logging` more broadly) for the user.

**Done when**: `dotnet build` succeeds for the whole solution with 0 errors and 0 warnings;
scenario-instructions.md and tasks.md reflect final state; summary of changes is ready to report.

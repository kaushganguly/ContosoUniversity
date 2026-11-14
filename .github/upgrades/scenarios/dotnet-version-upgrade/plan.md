# Upgrade Plan: ContosoUniversity → .NET 10.0

## Selected Strategy

**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 1 project in the solution, no dependency graph to manage.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single-project solution — no dependency graph to manage. |
| Project Approach (Web Projects) | In-place rewrite | Small web project (6 controllers, 3392 LOC), low-complexity assessment, no requirement to keep the old app live during migration. |
| Unsupported Packages | Resolve Inline | Only 3 packages lack direct compatibility (Antlr, Microsoft.AspNet.Web.Optimization, System.Messaging) — all have known replacements or removal paths, small enough to resolve in the same task. |
| Unsupported API Handling | Fix Inline | `System.Web.Mvc`/`System.Web.*` surface is removed entirely on modern .NET — migrating to ASP.NET Core MVC is mechanical, well-documented, and not deferrable (nothing else builds until it's done). |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach confirmed, 0 `HttpContext.Current` usages found — no need for compatibility shims. |
| Assembly Binding Redirects | Remove Binding Redirects | Standard NuGet-generated redirects; SDK-style projects auto-manage assembly resolution — redirects become unnecessary. |
| Nullable Reference Types | Enable Nullable Reference Types | Small codebase (3392 LOC, 1 project), low-complexity assessment — safe to adopt from day one. |

## Project List

| Project | Current TFM | Target TFM | Project Kind | SDK-style |
|---------|-------------|------------|--------------|-----------|
| ContosoUniversity.csproj | net48 | net10.0 | ASP.NET MVC web application (System.Web) | No → Yes |

## Tasks

### 01-sdk-style-conversion
**Convert ContosoUniversity.csproj to SDK-style format (on current TFM)**

Convert the legacy (`ToolsVersion="15.0"`) project file to SDK-style
(`Microsoft.NET.Sdk.Web`), on the current `net48` target framework — no TFM
change in this task. Migrate `packages.config` package references to
`<PackageReference>` items as part of the conversion. Remove legacy web-project
MSBuild imports (`Microsoft.WebApplication.targets`) and IIS Express /
`ProjectTypeGuids` scaffolding that SDK-style projects don't need.

This task stays on `net48` deliberately — structural project-format change and
target-framework change are different failure modes and must not be conflated.

**Done when**:
- `ContosoUniversity.csproj` is SDK-style, still targets `net48`
- `packages.config` removed; all packages referenced via `<PackageReference>`
- Project builds on `net48` with the SDK-style format (sanity check before TFM change)

### 02-upgrade-to-net10
**Upgrade ContosoUniversity to .NET 10.0, including migration from ASP.NET
Framework MVC (System.Web) to ASP.NET Core MVC**

Covers, in one pass (in-place mode — no task boundaries between steps, per the
`migrating-aspnet-framework-to-core` skill):
- Set `<TargetFramework>net10.0</TargetFramework>`, add
  `<Nullable>enable</Nullable>`
- Replace `Microsoft.AspNet.Mvc`/`Microsoft.AspNet.WebPages`/
  `Microsoft.AspNet.Razor`/`Microsoft.Web.Infrastructure`/framework-provided
  packages with their ASP.NET Core equivalents (built into the shared framework —
  no package reference needed)
- Replace `Microsoft.AspNet.Web.Optimization` bundling (`BundleConfig.cs`) with
  direct `<script>`/`<link>` static references; move `Content/`/`Scripts/` assets
  to `wwwroot/`; drop the now-unused `Antlr`/`WebGrease` transitive dependencies
- Replace `System.Messaging` (MSMQ) in `Services/NotificationService.cs` with
  the `MSMQ.Messaging` NuGet package (near drop-in — same type names, new
  namespace) per the `migrating-to-msmq-messaging` skill; move queue
  configuration from `web.config`/`ConfigurationManager` to
  `appsettings.json`/`IOptions<T>`
- Upgrade `Microsoft.Data.SqlClient` 2.1.4 → latest supported (security
  vulnerability fix) and `Microsoft.EntityFrameworkCore*` 3.1.32 → latest
  supported for net10.0; upgrade `Newtonsoft.Json`, `Microsoft.Bcl.*`,
  `System.*` compatibility packages per assessment recommendations
- Migrate `Global.asax.cs` startup logic (`Application_Start`, EF Core database
  initialization) to `Program.cs` minimal hosting model
- Migrate `Web.config` `<appSettings>`/`<connectionStrings>` to
  `appsettings.json`; replace `ConfigurationManager` usage with `IConfiguration`
- Register `SchoolContext` and application services (`NotificationService`,
  `LoggingService`) via the ASP.NET Core DI container in `Program.cs` — replace
  `SchoolContextFactory`-style manual construction where it only exists to work
  around the lack of DI
- Migrate all 6 controllers (`HomeController`, `StudentsController`,
  `CoursesController`, `InstructorsController`, `DepartmentsController`,
  `NotificationsController`, plus `BaseController`) from `System.Web.Mvc` to
  `Microsoft.AspNetCore.Mvc` — namespace swap, DI-based service access instead
  of field initializers, route/area registration migrated to endpoint routing
- Migrate all Razor views (`Views/**/*.cshtml`) — remove `@Scripts.Render`/
  `@Styles.Render`, verify Tag Helper compatibility, `_ViewStart.cshtml` /
  `_ViewImports.cshtml` setup
- Remove `RouteConfig.cs`, `FilterConfig.cs`, `BundleConfig.cs`,
  `Global.asax`/`Global.asax.cs`, and other `System.Web`-only scaffolding once
  their logic has been ported
- Restore dependencies, build the project, and fix all resulting compilation
  errors (single bounded pass, not an iterative retry loop)
- Fix all build warnings in the project (including new nullable-reference
  warnings)
- Run the solution's test suite (no automated test project currently exists in
  this solution — confirm that remains the case, or run it if one is
  introduced as part of this work) and verify the application starts

No dependent libraries or side-by-side scaffold/migrate split — this is the
only project in the solution and uses the in-place approach.

**Done when**:
- `ContosoUniversity.csproj` targets `net10.0`
- No `System.Web` / `System.Web.Mvc` / legacy ASP.NET Framework references remain
- All packages are compatible with `net10.0`; no known security vulnerabilities
  remain unaddressed
- Solution builds with 0 errors and 0 warnings
- Application starts under the ASP.NET Core hosting model
- Deferred recommendation: once the project is SDK-style and on a single TFM
  (true as of this task), Central Package Management can be adopted later
  without `VersionOverride` friction — not needed now (single project).

# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: Single project solution (ContosoUniversity.csproj), no dependency graph to manage. Per the .NET Framework migration override rules, a single-project solution always uses All-at-Once even when crossing the Framework → modern .NET boundary.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, no dependency graph |
| Project Approach (Web Projects) | In-place rewrite | ≤10 controllers (6), low complexity (assessment: Low difficulty, 0 API issues), no continuous-deployment constraint stated |
| Unsupported Packages | Resolve Inline | Only Microsoft.AspNet.Web.Optimization has no Core equivalent — small count, resolved within the migration task |
| Windows Native APIs | No Compatibility Pack | System.Messaging (MSMQ) usage is isolated to NotificationService.cs; Microsoft.Windows.Compatibility does not support MSMQ at all, so the pack would not help — migrate to MSMQ.Messaging package instead |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | In-place approach confirmed, small web project, low HttpContext.Current usage |
| Assembly Binding Redirects | Remove Binding Redirects | web.config (and its binding redirects) is fully replaced by SDK-style project + ASP.NET Core configuration |
| Nullable Reference Types | Enable Nullable Reference Types | Small codebase (3,392 LOC), single project, low complexity assessment |

## Project List

- **ContosoUniversity.csproj** — ASP.NET MVC 5 web application (System.Web), non-SDK-style, `packages.config`, EF Core 3.1.32 already in use, MSMQ-based notification service. Target: `net10.0`, SDK-style, ASP.NET Core MVC.

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert the non-SDK-style `ContosoUniversity.csproj` to SDK-style format while remaining on `net48` (structural change only, no TFM change in this task). This includes migrating `packages.config` to `PackageReference`. Assessment shows 45 NuGet packages currently referenced via `packages.config`/old-style references; several (e.g., `System.Buffers`, `System.Memory`, `NETStandard.Library`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`) are "functionality included with framework reference" and should be dropped rather than carried forward as explicit references once SDK-style/implicit framework references apply. Toolchain verification: confirm .NET 10 SDK is installed and `global.json` (if present) is compatible.

**Research starting points**: inspect `ContosoUniversity.csproj` for `<Import>` of `Microsoft.WebApplication.targets`, `ToolsVersion`, and `packages.config` entries; identify any custom MSBuild targets/conditions that must be preserved (note: content/static files, `App_Start/*`, `Global.asax`).

**Done when**: `ContosoUniversity.csproj` is SDK-style, `packages.config` is removed, the project still targets `net48`, and it restores/builds successfully in this (structural-only) state.

### 02-aspnetcore-mvc-migration: Retarget to net10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

Retarget `ContosoUniversity.csproj` to `net10.0` and migrate the application from ASP.NET MVC 5 (`System.Web`, OWIN-less, no auth configured) to ASP.NET Core MVC. Assessment signals: `Microsoft.AspNet.Mvc/Razor/WebPages/Web.Infrastructure` packages are framework-included and must be removed; `Microsoft.AspNet.Web.Optimization` (bundling/minification) has no Core equivalent and must be replaced with direct `<link>`/`<script>` tags or an alternative bundler; `Global.asax.cs` application-start logic must move to `Program.cs`; routing (`App_Start/RouteConfig.cs`) must move to endpoint routing; EF Core is already in use (3.1.32 → 10.0.14) so DbContext/connection-string wiring moves to `appsettings.json` + `Program.cs` DI registration instead of `web.config` + `ConfigurationManager`; `Services/NotificationService.cs` uses `System.Messaging` (MSMQ), which does not exist in .NET Core — migrate to the `MSMQ.Messaging` package (same API shape, new namespace) and move queue configuration from `web.config` `appSettings` to `appsettings.json` with options-pattern DI, per the `migrating-to-msmq-messaging` skill. Enable `<Nullable>enable</Nullable>` per the confirmed Nullable Reference Types option and fix resulting warnings. Remove `<assemblyBinding>`/binding-redirect entries from `web.config` (eliminated by SDK-style + ASP.NET Core hosting). Bump all EF Core / `Microsoft.Extensions.*` packages from 3.1.32 to 10.0.14, `Newtonsoft.Json` to 13.0.4, `Microsoft.Data.SqlClient` to 7.1.1 (resolves the one security vulnerability found in assessment), and replace `Antlr` 3.4.1.9004 with `Antlr4` 4.6.6 if still required after the Optimization package removal (check whether Antlr is a transitive dependency of Web.Optimization and can simply be dropped).

`#skill:migrating-mvc-routing` `#skill:migrating-mvc-http-pipeline` `#skill:migrating-mvc-model-binding` `#skill:migrating-mvc-validation` `#skill:migrating-to-msmq-messaging` `#skill:converting-to-sdk-style`

**Research starting points**: `App_Start/RouteConfig.cs`, `App_Start/BundleConfig.cs` (or equivalent Optimization setup), `Global.asax.cs`, `Controllers/*.cs` (6 controllers + `BaseController`), `Data/` folder for `SchoolContextFactory`/`DbContext` setup, `Services/NotificationService.cs`, `Web.config` (`connectionStrings`, `appSettings`, binding redirects), `Views/` for Razor view compatibility (layout, `@Html` helpers, bundle references).

**Done when**: the project targets `net10.0`, builds as an ASP.NET Core MVC application with Kestrel/`Program.cs` hosting, all `System.Web`/MVC5-only packages are removed, `System.Messaging` is fully replaced by `MSMQ.Messaging`, nullable reference types are enabled with no outstanding warnings, binding redirects are removed from configuration, and the solution builds with 0 errors and 0 warnings.

### 03-test-coverage-and-final-validation: Add unit test coverage and validate the upgraded solution

No automated test project exists in the repository today (only manual testing steps in `SETUP_TESTING_GUIDE.md`). Add a new xUnit test project (`ContosoUniversity.Tests`, `net10.0`) covering core application logic reachable without a live database or live MSMQ broker — e.g., controller action behavior with an in-memory/mocked `DbContext`, `NotificationService` message-formatting logic, and model validation — so the solution has a real, runnable automated test suite. Run a full solution build and the full test suite; fix any remaining compilation or runtime issues surfaced by the new tests. Document any deferred recommendations (e.g., real MSMQ broker is Windows-only and cannot be exercised in this Linux CI environment; production MSMQ behavior should be validated separately, or the user may want to evaluate Azure Service Bus via the `migrate-msmq-to-azure-service-bus` skill as a follow-up modernization).

**Done when**: `ContosoUniversity.Tests` project exists, references the main project, solution builds with 0 errors/0 warnings, and `dotnet test` passes with 0 failures.


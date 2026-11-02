# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Selected Strategy

**All-At-Once** — Single project solution; all work upgraded in one coordinated pass (no tiers/phases).
**Rationale**: 1 project total, currently .NET Framework 4.8, 🟢 Low difficulty assessment, 3392 LOC. Per the .NET Framework strategy override, a single-project Framework solution uses All-at-Once.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, .NET Framework detected |
| Project Approach | In-place rewrite | Small web project (6 controllers, 3392 LOC), low-complexity assessment |
| Unsupported Packages | Resolve Inline | 1 incompatible package with a known replacement |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach, isolated System.Web usage |
| Assembly Binding Redirects | Remove Binding Redirects | Standard VS-boilerplate redirects; not needed on .NET 10 |
| Nullable Reference Types | Enable Nullable Reference Types | Small codebase (≤5,000 LOC), 1 project, low complexity |

## Projects

| Project | Current | Target | Format |
|---------|---------|--------|--------|
| ContosoUniversity.csproj | net48 (ASP.NET MVC 5 / System.Web) | net10.0 (ASP.NET Core) | Legacy → SDK-style |

## Tasks

### 01-prereqs-sdk-conversion: Verify toolchain and convert project to SDK-style format

Verify the .NET 10 SDK is installed and compatible, then convert `ContosoUniversity.csproj` from the legacy (non-SDK-style) project format to SDK-style, migrating `packages.config` to `PackageReference`. This stays on the current target framework (`net48`) — no API-surface changes in this task, structural only. Includes removing/conditioning assembly binding redirects per the confirmed "Remove Binding Redirects" option (these are not needed once the project is SDK-style and targets modern .NET, so finish the removal in the next task once the TFM changes).

**Done when**: `ContosoUniversity.csproj` is SDK-style (`Sdk="Microsoft.NET.Sdk.Web"` or equivalent), all package references converted to `PackageReference` with `packages.config` removed, and the project still builds on `net48` with 0 errors.

### 02-aspnetcore-migration: Upgrade target framework to net10.0 and migrate ASP.NET MVC to ASP.NET Core

Retarget the project to `net10.0` and migrate it in-place from ASP.NET MVC 5 / System.Web to ASP.NET Core MVC. This is the core task and covers:
- Global.asax.cs → `Program.cs` minimal hosting model (startup/init logic, routing, DI, middleware pipeline)
- Routing: `RouteConfig.cs` → ASP.NET Core endpoint routing (`MapControllerRoute`)
- System.Web.Optimization bundling (`BundleConfig.cs`, `@Scripts.Render`/`@Styles.Render`) → static files served from `wwwroot` with native `<script>`/`<link>` tags
- All 6 controllers (Courses, Departments, Home, Instructors, Notifications, Students, plus BaseController) migrated to ASP.NET Core MVC controller base classes and conventions
- Views (Razor `.cshtml`) updated for ASP.NET Core Razor view engine conventions
- Data access: existing `Microsoft.EntityFrameworkCore` 3.1.32 DbContext upgraded in place to the EF Core version matching net10.0; `Microsoft.Data.SqlClient` upgraded from the vulnerable 2.1.4 to the latest supported version (security fix)
- NuGet package modernization: replace/update all 45 packages per assessment (remove System.Web-only packages with no Core equivalent — e.g. `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.Web.Infrastructure`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`; drop `Microsoft.AspNet.Web.Optimization` entirely per the bundling replacement above; bump all `Microsoft.Extensions.*` / `Microsoft.EntityFrameworkCore*` packages to net10.0-compatible versions)
- Configuration: `Web.config` `<appSettings>` (5 keys) and connection strings migrated to `appsettings.json` + the .NET configuration system; remaining assembly binding redirects removed (not applicable to SDK-style/.NET 10)
- Enable `<Nullable>enable</Nullable>` and address resulting warnings
- Apply direct ASP.NET Core API replacements for any remaining `System.Web`/`HttpContext.Current` usage (Direct Migration option — no compatibility shim package)

**Done when**: The project targets `net10.0`, builds with 0 errors and 0 warnings, runs as an ASP.NET Core MVC application (Program.cs-based hosting), all controllers/views/routes/bundling are migrated off System.Web, no binding redirects remain, nullable reference types are enabled project-wide, and the known security vulnerability (Microsoft.Data.SqlClient) is resolved.

### 03-final-validation: Final build, test, and compatibility validation

Run a full solution build and the existing test suite (none currently exist in this repo — this step exists to catch any added/expected tests and to confirm there are no regressions), confirm no compiler warnings remain, confirm no remaining references to removed/incompatible packages, and document any deferred follow-up recommendations (e.g., optional modernization not in scope: logging framework, DI container swap — none were triggered for this solution).

**Done when**: `dotnet build` succeeds solution-wide with 0 errors and 0 warnings, `dotnet test` reports no failures (or no test projects found, which is expected here), and no deferred-work items are left undocumented.

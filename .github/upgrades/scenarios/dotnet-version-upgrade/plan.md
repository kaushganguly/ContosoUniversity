# Upgrade Plan — ContosoUniversity to .NET 10.0

### Selected Strategy
**All-At-Once** — The solution has a single project (`ContosoUniversity.csproj`), so it is upgraded in one atomic operation rather than phased/tiered.
**Rationale**: 1 project, currently .NET Framework 4.8, legacy (non-SDK-style) csproj with `packages.config`. Per framework-migration planning rules, a single .NET Framework project is non-negotiably All-at-Once.

### Project Approach
**In-place** — `ContosoUniversity.csproj` is converted and upgraded directly (SDK-style conversion, TFM change, ASP.NET Core MVC migration). This is not a side-by-side/YARP migration: there is only one project and the user asked for a direct, in-place transformation.

## Scope

| Project | Current | Target | Notes |
|---|---|---|---|
| ContosoUniversity.csproj | .NET Framework 4.8, legacy csproj, `packages.config`, ASP.NET MVC 5 (System.Web) | net10.0, SDK-style (`Microsoft.NET.Sdk.Web`), `PackageReference`, ASP.NET Core MVC | Web application. No test projects exist in the repo. |

## Assessment Note

`generate_dotnet_upgrade_assessment` / `get_dotnet_upgrade_options` could not evaluate this project on this Linux build agent: the legacy project imports `Microsoft.WebApplication.targets`, a Visual Studio Web Tools MSBuild import that only ships with Visual Studio on Windows and is not available on Linux/the `dotnet` SDK. This is expected for old-style ASP.NET web projects outside Visual Studio and does not block the upgrade — manual code/project analysis (below) was used instead.

### Manual analysis summary

- **Already on EF Core 3.1** (not EF6) — `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32. Upgrade to current EF Core (matching net10.0, i.e. EF Core 10.x... constrained by actual latest supported major, see task 3).
- **MVC 5 / System.Web surface used**: `System.Web.Mvc` (`Controller`, `ActionResult`, `HttpPostedFileBase`, `JsonRequestBehavior`, `HttpNotFoundResult`/`HttpStatusCodeResult`, `[ValidateAntiForgeryToken]`, `[Bind(Include=...)]`), `System.Web.Routing`, `System.Web.Optimization` (bundling — `BundleConfig`), `System.Web.HttpApplication`/`Global.asax`, `Server.MapPath`.
- **MSMQ via `System.Messaging`** in `Services/NotificationService.cs` — not available in modern .NET. Will be replaced with the `Experimental.System.Messaging` community package (Windows-only, same MSMQ semantics) to preserve behavior without a scope-expanding architectural change to Azure Service Bus (not requested).
- **Security-relevant packages to update**: `Newtonsoft.Json` 13.0.3 (keep, update if newer stable available), `Microsoft.Data.SqlClient` 2.1.4 → latest stable compatible with net10.0 (2.1.4 has known advisories), `Microsoft.Identity.Client` 4.21.1 → latest stable (older versions have disclosed CVEs).
- **No test projects** exist in this repository — `passUnitTests=true` / `generateNewUnitTests=false` are satisfied trivially (no tests to run or generate), confirmed in scenario-instructions.md.
- Static assets (`Content/`, `Scripts/`) and client libraries (bootstrap, jquery, jquery-validate, modernizr) stay as wwwroot static files; `System.Web.Optimization` bundling is replaced with direct `<link>/<script>` tags (no bundling/minification pipeline requested).

## Tasks

1. **01-prerequisites**: Prerequisites — Verify .NET 10 SDK is installed; confirm scope (single project, no test projects); back up current `packages.config`/csproj state is already in git history on the working branch.
2. **02-sdk-style-conversion**: SDK-style conversion — Convert `ContosoUniversity.csproj` to SDK-style format while remaining on .NET Framework 4.8 (structural change only, no TFM/API change yet). Migrate `packages.config` to `PackageReference`.
3. **03-upgrade-to-net10-and-migrate-mvc**: Upgrade to net10.0 + migrate ASP.NET MVC to ASP.NET Core MVC — Change TFM to `net10.0`, convert the SDK-style project to `Microsoft.NET.Sdk.Web`, replace `System.Web.Mvc`/`System.Web.Routing`/`System.Web.Optimization`/`Global.asax` with ASP.NET Core MVC equivalents (`Program.cs` minimal hosting, endpoint routing, static files, `IWebHostEnvironment`), migrate controllers, update `NotificationService` off `System.Messaging` onto `Experimental.System.Messaging`, migrate `Web.config` settings (connection string, app settings) to `appsettings.json`, update all NuGet package references to net10.0-compatible versions, remove bindingRedirects (not applicable under SDK-style/.NET), update Views where needed (`@Styles.Render`/`@Scripts.Render` removal).
4. **04-final-validation**: Final validation — Restore, build the project with zero errors and zero warnings; run any tests (none exist); document the result.

## Success Criteria

- [ ] `ContosoUniversity.csproj` is SDK-style, targets `net10.0`
- [ ] Project builds with `dotnet build` with 0 errors, 0 warnings
- [ ] No `System.Web.*` references remain; app runs on ASP.NET Core Kestrel hosting model
- [ ] All NuGet packages updated to net10.0-compatible, non-vulnerable versions
- [ ] No unit tests exist to generate or run — `generateNewUnitTests=false`, `passUnitTests=true` trivially satisfied

# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0 (ASP.NET Core MVC)

## Strategy

**All-at-Once (single project, in-place rewrite).** The solution contains exactly one project
(`ContosoUniversity.csproj`). Per scenario guidance for single-project upgrades, this uses the
All-at-Once strategy with no phasing: one task converts the project file, rewrites the hosting
model, migrates the data/services layer, updates controllers, updates views/static assets, and
migrates configuration — then validates with a full build.

Confirmed options (see `scenario-instructions.md` → `## Upgrade Options`):
- Upgrade Strategy: All-at-Once / in-place rewrite
- Package Management: SDK-style / PackageReference
- Test Coverage: Skip (no new tests; none exist today)

## Scope

- 1 project: `ContosoUniversity.csproj` (ASP.NET MVC 5, .NET Framework 4.8, non-SDK-style)
- Target: SDK-style `Microsoft.NET.Sdk.Web` project, `net10.0`, ASP.NET Core MVC

## Task List

### 001-upgrade-dotnet-to-net10 — Upgrade ContosoUniversity to .NET 10 / ASP.NET Core MVC

Single task covering the full in-place rewrite:

1. **Project file**: Rewrite `ContosoUniversity.csproj` as SDK-style (`Microsoft.NET.Sdk.Web`),
   target `net10.0`, replace `packages.config` with `PackageReference`s for the packages that
   still apply (Microsoft.EntityFrameworkCore.SqlServer, Microsoft.Data.SqlClient, Newtonsoft.Json),
   drop System.Web-era packages (MVC/WebPages/Razor/Optimization/WebGrease/Antlr/CodeDom/
   Microsoft.Web.Infrastructure/Microsoft.Identity.Client/polyfill packages/NETStandard.Library),
   remove `packages.config`, `Web.config`/`Web.*.config`/`Views/Web.config`.
2. **Hosting model**: Replace `Global.asax`/`Global.asax.cs` with `Program.cs` (minimal hosting),
   wire up MVC services, static files, routing (from `RouteConfig`), exception handling (from
   `FilterConfig`'s `HandleErrorAttribute`), and DB initialization (from `Global.asax.cs`).
3. **Configuration**: Migrate `Web.config` `connectionStrings`/`appSettings` to `appsettings.json`
   (`ConnectionStrings:DefaultConnection`, `NotificationQueuePath`), read via `IConfiguration`.
4. **Data layer**: Bump `Microsoft.EntityFrameworkCore`/`.SqlServer` to latest net10.0-compatible
   10.x version; update `SchoolContextFactory` to use `IConfiguration` instead of
   `ConfigurationManager`, or remove it in favor of DI-registered `DbContext`.
5. **Services**: Replace `System.Messaging` (MSMQ, no .NET Core equivalent) in
   `NotificationService` with an in-process `ConcurrentQueue<Notification>`-backed singleton,
   preserving its public method signatures; register via DI.
6. **Controllers**: Port `BaseController` + all 6 controllers from `System.Web.Mvc` to
   `Microsoft.AspNetCore.Mvc` (`ActionResult`→`IActionResult`/`ActionResult`,
   `HttpNotFoundHandler`/`HttpStatusCodeResult`→`NotFound()`/`StatusCode()`,
   `HttpPostedFileBase`→`IFormFile`, `Server.MapPath`→`IWebHostEnvironment`, DI-inject `SchoolContext`
   and the notification service instead of constructing them in the constructor,
   `[Bind(Include = "...")]`→`[Bind("...")]`, `JsonRequestBehavior.AllowGet` removed).
7. **Views**: Update `_Layout.cshtml`/`_ViewStart.cshtml`/`Error.cshtml` and all 27 views —
   remove `@Scripts.Render`/`@Styles.Render` bundling in favor of static `<script>`/`<link>` tags
   served from `wwwroot`; fix `Error.cshtml`'s model to `ErrorViewModel`; most `Html.*` helper
   calls are expected to be unchanged (supported by ASP.NET Core's `IHtmlHelper`).
8. **Static assets**: Move `Content/`, `Scripts/`, `favicon.ico`, `Uploads/` under `wwwroot/` (or
   add equivalent static-file serving), add `appsettings.json`/`appsettings.Development.json`.
9. **Cleanup**: Remove `App_Start/`, `Global.asax*`, `Properties/AssemblyInfo.cs` (SDK-style
   generates this), `packages.config`, old `Web*.config`, `bin`/`obj` legacy artifacts.
10. **Validate**: `dotnet build` with 0 errors/0 warnings; no remaining `System.Web`/
    `System.Messaging`/`System.Configuration.ConfigurationManager` references; no new test
    projects added (none exist); run any existing tests (none exist, so vacuously pass).

No dependency ordering needed beyond this single task (single project, no phasing).

## Validation Gate

- `passBuild=true`: `dotnet build ContosoUniversity.sln` succeeds, 0 errors, 0 warnings
- `generateNewUnitTests=false`: no test project added
- `passUnitTests=true`: no test project exists; vacuously true (documented, not fabricated)
- `securityComplianceCheck=true`: all packages bumped off out-of-support/vulnerable versions
  (EF Core 3.1.x is long out of support; Microsoft.Data.SqlClient 2.1.4 has known CVEs)

# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

### Selected Strategy
**All-At-Once** — single project upgraded in one atomic operation.
**Rationale**: Single-project solution (`ContosoUniversity.csproj`), no project-to-project
dependencies. The .NET Framework migration override rule mandates All-at-Once for
single-project solutions.

## Upgrade Options
- **Upgrade Strategy**: All-at-Once
- **Project Approach**: In-place rewrite (full conversion to ASP.NET Core MVC, no side-by-side host)
- **Test Coverage**: Skip (no existing test projects; `generateNewUnitTests=false`)

## Projects

| Project | Type | Current TFM | Target TFM |
|---|---|---|---|
| ContosoUniversity.csproj | ASP.NET MVC 5 Web App (legacy csproj, packages.config) | net48 | net10.0 |

## Tasks

### 01-contoso-university-to-net10: Convert ContosoUniversity to SDK-style net10.0 ASP.NET Core MVC

Upgrade the single-project `ContosoUniversity` solution from ASP.NET MVC 5 / .NET Framework 4.8
to ASP.NET Core MVC on .NET 10.0, in place. This is a very small solution (1 project, ~2,000 LOC,
24 `.cs` files, no test projects), so prerequisites, SDK-style conversion, TFM upgrade, and the
full ASP.NET Core rewrite are combined into a single task per the All-at-Once adaptation rule for
1-2 project solutions.

Scope includes: converting the legacy `.csproj`/`packages.config` to SDK-style `PackageReference`
format targeting `net10.0`; replacing `Global.asax`/`App_Start/*` with a `Program.cs` minimal
hosting model (configuration, DI, endpoint routing, middleware pipeline, static files); rewriting
all 6 controllers (`BaseController`, `Home`, `Courses`, `Departments`, `Instructors`, `Students`,
`Notifications`) from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`; migrating all Razor views off
`@Scripts.Render`/`@Styles.Render` bundling to direct static-asset references under `wwwroot`;
migrating `Web.config` `<appSettings>`/`<connectionStrings>` to `appsettings.json` bound via
`IConfiguration`; replacing the `System.Messaging` (MSMQ) notification queue in
`Services/NotificationService.cs` with the `MSMQ.Messaging` NuGet package, guarded so the app still
starts on non-Windows/non-MSMQ hosts; bumping the EF Core 3.1.32 stack
(`Data/SchoolContext.cs`, `Data/SchoolContextFactory.cs`) and `Microsoft.Data.SqlClient` to
net10.0-compatible versions; and replacing `[Bind(Include=...)]` / `TryUpdateModel` /
`HttpPostedFileBase` / `Server.MapPath` usages with their ASP.NET Core equivalents.

Known risks from the assessment: the legacy project type could not be evaluated by the automated
MSBuild-based assessment tool in this sandbox (manual inventory was used instead); `System.Messaging`
has no first-class cross-platform .NET Core equivalent (MSMQ itself is Windows-only at runtime);
and the `NotificationsController` JSON endpoints must preserve PascalCase property names to avoid
breaking the existing `notifications.js` front-end (wire-contract gate recorded NOT APPLICABLE —
internal-only AJAX, no external contract). Research starting points: `Global.asax.cs` (startup/DB
init sequence), `App_Start/RouteConfig.cs` (single conventional route), `App_Start/BundleConfig.cs`
and `Views/Shared/_Layout.cshtml` (4 small bundles), `Web.config` (`DefaultConnection` connection
string, `NotificationQueuePath` app setting), `Data/SchoolContext.cs` (EF Core model, TPH
discriminator, composite keys — already EF Core so this is a version bump not an API migration).

**Done when**: The project is SDK-style and targets `net10.0`; `dotnet build` succeeds for the
solution with 0 errors and 0 new warnings; no `System.Web.*` references remain; all views render
through ASP.NET Core MVC conventions; configuration is sourced from `appsettings.json` via
`IConfiguration`; the notification queue compiles against `MSMQ.Messaging` and the app starts
successfully without MSMQ present (graceful degradation); and there are no test projects to run
(so the test-pass criterion is trivially satisfied).

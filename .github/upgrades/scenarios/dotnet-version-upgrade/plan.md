# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

### Selected Strategy
**All-At-Once** — Single project in the solution (ContosoUniversity.csproj). Per the .NET Framework
migration override, a single-project solution always uses All-at-Once, simplified to one task per
concern with no tiering/phasing.
**Rationale**: 1 project, on .NET Framework 4.8 (net48), low complexity assessment (🟢 Low), 3,392 LOC,
45 NuGet packages (26 need upgrade, 2 incompatible), 12 binding-redirect issues. No dependency graph to
order — the whole upgrade happens in one pass across SDK-conversion, TFM/ASP.NET Core migration, and
validation.

## Upgrade Options

- Strategy: **All-at-Once**
- Project Structure > Project Approach > Web Projects: **In-place rewrite** (6 controllers, ≤10 threshold;
  low complexity; full one-pass migration requested)
- Compatibility > Unsupported Packages: **Resolve Inline** (Antlr → Antlr4; Microsoft.AspNet.Web.Optimization
  → removed, replaced with direct static asset references)
- Compatibility > System.Web Adapters: **Direct Migration to ASP.NET Core APIs** (no compatibility shim layer;
  small web project, in-place approach confirmed)
- Reliability > Test Coverage: **Skip** (user's success criteria set `generateNewUnitTests: false`)
- Modernization > Nullable Reference Types: **Leave Disabled** (not explicitly requested; can be enabled later
  as a separate effort)

## Projects

| Project | Current TFM | Target TFM | Format | Notes |
| :--- | :---: | :---: | :---: | :--- |
| ContosoUniversity.csproj | net48 | net10.0 | Legacy → SDK-style | ASP.NET MVC web app (System.Web); packages.config → PackageReference |

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity to SDK-style project format

Convert `ContosoUniversity.csproj` from the legacy (`ToolsVersion`-based) project format to SDK-style,
while remaining on the current `net48` target framework — this is a structural change only, not a TFM
change, and must stay isolated from the API-surface work in the next task. The project currently uses
`packages.config` for package management (45 packages, 26 flagged for upgrade in the assessment) and must
be converted to `PackageReference` as part of this same task (packages.config migration is part of
SDK-style conversion, not a separate task). The project type is `ClassicClassLibrary`/ASP.NET MVC web
application (`ProjectTypeGuids` include the MVC web application GUID); verify the conversion tooling
correctly preserves `Content`/`None` web-asset items (Views, Content, Scripts) and the web-application
project behavior. The assessment also flagged 6 mandatory binding-redirect conflicts (manual
`<bindingRedirect>` entries in `Web.config` disagree with auto-generated versions for Newtonsoft.Json,
System.Threading.Tasks.Extensions, System.ComponentModel.Annotations, System.Runtime.CompilerServices.Unsafe,
System.Memory, Microsoft.Data.SqlClient) — remove the manual redirects since SDK-style projects
auto-generate binding redirects (and this project is moving off `net48`/binding-redirect model entirely in
the next task).

**Done when**: `ContosoUniversity.csproj` is SDK-style (`<Project Sdk="...">`), still targets `net48`,
`packages.config` is removed with all package references expressed as `<PackageReference>`, the manual
binding redirects are removed, and the project still builds successfully on `net48` before proceeding.

### 02-dotnet10-aspnetcore-migration: Upgrade to net10.0 and migrate ASP.NET MVC to ASP.NET Core

Retarget `ContosoUniversity.csproj` to `net10.0` and migrate the ASP.NET MVC (System.Web-based) application
to ASP.NET Core MVC. This is the core API-surface change and includes:

- **NuGet dependency updates**: Update all 26 flagged packages to net10.0-compatible versions (e.g.
  `Microsoft.EntityFrameworkCore*` 3.1.32 → 10.0.13, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 — this
  also fixes a flagged **security vulnerability**, `Newtonsoft.Json` 13.0.3 → 13.0.4, `Microsoft.Bcl.*`,
  `System.Collections.Immutable`, `System.Diagnostics.DiagnosticSource`,
  `System.Runtime.CompilerServices.Unsafe`). Remove packages whose functionality is now part of the
  shared framework (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
  `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure`,
  `NETStandard.Library`, and other framework-reference-covered packages per the assessment). Resolve the
  2 incompatible packages inline: replace `Antlr` 3.4.1.9004 with `Antlr4` 4.6.6 (or remove if unused
  after migration — confirm usage first), and remove `Microsoft.AspNet.Web.Optimization` (deprecated and
  incompatible) — see System.Web.Optimization below.
- **ASP.NET MVC → ASP.NET Core MVC migration** (`#skill:migrating-aspnet-framework-to-core` orchestrates
  this): convert `Global.asax`/`Global.asax.cs` application startup (Application_Start, area/route/bundle
  registration, EF initializer) into ASP.NET Core's `Program.cs` minimal-hosting model
  (`#skill:migrating-mvc-http-pipeline` for Global.asax event migration); convert `App_Start/RouteConfig.cs`
  (`RouteCollection`/`routes.MapRoute`) to endpoint routing (`MapControllerRoute` in `Program.cs`) via
  `#skill:migrating-mvc-routing`; migrate controllers (`Controllers/*.cs` — `BaseController`,
  `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`,
  `NotificationsController`, `StudentsController`) and their model binding/validation
  (`#skill:migrating-mvc-model-binding`, `#skill:migrating-mvc-validation` for DataAnnotations and
  unobtrusive client validation); migrate Razor views under `Views/` (layout, `_ViewStart`, partials) to
  ASP.NET Core Razor conventions; replace `System.Web.Optimization` bundling/minification (flagged
  Feature.0001 in the assessment) with direct `<script>`/`<link>` tags referencing `wwwroot` static assets
  served via `UseStaticFiles` (move `Content/`, `Scripts/` into `wwwroot/`); migrate `Web.config`
  (`<appSettings>` — `NotificationQueuePath` and others, `<connectionStrings>` — `DefaultConnection`) to
  `appsettings.json` + the `IConfiguration` system; replace EF Core initialization/registration
  (currently `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32) with `AddDbContext` DI registration in
  `Program.cs`, updating to the `10.0.13` EF Core APIs (watch for EF Core 3.1 → 10 behavioral/API changes
  — review `Data/` DbContext and migrations). No `FormsAuthentication`/cookie-based auth or custom
  DI container was detected in the assessment, so no auth-migration or DI-container-migration skill is
  required — standard built-in ASP.NET Core DI applies. Review the `Services/` folder (notification
  queue integration, `System.Messaging`/MSMQ usage implied by `NotificationQueuePath`) for
  `System.Messaging` APIs that need `#skill:migrating-to-msmq-messaging` if present.
- **C# language modernization**: apply `#skill:modernizing-csharp-version` opportunistically as the C#
  language version increases with the TFM bump (no nullable-reference-types enablement — left disabled
  per the confirmed upgrade option).
- Because System.Web Adapters were **not** selected (Direct Migration), do not add
  `Microsoft.AspNetCore.SystemWebAdapters` — replace `HttpContext.Current` and any other `System.Web`
  surface directly with native ASP.NET Core equivalents (`HttpContext` via DI, `IHttpContextAccessor` only
  if static access is unavoidable).

**Done when**: `ContosoUniversity.csproj` targets `net10.0`, builds with 0 errors and 0 warnings, all
`System.Web` references are removed, the application runs under the ASP.NET Core generic host
(`Program.cs`), all controllers/views/routes function equivalently to the original MVC app, and no
NuGet package has a known security vulnerability or incompatibility remaining.

### 03-final-validation: Build, test, and document the upgrade

Run a full solution build and the full test suite, confirm 0 warnings across the modified project, and
perform a security compliance pass confirming the flagged `Microsoft.Data.SqlClient` vulnerability (and
any other vulnerability surfaced during package updates) is resolved by the version update in task 02.
Document any deferred recommendations (e.g., nullable reference types left disabled, Antlr usage
confirmation) for the user.

**Done when**: Solution builds with 0 errors/0 warnings, all existing tests pass (no new tests generated
per user's success criteria), and the security compliance check confirms no known vulnerable package
versions remain.


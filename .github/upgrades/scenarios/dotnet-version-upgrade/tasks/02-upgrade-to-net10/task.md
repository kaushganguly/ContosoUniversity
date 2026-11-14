# Task 02: Upgrade ContosoUniversity to .NET 10.0 (ASP.NET Core MVC migration)

> Note: `start_task('02-upgrade-to-net10')` repeatedly failed with
> "Task not found in plan.md or tasks.md. Available top-level tasks: " (empty
> list) despite `tasks.md` listing this task and `plan.md` containing its full
> spec (verified present and well-formed). This appears to be a tool/task
> registry desync specific to this task after `01-sdk-style-conversion` was
> completed via `complete_task`. This folder and its contents were created
> manually, mirroring the task-01 recovery pattern, so the research/progress
> record requirements of the workflow are still met even though the task
> couldn't be driven through `start_task`/`complete_task`.

## Scope (from plan.md)

Full in-place migration of the only project in the solution from ASP.NET
Framework MVC (System.Web, net48, SDK-style as of Task 01) to ASP.NET Core MVC
on `net10.0`, in a single bounded pass (per `migrating-aspnet-framework-to-core`
skill guidance for a small, single-project, no-concurrent-deployment
scenario):

- TFM → `net10.0`, `<Nullable>enable</Nullable>`
- `Microsoft.AspNet.Mvc`/`WebPages`/`Razor`/`Web.Infrastructure` → ASP.NET Core
  shared framework (no package references needed)
- `Microsoft.AspNet.Web.Optimization` bundling → static `<script>`/`<link>`
  tags; `Content/`/`Scripts/` → `wwwroot/`; drop `Antlr`/`WebGrease`
- `System.Messaging` (MSMQ) → `MSMQ.Messaging` NuGet package, config moved to
  `appsettings.json`/`IConfiguration`
- `Microsoft.Data.SqlClient` and `Microsoft.EntityFrameworkCore*` upgraded to
  latest net10.0-supported versions; `Newtonsoft.Json` and `Bcl`/compat
  packages upgraded or removed
- `Global.asax.cs` → `Program.cs` minimal hosting model
- `Web.config` → `appsettings.json`; `ConfigurationManager` → `IConfiguration`
- DI registration of `SchoolContext` and application services in `Program.cs`
- All 6 controllers + `BaseController`: `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`
- All Razor views: remove bundling calls, add `_ViewImports.cshtml`
- Remove `RouteConfig.cs`/`FilterConfig.cs`/`BundleConfig.cs`/`Global.asax*`
- Build clean (0 errors, 0 warnings), verify app starts

## Research Findings

### Package version research (via `get_supported_package_version`)
- `Microsoft.EntityFrameworkCore` / `Microsoft.EntityFrameworkCore.SqlServer` /
  `Microsoft.EntityFrameworkCore.Design` → **10.0.15** (latest for `net10.0`)
- `Microsoft.Data.SqlClient` → **7.1.2**
- `MSMQ.Messaging` → **1.0.4** (only viable `System.Messaging` replacement —
  same `MessageQueue`/`Message` type surface, namespace
  `MSMQ.Messaging` instead of `System.Messaging`)
- `Newtonsoft.Json` → **13.0.4**

### Legacy packages removed entirely (no net10.0 equivalent needed)
`Antlr`, `WebGrease`, `bootstrap` (kept as static files, not a package),
`jQuery`/`jQuery.Validation`/`jQuery.Validation.Unobtrusive` (kept as static
files), `Modernizr`, `Microsoft.AspNet.*` family, `Microsoft.Bcl.*`,
`Microsoft.Web.Infrastructure`, `Microsoft.jQuery.Unobtrusive.Validation`.

### Structural findings
- 0 `HttpContext.Current` usages found anywhere in the codebase — confirmed
  no System.Web adapter / compatibility shim layer needed; direct migration to
  ASP.NET Core APIs was safe.
- `Uploads/TeachingMaterials/` and `App_Data/`/`Project_Readme.txt` referenced
  in the legacy `.csproj` `<Content>`/`<None>` items do not exist anywhere in
  the repo or git history — these were dead references from the original
  project file and were dropped during the SDK-style conversion (Task 01) /
  confirmed again here; no functional loss.
- `SchoolContextFactory.cs` existed only to manually construct `SchoolContext`
  in the absence of DI (used by `BaseController`'s field initializer) — made
  obsolete and removed once `Program.cs` registers `SchoolContext` via
  `AddDbContext` and all controllers receive it through constructor injection.

### Vulnerability finding
- `MSMQ.Messaging` transitively pulls `System.DirectoryServices` →
  `System.Security.Permissions` → `System.Windows.Extensions` →
  `System.Drawing.Common` **4.7.0**, which is NU1904-flagged
  (critical vulnerability). Fixed by adding an explicit top-level
  `<PackageReference Include="System.Drawing.Common" Version="11.0.0" />` so
  NuGet's nearest-wins resolution picks the patched version instead.

## Affected files
See `progress-details.md` for the full, categorized list of created, modified,
and deleted files.

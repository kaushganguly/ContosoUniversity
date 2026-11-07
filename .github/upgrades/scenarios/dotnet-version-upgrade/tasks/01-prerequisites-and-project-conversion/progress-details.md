# Progress — 01-prerequisites-and-project-conversion

**Status:** Completed (executed manually; `start_task`/`complete_task` tooling unavailable — see scenario-instructions.md "Known Environment Limitation").

## What changed
- Removed legacy non-SDK `ContosoUniversity.csproj` and replaced it with an SDK-style
  (`Microsoft.NET.Sdk.Web`) project targeting `net10.0`.
- Removed `packages.config` (packages now resolved purely via `PackageReference`).
- Removed legacy VS web-project artifacts: `Properties/AssemblyInfo.cs` (replaced by
  SDK-generated assembly info), `App_Start/*` (RouteConfig, FilterConfig, BundleConfig),
  `Global.asax` / `Global.asax.cs`, `Web.config`, `Web.Debug.config`, `Web.Release.config`,
  `Views/Web.config`.
- Package references resolved to net10.0-compatible versions via `get_supported_package_version`:
  - `Microsoft.EntityFrameworkCore.SqlServer` → 10.0.14
  - `Microsoft.EntityFrameworkCore.Tools` → 10.0.14
  - `System.Security.Cryptography.Pkcs` pinned to 10.0.14 (explicit override) to remediate
    NU1902/NU1903 advisories from the version transitively pulled in by `Microsoft.Data.SqlClient`.
- Dropped framework-only / obsolete packages: `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`,
  `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization`, `jQuery.Unobtrusive.Validation`,
  `Microsoft.Web.Infrastructure`, `WebGrease`, `Antlr`, `NETStandard.Library`, `Newtonsoft.Json`
  (no longer needed after the MSMQ→Channel notification rewrite in task 02), `Microsoft.Data.SqlClient`
  explicit reference (now a transitive dependency of the EF Core SqlServer provider), and
  `System.Messaging` (no .NET-compatible replacement — see assessment.md).
- Removed binding redirects, `CopySQLClientNativeBinaries` post-build target,
  `MvcBuildViews` target, and VS `ProjectExtensions`/`FlavorProperties` metadata (not applicable
  to SDK-style projects).
- Moved static assets `Content/` → `wwwroot/Content/`, `Scripts/` → `wwwroot/Scripts/` so that
  existing `~/Content/...` and `~/Scripts/...` tilde paths in Razor views continue to resolve
  correctly under ASP.NET Core static file serving, minimizing view churn.
- Added `wwwroot/Uploads/TeachingMaterials/` to replace the `Server.MapPath("~/Uploads/...")`
  upload target used by `CoursesController` (see task 02).

## Validation
- `dotnet build ContosoUniversity.csproj` succeeds with 0 warnings / 0 errors after the full
  migration (task 02 code changes were required before a clean build was possible, since the
  csproj and source were converted together for this small, single-project solution).

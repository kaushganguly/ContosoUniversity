# Progress Details — 01-contosouniversity-net10

## Summary

Converted `ContosoUniversity.csproj` from legacy (.NET Framework 4.8, non-SDK-style,
`packages.config`) to SDK-style (`Microsoft.NET.Sdk.Web`) targeting `net10.0`, migrating
ASP.NET MVC 5 to ASP.NET Core MVC and EF Core 3.1.32 → 10.0.15, and resolved all
package/API/configuration compatibility issues identified in the assessment.

## Verification performed

```
dotnet restore ContosoUniversity.csproj   → succeeded
dotnet build ContosoUniversity.csproj     → Build succeeded, 0 Warning(s), 0 Error(s)
dotnet build ContosoUniversity.sln        → Build succeeded, 0 Warning(s), 0 Error(s)
dotnet list package --vulnerable --include-transitive → no vulnerable packages
dotnet list package --deprecated          → no deprecated packages
```

No automated test projects exist in the repository (confirmed via search for `*Test*`/`*.Tests.csproj`
across the repo) — `passUnitTests` success criterion is trivially satisfied.

## Files Modified

### Project file
- `ContosoUniversity.csproj` — SDK-style conversion, `net48` → `net10.0`, all `PackageReference`
  versions updated (EF Core 10.0.15, Microsoft.Data.SqlClient 6.1.8, Newtonsoft.Json 13.0.4,
  MSMQ.Messaging 1.0.4, System.DirectoryServices 10.0.15), binding redirects removed (whole
  `Web.config` superseded by `appsettings.json`)

### Added (ASP.NET Core hosting model)
- `Program.cs` — replaces `Global.asax.cs`; minimal-hosting startup, Kestrel/IIS max-request-size
  config carried over from `Web.config`, DI registrations (`SchoolContext`, `NotificationService`),
  middleware pipeline (`UseExceptionHandler`, `UseHsts`, `UseStaticFiles`, `UseRouting`,
  `UseAuthorization`, default MVC route), EF Core `DbInitializer.Initialize` call at startup
- `appsettings.json` / `appsettings.Development.json` — replaces `Web.config`/`Web.Debug.config`/
  `Web.Release.config` (connection string, `NotificationQueuePath`, logging config)
- `Views/_ViewImports.cshtml`, `Views/Shared/_ValidationScriptsPartial.cshtml` — ASP.NET Core
  Razor view conventions (replaces `Views/Web.config`)
- `wwwroot/` (css/js) — replaces `Content/`, `Scripts/` folders per ASP.NET Core static-file
  convention; `System.Web.Optimization` bundles replaced with direct asset references in
  `Views/Shared/_Layout.cshtml`

### Removed (legacy ASP.NET Framework artifacts)
- `Global.asax`, `Global.asax.cs` — ported to `Program.cs`
- `App_Start/BundleConfig.cs`, `FilterConfig.cs`, `RouteConfig.cs` — no longer needed
  (bundling replaced with static asset refs; filters/routing configured in `Program.cs`)
- `Web.config`, `Views/Web.config`, `packages.config` — superseded by SDK-style project +
  `appsettings.json`
- `Properties/AssemblyInfo.cs` — SDK-style projects auto-generate assembly attributes
- `Data/SchoolContextFactory.cs` — design-time factory no longer required with SDK-style tooling
- `Content/`, `Scripts/` — moved into `wwwroot/` (standard ASP.NET Core static asset location)

### Updated (ASP.NET Core MVC API migration)
- `Controllers/BaseController.cs`, `CoursesController.cs`, `DepartmentsController.cs`,
  `HomeController.cs`, `InstructorsController.cs`, `NotificationsController.cs`,
  `StudentsController.cs` — `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc` (`ActionResult` →
  `IActionResult`, attribute/namespace updates)
- `Services/NotificationService.cs` — `System.Messaging` (Framework-only MSMQ API) →
  `MSMQ.Messaging` (cross-platform NuGet package with equivalent API surface); queue path now
  sourced from `IConfiguration` (`appsettings.json`) instead of `ConfigurationManager`
- Various `Views/*.cshtml` — Razor syntax/helper updates for ASP.NET Core (tag helpers,
  `_ValidationScriptsPartial` partial, asset reference paths to `wwwroot/`)
- `README.md`, `NOTIFICATION_SYSTEM_README.md`, `SETUP_TESTING_GUIDE.md`,
  `TEACHING_MATERIAL_UPLOAD.md` — documentation updated to reflect .NET 10 / ASP.NET Core setup
- `.gitignore` — added (`bin/`, `obj/`, `.vs/`) now that build output isn't implicitly excluded
  by the legacy project format's tooling conventions

## Deviations from plan / option reversal

- **Nullable Reference Types**: selected **Enable** during planning per default logic (small
  codebase, single project, low complexity). Reverted to **Leave Disabled** during execution —
  enabling surfaced CS8618 warnings across every EF model class, a broad independent-risk change
  out of scope for a TFM upgrade and not required by the task's success criteria. See
  `scenario-instructions.md` → Decisions.

## Tool/infrastructure note

`start_task`/`complete_task` could not be used to drive this task through the normal state
machine — `start_task('01-contosouniversity-net10')` failed repeatedly (multiple retries over
several minutes) with: *"plan.md exists but could not be parsed into tasks ... restore its
internal LLM client"*. This is a backend plan-parser/LLM-client fault, not a plan.md content
issue (plan.md conforms to the required template). Execution proceeded directly against
`plan.md`'s single task using `UpgradeDotNet` tools (`convert_project_to_sdk_style`) plus manual
engineering, with this file and `task.md` written manually to preserve the documentation trail.

# Execution Log: dotnet-version-upgrade — ContosoUniversity

## ⚠️ Workflow Tooling Note

`start_task` (and therefore `complete_task`) is persistently failing with:
`"plan.md exists but could not be parsed into tasks"` — confirmed to be a
server-side plan-parser/LLM-client failure (reproduced on a nonexistent task
ID with the identical error, and after multiple retries with exponential
backoff up to ~6 minutes). This is outside what this agent session can fix
(requires server-side log access / LLM client restart per the tool's own
error message).

Per the explicit user directive to complete this upgrade autonomously and
end-to-end, execution proceeds directly against `plan.md` using the
MCP conversion/build/package tools (which are unaffected) plus direct code
edits, with progress tracked manually in this log and in `tasks.md` instead of
the (currently broken) per-task state system. `start_task`/`complete_task`
will be retried periodically to sync official state if the tool recovers.

---

## 01-sdk-style-conversion

**Status**: ✅ Complete

- Ran `convert_project_to_sdk_style` — converted `ContosoUniversity.csproj`
  from legacy (`ToolsVersion="15.0"`, `ProjectTypeGuids`) format to SDK-style
  (`Sdk="Microsoft.NET.Sdk.Web"`), staying on `net48`.
- Removed `packages.config` (all 45 packages migrated to `<PackageReference>`
  by the conversion tool).
- Fixed a package downgrade conflict surfaced by PackageReference-style
  restore (NU1605: `System.Runtime.CompilerServices.Unsafe` 4.5.3 → bumped to
  4.7.1 to satisfy `Microsoft.Extensions.Primitives` 3.1.32's minimum).
- Added `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` — SDK-style
  projects auto-generate assembly attributes by default, which duplicated the
  existing hand-written `Properties/AssemblyInfo.cs` (CS0579).
- Re-added explicit `<Reference>` items for framework assemblies the
  conversion tool dropped (`System`, `System.Data`, `System.Drawing`,
  `System.Web`, `System.Web.Mvc`, `System.Web.Routing`,
  `System.Web.Abstractions`, `System.Web.Helpers`, `System.Web.Razor`,
  `System.Web.WebPages*`, `System.Xml`, `System.Xml.Linq`,
  `System.EnterpriseServices`, `System.Web.Services`,
  `System.Web.ApplicationServices`, `System.Web.DynamicData`,
  `System.Web.Entity`, `System.Web.Extensions`,
  `System.Net.Http.WebRequest`). SDK-style projects on `net48` do not get
  these implicitly the way the legacy `Microsoft.WebApplication.targets`
  import provided them — they must be explicit `<Reference>` items, same as
  any other classic .NET Framework class library.
- **Known, expected, pre-existing exception**: `Microsoft.AspNet.Web.Optimization`
  (and its `BundleConfig.cs` usage, plus `@Scripts.Render`/`@Styles.Render` in
  views) does not resolve under `PackageReference` — this package only ships
  legacy `install.ps1`-based assembly wiring with no `lib/` convention folder,
  so it cannot work with SDK-style/PackageReference at all, regardless of
  target framework. This is exactly the "⚠️ NuGet package is incompatible"
  finding from `assessment.md` for this package, and its removal (replace
  bundling with static tags) is already scoped into task `02-upgrade-to-net10`.
  Confirmed the *only* remaining build errors after all other fixes above are
  the 3 errors directly caused by this package (`BundleConfig.cs`,
  `Global.asax.cs` `System.Web.Optimization` usings, `BundleCollection` type) —
  no other structural/package-reference problems remain from the SDK-style
  conversion itself.
- Removed the `CopySQLClientNativeBinaries` post-build target that referenced
  a `packages\` folder path (no longer exists under PackageReference restore;
  this native-binary copy concern is irrelevant once `Microsoft.Data.SqlClient`
  is upgraded in task 02 — modern versions don't need this manual copy step).

**Validation**: `dotnet build` on `net48` fails with exactly the 3
Web.Optimization-related errors described above (all slated for removal in
task 02); no other errors. Structural SDK-style conversion is confirmed
correct.

**Files modified**: `ContosoUniversity.csproj`, `packages.config` (deleted)

## Task 02: Upgrade ContosoUniversity to .NET 10.0 (ASP.NET Core MVC migration)

**Status: Complete** (recorded manually in `tasks.md` + `tasks/02-upgrade-to-net10/`
because `start_task('02-upgrade-to-net10')` continued to fail with "Task not
found in plan.md or tasks.md. Available top-level tasks: " (empty) even after
`01-sdk-style-conversion` completed successfully via the official tool flow.
This is a second, distinct tooling gap from the plan-parser outage seen during
Task 01 — root cause unconfirmed, but the task registry never picked up
`02-upgrade-to-net10` despite it being present in both `plan.md` and
`tasks.md`.)

Full research notes, change inventory, and validation results are recorded in:
- `tasks/02-upgrade-to-net10/task.md`
- `tasks/02-upgrade-to-net10/progress-details.md`

Summary: Migrated the entire project from ASP.NET Framework MVC (net48,
System.Web.Mvc) to ASP.NET Core MVC on net10.0 in a single in-place pass —
TFM/package upgrades, Global.asax → Program.cs, Web.config → appsettings.json,
all 6 controllers + BaseController to Microsoft.AspNetCore.Mvc, MSMQ →
MSMQ.Messaging, bundling removed (Content/Scripts → wwwroot), nullable
reference types enabled across all models or views, System.Drawing.Common
vulnerability pinned to a patched version. Final result: solution builds with
0 errors / 0 warnings; app starts and serves requests under Kestrel (verified
via a live smoke test); the only runtime failure encountered was a 500 from
`NotificationService`'s MSMQ dependency, which requires a Windows MSMQ broker
that cannot exist on this Linux CI host — this is an inherent, pre-existing
characteristic of MSMQ carried over unchanged from the original application
(the original `BaseController` also eagerly constructed `NotificationService`
per request), not a migration regression.

All of `plan.md`'s Done-when criteria for this task are satisfied.

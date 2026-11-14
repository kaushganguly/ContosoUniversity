# Progress: 01-sdk-style-conversion

## What changed

- `ContosoUniversity.csproj`: converted from legacy format
  (`ToolsVersion="15.0"`, `ProjectTypeGuids`, `packages.config` references) to
  SDK-style (`Sdk="Microsoft.NET.Sdk.Web"`), still targeting `net48`.
  - All 45 NuGet packages migrated to `<PackageReference>` (via
    `convert_project_to_sdk_style`).
  - `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` added (avoids CS0579
    duplicate-attribute conflict with the existing `Properties/AssemblyInfo.cs`).
  - Re-added explicit `<Reference>` items that SDK-style conversion dropped:
    `System`, `System.Data`, `System.Data.DataSetExtensions`,
    `System.Drawing`, `System.Web.DynamicData`, `System.Web.Entity`,
    `System.Web.ApplicationServices`, `System.ComponentModel.DataAnnotations`,
    `System.Web.Extensions`, `System.Web`, `System.Web.Abstractions`,
    `System.Web.Routing`, `System.Xml`, `System.Configuration`,
    `System.Web.Services`, `System.EnterpriseServices`, `System.Messaging`,
    `netstandard`, `System.Net.Http`, `System.Net.Http.WebRequest`,
    `System.Web.Helpers`, `System.Web.Mvc`, `System.Web.Optimization` (still
    added, but non-functional — see Known Issue below), `System.Web.Razor`,
    `System.Web.WebPages`, `System.Web.WebPages.Deployment`,
    `System.Web.WebPages.Razor`, `System.Xml.Linq`, `Microsoft.CSharp`.
  - Bumped `System.Runtime.CompilerServices.Unsafe` 4.5.3 → 4.7.1 (fixes
    NU1605 downgrade conflict against `Microsoft.Extensions.Primitives`
    3.1.32).
  - Removed the `CopySQLClientNativeBinaries` post-build `<Target>` (referenced
    a `packages\...\native\*.dll` path that no longer exists once
    `Microsoft.Data.SqlClient` is restored via `PackageReference`; obsolete
    once the package itself is upgraded in task 02).
- `packages.config`: deleted (superseded by `<PackageReference>`).

## What was tried and failed / deviations

- `start_task`/`complete_task` were unusable for a significant portion of this
  task's execution (persistent server-side "plan.md could not be parsed"
  error, confirmed via repeated retries and a nonexistent-task-id control
  test). Execution proceeded directly against `plan.md`'s task description,
  with progress tracked manually in `execution-log.md` and `tasks.md`. The
  tool recovered partway through (see this call's success) and is now being
  used to formalize/record this already-completed work.
- Did not attempt to fix `System.Web.Optimization` resolution on `net48` —
  confirmed this NuGet package (`Microsoft.AspNet.Web.Optimization`) has no
  `lib/` convention assets and cannot work under `PackageReference` at all,
  independent of target framework. Chasing a `net48`-only fix here would be
  wasted effort since this task's plan already scopes bundling removal into
  task `02-upgrade-to-net10`. This exception is fully documented in `task.md`
  and `execution-log.md`.

## Validation

`dotnet build ContosoUniversity.csproj -p:TargetFramework=net48` → 3 errors,
all `System.Web.Optimization`-related (`BundleConfig.cs`, `Global.asax.cs`,
`BundleCollection`), 0 other errors. This confirms the SDK-style conversion
itself (package references, framework references, assembly-info generation)
is structurally complete and correct — the only remaining failures are the
pre-identified, pre-scoped Optimization package incompatibility that is
removed as part of task 02.

## Files modified

- `ContosoUniversity.csproj`
- `packages.config` (deleted)

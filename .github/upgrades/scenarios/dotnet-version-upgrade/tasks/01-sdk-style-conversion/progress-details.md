# 01-sdk-style-conversion — Progress Details

## Summary
Converted `ContosoUniversity.csproj` from legacy (ToolsVersion-based) format to SDK-style
(`Microsoft.NET.Sdk.Web`), remaining on `net48`. Migrated `packages.config` (45 packages) to
`PackageReference`. No functional/API changes — structural conversion only, per the
`converting-to-sdk-style` skill's hard constraints.

## Tooling note
`start_task`/`complete_task` could not be used due to a confirmed infra failure in the plan-parser's
internal LLM client (see `execution-log.md`). Executed directly using `convert_project_to_sdk_style`
and manual validation, tracking state in `tasks.md` instead.

## Changes
- Used `convert_project_to_sdk_style` tool (single project, no dependency ordering needed).
- Fixed issues surfaced by the conversion (build was broken immediately after automated conversion —
  these are conversion-tool defects, not scope creep):
  - **Dropped framework references**: the tool incorrectly dropped several `System.Web.*` and other
    GAC framework references needed on `net48` with `Microsoft.NET.Sdk.Web` in this environment
    (`System`, `System.Data`, `System.Drawing`, `System.Web`, `System.Web.Abstractions`,
    `System.Web.ApplicationServices`, `System.Web.DynamicData`, `System.Web.Entity`,
    `System.Web.Extensions`, `System.Web.Routing`, `System.Web.Services`, `System.EnterpriseServices`,
    `System.Xml`, `System.Xml.Linq`, `System.Net.Http.WebRequest`). Re-added them explicitly.
  - **Dropped `Microsoft.AspNet.Web.Optimization` PackageReference**: the tool omitted this package
    from the generated `PackageReference` list even though `packages.config` had it. Restored it so the
    project still builds on `net48` (it will be removed in task 02 when bundling is replaced with static
    asset references, per the Unsupported Packages decision).
  - **`OutputType` wrongly set to `Exe`**: `Microsoft.NET.Sdk.Web` defaulted this; original project was
    `Library` (hosted by IIS/IISExpress, no `Main`). Reverted to `Library`.
  - **Duplicate `AssemblyInfo` attributes**: SDK-style auto-generates `AssemblyInfo` which collided with
    the existing `Properties/AssemblyInfo.cs`. Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`
    to keep the explicit file (behavior-preserving, no version/metadata change).
  - **`CopySQLClientNativeBinaries` custom target** referenced the old `packages\` folder layout
    (`packages.config` era). Repointed to `$(NuGetPackageRoot)` (global packages folder used by
    `PackageReference`), with `Condition="Exists(...)"` guards since these are Windows-only native
    binaries not present in this Linux build environment — this target will be removed in task 02 along
    with `Microsoft.Data.SqlClient.SNI.runtime` once `Microsoft.Data.SqlClient` is upgraded to 7.1.1
    (no longer needs separate SNI runtime copy).
- Flagged by conversion tool: `Services/LoggingService.cs` was excluded from compile-glob (shown in an
  auto-added `<Compile Remove>` ItemGroup). Investigated: the file is **empty (0 bytes)** and has no
  references anywhere in the codebase (`grep` found zero usages) — leaving it excluded has no behavior
  impact. Left as-is.
- Removed the now-unreferenced `packages.config` file from disk (no longer used by the project).

## Validation
- `dotnet restore` — succeeds (one expected `NU1903` vulnerability warning on
  `Microsoft.Data.SqlClient` 2.1.4 — tracked for resolution in task 02, not a regression from this task).
- `dotnet build ContosoUniversity.csproj -c Debug` — **Build succeeded, 0 errors** (still targeting
  `net48`, per the "SDK-style conversion does NOT change the target framework" constraint).
- No test projects exist in this repository (confirmed via `discover_test_projects` — returned empty),
  so no test regressions are possible to check at this stage.

## Files Modified
- `ContosoUniversity.csproj` (converted to SDK-style)
- `packages.config` (removed)

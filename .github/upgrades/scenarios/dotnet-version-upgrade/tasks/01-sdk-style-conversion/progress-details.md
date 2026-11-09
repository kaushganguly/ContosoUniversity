# Progress — 01-sdk-style-conversion

> Executed manually (outside `start_task`/`complete_task`) because the Upgrade MCP's plan-parser
> was persistently failing — see `scenario-instructions.md` > "Execution Tooling Note".

## What changed

- Converted `ContosoUniversity.csproj` to SDK-style using `convert_project_to_sdk_style`
  (`Sdk="Microsoft.NET.Sdk.Web"`, still `TargetFramework=net48`).
- All 45 `packages.config` entries migrated to `<PackageReference>` items automatically by the
  tool.
- Deleted the now-redundant `packages.config` file.
- Preserved exclusion of `Services\LoggingService.cs` from compilation (it was not compiled in
  the original old-style csproj either — an orphaned/unused file; the tool's SDK-style globbing
  correctly re-excluded it via `<Compile Remove="Services\LoggingService.cs" />`).

## Validation

- Confirmed via file inspection that the project is SDK-style with `PackageReference` items and
  no remaining `ProjectTypeGuids`/`ToolsVersion`/`packages.config` reference.
- `dotnet restore` on `net48` (sanity check) fails with `NU1605` — a package downgrade conflict
  between `Microsoft.Extensions.Primitives` 3.1.32 (wants `System.Runtime.CompilerServices.Unsafe`
  >= 4.7.1) and the pinned `System.Runtime.CompilerServices.Unsafe` 4.5.3 from `packages.config`.
  This conflict is **pre-existing** in the original package version set (not introduced by the
  SDK-style conversion) and is resolved as part of Task 02, which replaces this entire package set
  with `10.0.14`-aligned versions. Not fixed here — would be wasted effort since every package
  version changes in the very next task.
- No test projects exist in this solution to run as a regression check.

## Outcome

Structural SDK-style conversion complete. Proceeding to Task 02 (TFM + ASP.NET Core migration).

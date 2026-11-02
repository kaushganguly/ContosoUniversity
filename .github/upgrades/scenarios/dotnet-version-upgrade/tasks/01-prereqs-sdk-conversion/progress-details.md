# Progress — 01-prereqs-sdk-conversion

## Summary

Converted `ContosoUniversity.csproj` from legacy (non-SDK-style) project format to SDK-style
(`Microsoft.NET.Sdk.Web`), migrating all 45 package references from `packages.config` to
`PackageReference`. Project remains on `net48` — no target-framework or API changes in this task.

## Files Modified

- `ContosoUniversity.csproj` — converted to SDK-style via `convert_project_to_sdk_style` tool,
  then hand-fixed post-conversion issues (see below)
- `packages.config` — removed (superseded by `PackageReference`)
- `.gitignore` — added (repo had none; excludes `bin/`, `obj/`, `.vs/`, etc.)

## Issues Found & Resolved

1. **Package downgrade error (NU1605)**: `System.Runtime.CompilerServices.Unsafe` was pinned at
   4.5.3 but a transitive dependency (`Microsoft.Extensions.Primitives` 3.1.32) required ≥4.7.1.
   Bumped the direct reference to 4.7.1.
2. **Duplicate assembly attributes (CS0579)**: SDK-style projects auto-generate
   `AssemblyInfo.cs` by default, conflicting with the existing `Properties/AssemblyInfo.cs`.
   Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`.
3. **Missing System.Web framework references**: the automatic conversion dropped the
   `System.Web`, `System.Web.Routing`, `System.Web.Abstractions`, `System.Drawing`,
   `System.EnterpriseServices`, etc. framework `<Reference>` items that the legacy project had.
   Restored them explicitly (framework assembly references aren't implied by
   `Microsoft.NET.Sdk.Web` the way they are for a classic non-SDK web project).
4. **`Microsoft.AspNet.Web.Optimization` PackageReference silently dropped**: the conversion
   tool omitted this package (flagged `NuGet.0001` incompatible in the assessment) from the
   generated `PackageReference` list, breaking the `System.Web.Optimization` compile
   references used by `BundleConfig.cs`/`Global.asax.cs`. Re-added the `PackageReference`
   explicitly (version pinned to the existing 1.1.3) purely to keep this task's net48 build
   green; it restores and builds successfully once re-added. This package — and the bundling
   code that depends on it — will be removed entirely in Task 02 (replaced with native
   `<script>`/`<link>` tags per the confirmed Unsupported Packages / bundling-replacement plan).
5. **`OutputType` incorrectly set to `Exe`**: the SDK-Web conversion defaulted to `Exe`
   (assuming a self-hosted ASP.NET Core app), but this project is still an IIS-hosted
   System.Web app at this stage. Reverted to `Library`. Will switch back to `Exe` in Task 02
   when the project becomes a self-hosted ASP.NET Core app with `Program.cs`.
6. **Stale legacy MSBuild target `CopySQLClientNativeBinaries`**: manually copied
   `Microsoft.Data.SqlClient.SNI.dll` from the old `packages\...` folder path, which no longer
   exists now that packages are restored via `PackageReference` (NuGet restores native SNI
   assets automatically for `PackageReference`-based projects). Removed the obsolete target.

## Build / Validation Results

```
dotnet build ContosoUniversity.csproj
...
Build succeeded.
    2 Warning(s)   (both NU1903 — known Microsoft.Data.SqlClient 2.1.4 vulnerability; deferred
                    to Task 02, where the package is upgraded alongside the EF Core bump)
    0 Error(s)
```

- Project builds successfully on `net48`, SDK-style, 0 errors.
- No leftover `packages.config`.
- `Done when` criteria for this task are met. The 2 NU1903 warnings are a pre-existing,
  known security issue (already flagged in assessment.md) that is explicitly in scope for
  Task 02 (package modernization / security fix), not this structural-only task — tracked
  there rather than suppressed here.

## Deferred to Task 02

- Remove `Microsoft.AspNet.Web.Optimization` and all `System.Web.Optimization` bundling code
  (replace with static `<script>`/`<link>` tags).
- Upgrade `Microsoft.Data.SqlClient` off the vulnerable 2.1.4 version.
- Full ASP.NET Core migration (Program.cs, routing, controllers, views, configuration, EF Core
  version bump, nullable reference types, binding redirect removal).

# Progress Details: 01-sdk-style-conversion

## Summary
Converted `ContosoUniversity.csproj` from the legacy non-SDK (`packages.config`) project
format to an SDK-style project as the first step toward the full .NET 10 / ASP.NET Core
migration performed in task 02.

## What changed
- Ran `convert_project_to_sdk_style` against `ContosoUniversity.csproj`, which:
  - Rewrote the project file to `Sdk="Microsoft.NET.Sdk.Web"`.
  - Added `PackageReference` items for all 45 packages previously listed in `packages.config`.
  - Removed the old non-SDK `<ItemGroup>`/`<Reference>` boilerplate for compiled files (now
    handled by SDK default globbing).
- Deleted `packages.config` (superseded by `PackageReference`).
- Noted (and later cleaned up in task 02) that the conversion tool introduced a few phantom
  `<Content Include>` entries pointing at files that don't exist on disk
  (`ROLE_SETUP_GUIDE.md`, `Uploads/TeachingMaterials/*`, `jquery-3.4.1.intellisense.js`) —
  these were removed when the `.csproj` was fully rewritten for net10.0 in task 02.

## Deviation from strict task sequencing (documented transparently)
Per the planning rules, SDK-style conversion and the TFM bump should normally be validated
as separate, independently-buildable steps. This repo's environment is Linux-only with no
.NET Framework runtime, so a standalone `net48` SDK-style build could not be meaningfully
validated here (MSBuild for `net48` web projects requires Visual Studio's
`Microsoft.WebApplication.targets`, which doesn't ship for Linux SDKs — a local stub file
was created at the SDK install path purely to unblock MSBuild evaluation for assessment/
conversion tooling, not for actual compilation).

Decision: the net48-SDK-style intermediate state was not build-validated on its own.
Validation was deferred to a single combined build at `net10.0` after task 02's full
ASP.NET Core rewrite (see task 03). This is a pragmatic adaptation to the sandbox, not a
sign-off that this step is risk-free in general — in a Windows/VS environment the
standard two-step validated sequence should be followed.

## Build/test results
- Not independently validated at `net48` (see deviation note above).
- Fully validated later as part of the combined `net10.0` build in task 03
  (0 errors, 0 warnings — see that task's progress-details.md).

## Issues resolved
- MSBuild could not evaluate the legacy web project on Linux (missing VS web targets) —
  worked around with an environment-level stub targets file (not part of the repo).
- Phantom `<Content Include>` entries from the conversion tool — removed during the
  net10.0 rewrite.

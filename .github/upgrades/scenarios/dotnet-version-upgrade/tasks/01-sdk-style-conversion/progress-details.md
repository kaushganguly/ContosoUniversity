# Progress — 01-sdk-style-conversion

## What changed

- `ContosoUniversity.csproj` converted from legacy (`ToolsVersion="15.0"`,
  `ProjectTypeGuids`, `Microsoft.WebApplication.targets` import) format to
  SDK-style (`Microsoft.NET.Sdk.Web`), via the `convert_project_to_sdk_style`
  tool, remaining on `net48`.
- All 45 `packages.config` entries migrated to `<PackageReference>` items;
  `packages.config` deleted.
- Manual fix-ups applied after the automated conversion (the tool over-trimmed
  framework assembly references that an `Microsoft.NET.Sdk.Web`/`net48` project
  still needs explicitly, unlike `Microsoft.NET.Sdk.Web` on modern .NET):
  - Re-added `<Reference>` items: `System.Data`, `System.Drawing`,
    `System.Web.DynamicData`, `System.Web.Entity`,
    `System.Web.ApplicationServices`, `System.Web.Extensions`, `System.Web`,
    `System.Web.Abstractions`, `System.Web.Routing`, `System.Xml`,
    `System.Web.Services`, `System.EnterpriseServices`, `System.Xml.Linq`,
    `System.Net.Http.WebRequest`
  - Re-added `<PackageReference Include="Microsoft.AspNet.Web.Optimization" Version="1.1.3" />`
    (the conversion tool dropped it; required until Task 02 replaces bundling)
  - Bumped `System.Runtime.CompilerServices.Unsafe` from `4.5.3` → `4.7.1` to
    resolve an `NU1605` package-downgrade error surfaced by
    `Microsoft.Extensions.Primitives 3.1.32`'s transitive requirement
    (not visible under `packages.config`, which doesn't do this resolution)
  - Set `<OutputType>Library</OutputType>` explicitly (SDK-style
    `Microsoft.NET.Sdk.Web` defaults to `Exe`, but this project has no `Main`
    yet — still `Global.asax`/IIS-hosted on `net48` at this stage)
  - Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` to avoid duplicate
    assembly attribute errors against the existing `Properties/AssemblyInfo.cs`
  - Removed the legacy `CopySQLClientNativeBinaries` post-build `Target`,
    which copied native SNI binaries from the old `packages\` folder path —
    obsolete under `PackageReference` (NuGet now places native assets directly
    under the build output via its own asset-copy mechanism)

## Validation

- `dotnet build ContosoUniversity.csproj -c Debug` → **Build succeeded**, still
  targeting `net48`, SDK-style format, `PackageReference`-only.
- Remaining warning: `NU1903` (`Microsoft.Data.SqlClient` 2.1.4 known
  vulnerability) — left as-is; resolving it is explicitly Task 02 scope
  (package upgrade to a patched version).

## Notes for Task 02

- `Microsoft.AspNet.Web.Optimization` package reference (re-added here to keep
  this task's build green) must be removed again once `BundleConfig.cs`
  bundling is replaced with static tags.
- `OutputType` will need to become `Exe` once `Program.cs` (ASP.NET Core
  minimal hosting) is introduced.

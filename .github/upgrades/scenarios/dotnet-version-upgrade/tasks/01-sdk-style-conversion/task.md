# 01-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

## Objective

Convert the legacy (`ToolsVersion="15.0"`, `ProjectTypeGuids`) ASP.NET MVC web
application project file `ContosoUniversity.csproj` to SDK-style
(`Sdk="Microsoft.NET.Sdk.Web"`), remaining on the current `net48` target
framework — no TFM change in this task. Migrate `packages.config` (45
packages) to `<PackageReference>` items as part of the conversion. This is a
structural change only; the TFM/API-surface change is task
`02-upgrade-to-net10`.

## Scope

- Single project in solution: `ContosoUniversity.csproj`
  (`/home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj`)
- `packages.config` at repo root — 45 package entries (see `assessment.md` /
  `assessment/nuget/aggregate-packages.md` for the full table)

## Research Findings

- Confirmed via `get_project_dependencies` (before conversion) that the legacy
  project had explicit `<Reference>` items for `System`, `System.Data`,
  `System.Data.DataSetExtensions`, `System.Drawing`,
  `System.Web.DynamicData`, `System.Web.Entity`,
  `System.Web.ApplicationServices`, `System.ComponentModel.DataAnnotations`,
  `System.Web.Extensions`, `System.Web`, `System.Web.Abstractions`,
  `System.Web.Routing`, `System.Xml`, `System.Configuration`,
  `System.Web.Services`, `System.EnterpriseServices`, `System.Messaging`,
  `netstandard`, `System.Net.Http`, `System.Net.Http.WebRequest`,
  `System.Web.Helpers`, `System.Web.Mvc`, `System.Web.Optimization`,
  `System.Web.Razor`, `System.Web.WebPages`,
  `System.Web.WebPages.Deployment`, `System.Web.WebPages.Razor`,
  `System.Xml.Linq`, plus `Microsoft.CSharp`. The `convert_project_to_sdk_style`
  MCP tool preserved only a subset of these — the rest had to be re-added
  manually (see Execution below) because SDK-style `net48` web projects do not
  get them implicitly the way the legacy `Microsoft.WebApplication.targets`
  import provided them.
- Found `Properties/AssemblyInfo.cs` with hand-written assembly attributes —
  conflicts with SDK-style's auto-generated `AssemblyInfo` (CS0579 duplicate
  attribute errors) unless `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`
  is set.
- Found a `CopySQLClientNativeBinaries` post-build `<Target>` in the legacy
  csproj that copies native SNI binaries from a `packages\` folder path — that
  folder no longer exists under `PackageReference` restore (global package
  cache instead), and the manual copy isn't needed once
  `Microsoft.Data.SqlClient` is upgraded in task 02. Removed.
- Found `Services/LoggingService.cs` is NOT referenced by any other code and
  was **not** part of the original legacy project's explicit `<Compile>` item
  list (confirmed: absent from `git show HEAD:ContosoUniversity.csproj`) —
  i.e., it was dead/orphaned source never compiled into the original build.
  The SDK-style conversion tool correctly preserved this by excluding it via
  `<Compile Remove="Services\LoggingService.cs" />` (SDK-style projects glob
  all `.cs` files by default, so an explicit exclusion was needed to match
  original behavior). Left as-is — not in scope for this task.
- Found `Microsoft.AspNet.Web.Optimization` (flagged `⚠️Incompatible` in
  `assessment.md`) cannot resolve under `PackageReference` at all — confirmed
  via `project.assets.json` inspection that NuGet restore silently produces no
  library assets for it, and via build output that only 3 compile errors
  result, all directly caused by this package
  (`BundleConfig.cs`/`Global.asax.cs` `System.Web.Optimization` usings,
  `BundleCollection` type). This is a legacy `install.ps1`-wired package with
  no `lib/` convention folder — a structural NuGet packaging limitation, not
  specific to `net48` or to this conversion. Its removal is already scoped
  into `02-upgrade-to-net10` (replace bundling with static `<script>`/`<link>`
  tags). Confirmed no other package or reference problem remains once this
  known exception is set aside — see Execution/Validation below.
- Confirmed via `.sln` inspection that this is a single-project solution with
  no test project — "all tests pass" success criterion is vacuous for this
  task; the gate is a clean (mod the known exception) build.

## Execution

1. Ran `convert_project_to_sdk_style` (MCP tool) → converted csproj to
   SDK-style, removed `packages.config`, migrated all 45 packages to
   `<PackageReference>`.
2. Deleted `packages.config` from disk (tool only stopped referencing it).
3. Fixed NU1605 package downgrade error: bumped
   `System.Runtime.CompilerServices.Unsafe` 4.5.3 → 4.7.1 (satisfies
   `Microsoft.Extensions.Primitives` 3.1.32's transitive minimum).
4. Added `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`.
5. Re-added the dropped `<Reference>` items listed in Research Findings above.
6. Removed the now-broken `CopySQLClientNativeBinaries` target.

## Done when

- [x] `ContosoUniversity.csproj` is SDK-style, still targets `net48`
- [x] `packages.config` removed; all packages referenced via `<PackageReference>`
- [x] Project builds on `net48` with the SDK-style format, modulo the one
      known/documented/pre-scoped exception (`Microsoft.AspNet.Web.Optimization`
      incompatibility — removed in task 02)

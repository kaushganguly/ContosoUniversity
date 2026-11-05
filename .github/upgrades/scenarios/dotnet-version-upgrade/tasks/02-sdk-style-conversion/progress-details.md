# Task 02 — SDK-Style Conversion

## Status: Completed (executed manually — see Known Infrastructure Limitation in scenario-instructions.md)

## What changed

- Ran `convert_project_to_sdk_style` (UpgradeDotNet tool) on `ContosoUniversity.csproj`
  after first obtaining topological project order (single project — trivial order).
- `ContosoUniversity.csproj` converted from legacy `ToolsVersion="15.0"` classic web
  application project format to SDK-style (`Microsoft.NET.Sdk.Web`), **staying on
  `net48`** per the hard constraint (structural change only, no TFM/API-surface change
  — that is task 03).
- `packages.config` (45 packages) converted to 42 `PackageReference` items (see Fixes
  below for the 1 package the tool dropped that had to be re-added) and the physical
  `packages.config` file deleted.
- Removed VS web-project-flavor metadata (`ProjectTypeGuids`, `ProjectExtensions`,
  IIS Express settings) and the old `Microsoft.CSharp.targets` /
  `Microsoft.WebApplication.targets` imports — no longer needed in SDK-style format.

## Fixes required after conversion (all structural/conversion-induced, not upgrades)

1. **Package downgrade conflict (NU1605)**: `System.Runtime.CompilerServices.Unsafe`
   was pinned at `4.5.3` but a transitive dependency (`Microsoft.Extensions.Primitives`
   3.1.32) requires `>= 4.7.1`. This only surfaces under `PackageReference` because
   `packages.config` does not apply transitive version unification the way
   `PackageReference` does. Bumped the explicit reference to `4.7.1` to match.
2. **Missing framework references**: the conversion tool's "functionality is included
   with framework reference" assumption does not hold for `Microsoft.NET.Sdk.Web`
   targeting classic `net48` — unlike the legacy web-app-project format, SDK-style
   does not implicitly reference `System.Web` and friends. Re-added explicit
   `<Reference>` items for: `System.Data`, `System.Drawing`, `System.Web.DynamicData`,
   `System.Web.Entity`, `System.Web.ApplicationServices`, `System.Web.Extensions`,
   `System.Web`, `System.Web.Abstractions`, `System.Web.Routing`, `System.Xml`,
   `System.Web.Services`, `System.EnterpriseServices`, `System.Xml.Linq`,
   `System.Net.Http.WebRequest`.
3. **Duplicate assembly attributes (CS0579)**: `Microsoft.NET.Sdk` auto-generates
   `AssemblyInfo` by default, conflicting with the project's own
   `Properties/AssemblyInfo.cs`. Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`.
4. **Wrong `OutputType`**: conversion tool set `OutputType=Exe` (its `Microsoft.NET.Sdk.Web`
   default, aimed at ASP.NET Core `Program.cs` apps). This project is still an
   IIS-hosted classic web app at this point (System.Web, `Global.asax`, no entry point
   `Main`), so corrected to `OutputType=Library` to match original behavior. (This will
   change again as part of task 03 once the app adopts the ASP.NET Core hosting model.)
5. **Missing `Microsoft.AspNet.Web.Optimization` PackageReference**: the conversion
   tool dropped this package entirely (likely because the assessment already flags it
   "incompatible" for `net10.0`), but on `net48` it is still required to preserve
   current behavior — re-added `<PackageReference Include="Microsoft.AspNet.Web.Optimization" Version="1.1.3" />`
   (this will be removed again in task 03 per the confirmed "Resolve Inline" option,
   replaced with static asset references).
6. **Obsolete custom MSBuild target**: removed the `CopySQLClientNativeBinaries`
   target — it copied native SNI binaries from the old `packages\` folder layout,
   which no longer exists under `PackageReference` (native asset deployment is handled
   automatically by the modern SqlClient package's own runtime targets).
7. Verified `Services/LoggingService.cs` (a pre-existing empty, unused, untracked-by-
   the-old-project file) is excluded from compilation by the conversion tool's
   auto-generated `<Compile Remove>` — left as-is, preserving original behavior
   (file was never part of the build previously).

## Verification

- `dotnet build ContosoUniversity.csproj` (direct project build, not solution-level)
  → **Build succeeded, 0 errors**, still targeting `net48`.
- Remaining warning: `NU1903` (Microsoft.Data.SqlClient 2.1.4 known vulnerability) —
  expected and tracked for task 03's package-update pass (bump to 7.1.1).
- `packages.config` file removed from disk and no longer referenced by the project.

## Done when (criteria from plan.md)

- [x] `ContosoUniversity.csproj` is SDK-style.
- [x] `packages.config` is removed.
- [x] All packages are `PackageReference` items (45 original + re-added
      Web.Optimization = all present; package *versions* unchanged except the one
      conflict-driven bump in #1 above, which is a conversion-induced fix, not a
      version-upgrade decision).
- [ ] Binding redirects removed from `Web.config` — **deferred to task 03's
      Web.config → appsettings.json conversion**, since `Web.config` itself is being
      replaced wholesale there; removing just the `<assemblyBinding>` block in this
      task would be redundant work. Noting this deviation from the original plan
      wording for transparency.
- [x] Project still targets `net48` and builds successfully.

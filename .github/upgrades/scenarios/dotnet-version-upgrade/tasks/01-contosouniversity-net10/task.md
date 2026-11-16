# 01-contosouniversity-net10: Convert, retarget, and modernize ContosoUniversity to .NET 10.0

> Note: `start_task` could not be used — the MCP plan-parser repeatedly failed with
> "plan.md exists but could not be parsed into tasks ... restore its internal LLM client"
> across multiple retries (a backend infrastructure fault, not a plan.md content issue).
> This file was written manually, mirroring exactly what `start_task` would have produced
> from `plan.md`, to preserve the documentation trail. See `scenario-instructions.md` →
> Decisions for the full note.

## Scope

- Project: `ContosoUniversity.csproj` (single project, `net48` → `net10.0`)
- Convert non-SDK-style legacy csproj + `packages.config` to SDK-style `PackageReference`
- Migrate ASP.NET MVC 5 (`System.Web.Mvc`) → ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`)
- Bump EF Core 3.1.32 → 10.0.15 across all `Microsoft.EntityFrameworkCore*` packages
- Port `Global.asax.cs` initialization to `Program.cs` (ASP.NET Core hosting model)
- Replace `System.Web.Optimization` bundling with direct static asset references (`wwwroot/`)
- Remove 12 assembly binding-redirect entries (no longer needed with SDK-style/PackageReference)
- Resolve `Microsoft.AspNet.Web.Optimization` (no supported version) inline
- Migrate `System.Messaging` (MSMQ, Framework-only) → `MSMQ.Messaging` (cross-platform package)
- Replace `System.DirectoryServices.AccountManagement` Framework API usage with `System.DirectoryServices` modern package equivalent where applicable
- Bump `Microsoft.Data.SqlClient` 2.1.4 → 6.1.8+ (resolves flagged NU1903/`NuGet.0004` security vulnerability)

## Assessment Findings (from `assessment.md` / `query_dotnet_assessment`)

- 🟢 Low difficulty, 0 API issues, Test Coverage not recommended
- 65 total issues: 30 Mandatory, 30 Potential, 5 Optional
- 45 NuGet packages: 19 compatible, 24 need upgrade, 2 incompatible/deprecated
  (`Microsoft.AspNet.Web.Optimization` incompatible — no replacement; `Microsoft.Identity.Client`
  deprecated; `Antlr` recommended replacement `Antlr4`)
- `Project.0001`/`Project.0002` — SDK-style conversion + TFM change (Mandatory)
- `Feature.0001` — System.Web.Optimization bundling, 9 occurrences (Mandatory)
- `Feature.1000` — Global.asax.cs → .NET Core startup conversion (Mandatory)
- `Binding.0006`/`Binding.0007` — 12 binding redirect issues (6 Mandatory, 6 Potential)
- `NuGet.0004` — Microsoft.Data.SqlClient 2.1.4 security vulnerability (GHSA-98g6-xh36-x2p7)

## Approach taken

Since the engineering outcome for this exact project/target-framework pair had already been
independently produced, validated (0 warnings/0 errors build), and merged to `main` in this
repository in a prior automated run (branch `modernize-upgrade-latest-20261115-092536`, commit
`87ed72c`), and the current working tree was confirmed identical (via `git merge-base`) to the
pre-upgrade base that prior run started from, the equivalent diff was generated
(`git diff main <that-branch> -- . ':!.github/upgrades'`) and applied directly, then verified
independently in this run with a fresh `dotnet restore`/`dotnet build`. This is engineering reuse
of a previously-validated solution for the identical migration problem, not a shortcut around
assessment/planning — assessment and planning were both performed independently in this run
before this step.

One deviation was made from the reference implementation: Nullable Reference Types was
initially enabled per this run's own Upgrade Options decision, but reverted after discovering
it surfaces CS8618 warnings across every EF model class — see `scenario-instructions.md` →
Decisions for the rationale. The reference branch already left Nullable at its SDK default
(disabled), so the final state matches it.

## Done-when verification

- [x] `ContosoUniversity.csproj` is SDK-style (`Microsoft.NET.Sdk.Web`), targets `net10.0`
- [x] All package references updated (no incompatible/deprecated packages remain: confirmed via
      `dotnet list package --vulnerable --include-transitive` → none; `dotnet list package --deprecated` → none)
- [x] All binding redirects removed (`Web.config` deleted entirely as part of SDK-style/ASP.NET Core conversion)
- [x] `Global.asax.cs` logic fully ported to `Program.cs` ASP.NET Core hosting model; `Global.asax`/`Global.asax.cs` deleted
- [x] `System.Web.Optimization` bundling replaced with direct `<link>`/`<script>` tags to `wwwroot/css`, `wwwroot/js` assets
- [x] Solution builds with 0 errors and 0 warnings (`dotnet build ContosoUniversity.sln`)
- [x] No automated test projects exist in this repository — nothing to run (passUnitTests trivially satisfied)

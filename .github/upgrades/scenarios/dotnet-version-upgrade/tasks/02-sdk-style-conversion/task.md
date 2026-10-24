# Task 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

## Research

- `convert_project_to_sdk_style` (the dedicated MCP tool, per `converting-to-sdk-style` skill)
  cannot run in this environment: it loads the project through MSBuild, which requires
  `Microsoft.WebApplication.targets` (a Visual Studio component absent on this Linux
  agent) — the exact same blocker seen with `get_dotnet_upgrade_options` and
  `generate_dotnet_upgrade_assessment`. Converting by hand is the only option here.
- **Adaptation**: the All-at-Once strategy's adaptation rule for small solutions ("For
  very small solutions (1-2 projects), merge prerequisites + conversion + upgrade into
  a single task") applies — this is a 1-project solution. A structurally SDK-style but
  still-`net48`-with-`System.Web` intermediate milestone has no independent validation
  value here (it cannot build cleanly without the same VS web-targets import, and
  cannot be hosted either way), so the structural conversion (this task) and the
  TFM/hosting migration (task 03) are executed together in one continuous pass, writing
  directly to the final SDK-style `net10.0`/`Microsoft.NET.Sdk.Web` project file. The
  plan's two-task breakdown is preserved for reporting/traceability.
- Legacy `ContosoUniversity.csproj` had 30 explicit `<Compile Include>` and 53
  `<Content Include>` entries — all superseded by SDK-style implicit globbing, so no
  manual item-by-item porting is needed (implicit globs pick up every `.cs` under the
  project automatically; static content moves to `wwwroot/` in task 03).
- All 44 `packages.config` entries reviewed against the assessment's package-action
  table (see `assessment.md`) before writing final `<PackageReference>` items.

## Outcome

Performed together with task 03 — see `tasks/03-aspnet-core-migration/progress-details.md`
for the final `ContosoUniversity.csproj` content and package list. `packages.config` was
deleted; project format is SDK-style (`<Project Sdk="Microsoft.NET.Sdk.Web">`).

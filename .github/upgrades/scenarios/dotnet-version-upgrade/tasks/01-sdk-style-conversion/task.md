# Task 01-sdk-style-conversion

> Note: `start_task` could not be used — the Upgrade MCP's plan parser is
> persistently failing ("plan.md exists but could not be parsed into tasks" /
> "restore its internal LLM client") even against a plan.md format known to
> have parsed successfully in a prior session. Retried across ~3 minutes with
> no recovery. Proceeding with direct execution per Automatic flow mode and
> the user's explicit instruction not to pause; this file substitutes for the
> tool-managed task.md so the audit trail is preserved.

**Convert ContosoUniversity.csproj to SDK-style format (on current TFM)**

Convert the legacy (`ToolsVersion="15.0"`) project file to SDK-style
(`Microsoft.NET.Sdk.Web`), on the current `net48` target framework — no TFM
change in this task. Migrate `packages.config` package references to
`<PackageReference>` items as part of the conversion. Remove legacy web-project
MSBuild imports (`Microsoft.WebApplication.targets`) and IIS Express /
`ProjectTypeGuids` scaffolding that SDK-style projects don't need.

Tool to use: `convert_project_to_sdk_style`.

**Done when**:
- `ContosoUniversity.csproj` is SDK-style, still targets `net48`
- `packages.config` removed; all packages referenced via `<PackageReference>`
- Project builds on `net48` with the SDK-style format (sanity check before TFM change)

# Task 01-sdk-style-conversion

Convert ContosoUniversity.csproj from legacy non-SDK-style to SDK-style, migrating
packages.config to PackageReference. Stays on net48 (structural change only).

## Note on tooling
`start_task`/`complete_task` MCP calls are failing with a persistent plan-parser
backend error ("could not be parsed into tasks... restore its internal LLM client")
even after repeated retries with backoff (up to 2 minutes). This task folder and
progress file are maintained manually to preserve the same traceability while the
actual migration work proceeds directly, per Automatic-mode instruction to never
block on infrastructure issues that cannot be resolved from this session.

## Research
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Non-SDK style (ToolsVersion="15.0"), packages.config present, 45 packages.
- Environment note: Linux build agent lacks Microsoft.WebApplication.targets (VS-only).
  A minimal stub was created at
  /usr/share/dotnet/sdk/11.0.100/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets
  so MSBuild can evaluate the legacy project for tooling purposes (assessment, conversion).

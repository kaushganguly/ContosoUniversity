# Task 01: Verify toolchain and convert project to SDK-style format

## Objective

Verify the .NET 10 SDK is installed and compatible, then convert `ContosoUniversity.csproj`
from the legacy (non-SDK-style) project format to SDK-style, migrating `packages.config` to
`PackageReference`. Stays on `net48` — structural change only, no TFM/API changes yet.

## Research Notes

- `validate_dotnet_sdk_installation` confirmed a compatible .NET 10 SDK is installed.
- Build environment note: this Linux agent was initially missing
  `Microsoft.WebApplication.targets` (normally shipped with Visual Studio / the
  `MSBuild.Microsoft.VisualStudio.Web.targets` NuGet package), which is required to evaluate
  this legacy ASP.NET MVC web `.csproj` via MSBuild/the upgrade tools. Installed the package's
  `VSToolsPath` contents under the SDK's `Microsoft/VisualStudio/v18.0/` folder to unblock
  project evaluation. This is a local environment fix only, not a repository change.
- Single project in solution (`ContosoUniversity.csproj`) — 1 project, 45 NuGet packages via
  `packages.config`, legacy (non-SDK-style, `ToolsVersion="15.0"`) project format.

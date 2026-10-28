# Configuration & Externalized Settings Inventory

The application has configuration in Web.config and the legacy MSBuild project file, with one runtime profile and no detected external secret provider. Runtime and resource settings are primarily fixed in project/configuration files.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Runtime configuration | `Web.config` | Connection string, application settings, compilation and request settings, assembly redirects |
| Views/Web.config | Runtime view configuration | `Views/Web.config` | Razor view configuration |
| ContosoUniversity.csproj | Build configuration | `ContosoUniversity.csproj` | .NET Framework target, Debug/Release configurations, references and build properties |
| packages.config | Dependency configuration | `packages.config` | NuGet package versions |
| ContosoUniversity.sln | Solution configuration | `ContosoUniversity.sln` | Solution and project configuration mappings |

No external configuration server, environment-specific configuration file, container configuration, or secret store reference was detected.

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug` configuration | Development build with symbols and unoptimized output | `DEBUG;TRACE` compilation symbols |
| Release | MSBuild `Release` configuration | Optimized release build with PDB-only debug information | `TRACE` compilation symbol |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | Single Web.config; no environment profile detected | `Web.config` | One LocalDB connection, MVC settings, notification queue path, request limits |

## Properties Inventory

### ContosoUniversity

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `DefaultConnection` | SQL Server LocalDB `ContosoUniversityNoAuthEFCore`; integrated security and multiple active result sets | Default | `Web.config` connectionStrings |
| `webpages:Version` | `3.0.0.0` | Default | `Web.config` appSettings |
| `webpages:Enabled` | `false` | Default | `Web.config` appSettings |
| `ClientValidationEnabled` | `true` | Default | `Web.config` appSettings |
| `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` appSettings |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config` appSettings |
| Compilation target | .NET Framework `4.8`; debug enabled in Web.config | Default | `Web.config` system.web |
| `maxRequestLength` | `10240` KB | Default | `Web.config` httpRuntime |
| `executionTimeout` | `3600` seconds | Default | `Web.config` httpRuntime |
| `maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` requestFiltering |

No environment-variable placeholders or property override chain was detected.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8; hosted by IIS/IIS Express | Not specified | Not specified |

No JVM parameters, container resource allocations, or scaling configuration were found.

## Startup Dependency Chain

1. ASP.NET application startup registers MVC areas, filters, routes, and bundles.
2. Startup creates the EF Core context and calls `EnsureCreated`, then seeds sample records if no students are present.
3. MSMQ notification queue existence is checked and the queue is created lazily when `NotificationService` is constructed; no readiness wait or explicit startup timeout is configured.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| None detected | — | No password, API key, or external secret reference found |

The database connection uses integrated security and contains no embedded password or token.

### Secrets Provisioning Workflow

No secret manager, environment-based secret injection, managed identity, or credential provisioning workflow was identified. Database access relies on the execution identity and must be configured by the host environment.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature flag framework or conditional runtime feature settings found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj` and `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| EF Core SQL Server provider | 3.1.32 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| MSBuild project format | Legacy non-SDK-style | `ContosoUniversity.csproj` |

# Configuration & Externalized Settings Inventory

Configuration is primarily stored in Web.config and the legacy MSBuild project file, with Debug and Release build configurations. No external secret store, environment-specific configuration files, or feature-flag framework was identified.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Runtime configuration | `Web.config` | Contains app settings, the default database connection, and ASP.NET runtime settings |
| Project file | Build and development-server configuration | `ContosoUniversity.csproj` | Legacy MSBuild format; targets .NET Framework 4.8 |
| Package manifest | Dependency configuration | `packages.config` | Declares 45 NuGet packages |
| Startup and MVC setup | Application startup | `Global.asax.cs`, `App_Start/` | Registers areas, filters, routes, bundles, and initializes the database |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug` configuration | Development build with `DEBUG;TRACE` symbols | No profile-specific packages identified |
| Release | MSBuild `Release` configuration | Optimized production build | No profile-specific packages identified |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | No environment-specific profile found | `Web.config` | LocalDB connection and notification queue path |

## Properties Inventory

| Service | Property Key | Default | Profiles | Source |
|---|---|---|---|---|
| ContosoUniversity | `DefaultConnection` | LocalDB database with integrated security | Default | `Web.config` connectionStrings |
| ContosoUniversity | `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config` appSettings; code fallback in `NotificationService` |
| ContosoUniversity | `webpages:Version` | `3.0.0.0` | Default | `Web.config` appSettings |
| ContosoUniversity | `webpages:Enabled` | `false` | Default | `Web.config` appSettings |
| ContosoUniversity | `ClientValidationEnabled` | `true` | Default | `Web.config` appSettings |
| ContosoUniversity | `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` appSettings |
| ContosoUniversity | `targetFramework` | `4.8` | Default | `Web.config` |

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | No JVM or application runtime parameters specified | Not specified | Not specified |

## Startup Dependency Chain

1. ASP.NET invokes `Application_Start` in `Global.asax.cs`.
2. The application registers MVC areas, global filters, routes, and bundles.
3. Startup creates a `SchoolContext`, calls `EnsureCreated`, and seeds initial records if no students are present.
4. Controllers instantiate `NotificationService`, which uses the configured MSMQ queue path.

No health-check readiness probes or explicit database startup wait policy were found.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| None detected | — | No hard-coded password or cryptographic key found; database connection uses integrated security |

### Secrets Provisioning Workflow

No Key Vault, Vault, AWS Secrets Manager, encrypted settings, or deployment secret-provisioning workflow was identified. The database uses integrated security, and the MSMQ path is a non-secret application setting.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature-flag framework or toggle configuration found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`, `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| ASP.NET Razor and WebPages | 3.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| MSBuild project format | Non-SDK-style | `ContosoUniversity.csproj` |

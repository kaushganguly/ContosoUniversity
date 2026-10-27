# Configuration & Externalized Settings Inventory

The application has a centralized `Web.config`, a view-specific configuration file, and legacy project/package configuration. There are no named runtime profiles or external secret-store integrations in the repository.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Runtime configuration | `Web.config` | Connection string, application settings, request limits, runtime and binding redirects |
| Views Web.config | Runtime configuration | `Views/Web.config` | Razor/WebPages configuration |
| Project file | Build configuration | `ContosoUniversity.csproj` | Target framework, Debug/Release settings, IIS Express development URL |
| NuGet packages | Dependency configuration | `packages.config` | Package versions and target metadata |
| IIS Express project profile | Development host setting | `ContosoUniversity.csproj` | Local development URL is HTTPS on port 44300 |

No appsettings files, environment variable templates, Docker/Kubernetes manifests, external configuration repositories, or secret-store references were found.

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug|AnyCPU` | Local debugging; symbols enabled, optimization disabled, `DEBUG;TRACE` constants | Same package set as Release |
| Release | MSBuild `Release|AnyCPU` | Optimized build with `TRACE` constant | Same package set as Debug |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | No environment-specific profile mechanism identified | `Web.config` | LocalDB connection, application settings, request limits |
| IIS Express development | Project-level launch setting | `ContosoUniversity.csproj` | `https://localhost:44300/` |

## Properties Inventory

| Service | Property Key | Default | Profiles | Source |
|---|---|---|---|---|
| ContosoUniversity | `connectionStrings/DefaultConnection` | LocalDB `MSSQLLocalDB`, database `ContosoUniversityNoAuthEFCore`, integrated security, MARS enabled | Default | `Web.config` |
| ContosoUniversity | `webpages:Version` | `3.0.0.0` | Default | `Web.config` |
| ContosoUniversity | `webpages:Enabled` | `false` | Default | `Web.config` |
| ContosoUniversity | `ClientValidationEnabled` | `true` | Default | `Web.config` |
| ContosoUniversity | `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` |
| ContosoUniversity | `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config` |
| ContosoUniversity | `compilation/debug` | `true` | Default | `Web.config` |
| ContosoUniversity | `compilation/targetFramework` | `4.8` | Default | `Web.config` |
| ContosoUniversity | `httpRuntime/maxRequestLength` | `10240` KB | Default | `Web.config` |
| ContosoUniversity | `httpRuntime/executionTimeout` | `3600` seconds | Default | `Web.config` |
| ContosoUniversity | `requestFiltering/requestLimits/maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` |

`Web.config` includes assembly binding redirects for MVC, Newtonsoft.Json, EF Core-related dependencies, and System.* packages.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8 hosted by IIS Express for local development; no custom startup arguments found | Not specified | Not specified |
| SQL Server LocalDB | Local database instance | Not specified | One local instance in the configured connection |
| MSMQ | Windows Message Queuing service | Not specified | One local private queue configured |

## Startup Dependency Chain

1. IIS/IIS Express starts the ASP.NET application.
2. `Application_Start` registers MVC routes, filters, and bundles.
3. Startup creates a `SchoolContext` from `DefaultConnection` and initializes/seeds LocalDB.
4. Controllers instantiate `NotificationService`, which uses or creates the configured MSMQ private queue when the controller is constructed.

The repository does not define health probes, explicit wait scripts, or startup timeout policies.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `DefaultConnection` | Database connection | LocalDB integrated security; no password is embedded |
| `NotificationQueuePath` | Queue identifier | Non-secret local queue path |

No hard-coded passwords, API keys, cryptographic keys, or secret-store references were identified in the application configuration.

### Secrets Provisioning Workflow

No secret provisioning workflow is configured. The database uses integrated Windows security for LocalDB, and the notification queue path is a non-secret application setting. No managed identity, service principal, Key Vault, Vault, or cloud secret binding is present.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None identified | Not applicable | No feature-flag framework or conditional feature configuration found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| IIS Express | Development profile; exact version not pinned | `ContosoUniversity.csproj` |
| Build system | MSBuild legacy project format | `ContosoUniversity.csproj` |

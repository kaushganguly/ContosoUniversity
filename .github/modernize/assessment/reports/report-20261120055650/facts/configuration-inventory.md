# Configuration & Externalized Settings Inventory

Configuration is concentrated in `Web.config`, the legacy project file, and NuGet package metadata. No environment-specific configuration profiles or external secret provider were detected.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web configuration | Runtime XML | `Web.config` | Connection string, application settings, compilation/runtime limits, and assembly redirects |
| Project file | Build configuration | `ContosoUniversity.csproj` | Targets .NET Framework 4.8 and declares build configuration |
| NuGet package list | Dependency configuration | `packages.config` | 45 pinned package versions |
| Razor configuration | Runtime XML | `Views/Web.config` | View-specific ASP.NET configuration |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild configuration | Local/debug build; `Web.config` enables compilation debugging | Standard project references |
| Release | MSBuild configuration | Release build | No distinct dependency set found |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | IIS/IIS Express host settings | `Web.config` | No Development/Production-specific config files detected |

## Properties Inventory

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `DefaultConnection` | LocalDB integrated-security connection | Default | `Web.config` connection string |
| `webpages:Version` | `3.0.0.0` | Default | `Web.config` |
| `webpages:Enabled` | `false` | Default | `Web.config` |
| `ClientValidationEnabled` | `true` | Default | `Web.config` |
| `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config`; read by `NotificationService` |
| `compilation.debug` | `true` | Default | `Web.config` |
| `compilation.targetFramework` | `4.8` | Default | `Web.config` |
| `httpRuntime.targetFramework` | `4.8` | Default | `Web.config` |
| `httpRuntime.maxRequestLength` | `10240` KB | Default | `Web.config` |
| `httpRuntime.executionTimeout` | `3600` seconds | Default | `Web.config` |
| `requestLimits.maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` |

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | IIS/IIS Express; no custom startup arguments detected | Not specified | Not specified |

## Startup Dependency Chain

1. IIS/IIS Express starts the web application.
2. `Application_Start` registers MVC areas, filters, routes, and bundles.
3. Startup creates the configured `SchoolContext`, invokes `DbInitializer`, and ensures/seeds the LocalDB database.
4. Each MVC controller instance creates its own `SchoolContext` and `NotificationService`; notification service initialization may create the configured MSMQ queue.

No readiness probe or explicit startup retry mechanism was detected.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| None detected | — | The configured LocalDB connection uses integrated security and contains no password |

### Secrets Provisioning Workflow

No external secret store, environment-variable secret injection, managed identity, or encrypted configuration workflow was found. The current connection uses the hosting process identity for LocalDB integrated security.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | — |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`, `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` and `ContosoUniversity.csproj` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| Build configurations | Debug, Release | `ContosoUniversity.csproj` |

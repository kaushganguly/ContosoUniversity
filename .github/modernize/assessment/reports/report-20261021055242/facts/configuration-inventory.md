# Configuration & Externalized Settings Inventory

The application has a small configuration footprint centered on `Web.config`, with project/build settings in the legacy MSBuild project file. No environment-specific configuration files or external secret store integrations were found.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Application and runtime settings | `Web.config` | Connection string, app settings, ASP.NET runtime and request limits |
| Views Web.config | Razor view settings | `Views/Web.config` | View engine configuration |
| Project file | Build and IIS Express settings | `ContosoUniversity.csproj` | Target framework, build configurations, local IIS Express settings |
| Packages config | NuGet package versions | `packages.config` | Declared package versions |
| Startup registration | Application startup settings | `App_Start/*.cs`, `Global.asax.cs` | Route, filter, bundle registration and database initialization |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug` configuration | Debug symbols and unoptimized development build | Defines `DEBUG;TRACE` |
| Release | MSBuild `Release` configuration | Optimized release build | Defines `TRACE` |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | No environment-specific selector found | `Web.config` | LocalDB connection, queue path, ASP.NET runtime settings |
| IIS Express development | Project launch properties | `ContosoUniversity.csproj` | Local URL `https://localhost:44300/`; Windows authentication enabled, anonymous authentication disabled |

## Properties Inventory

### ContosoUniversity

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `DefaultConnection` | LocalDB database, integrated security, MARS enabled | Default | `Web.config` connectionStrings |
| `webpages:Version` | `3.0.0.0` | Default | `Web.config` appSettings |
| `webpages:Enabled` | `false` | Default | `Web.config` appSettings |
| `ClientValidationEnabled` | `true` | Default | `Web.config` appSettings |
| `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` appSettings |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default; same fallback in service code | `Web.config` appSettings |
| `compilation.debug` | `true` | Default | `Web.config` system.web |
| `compilation.targetFramework` | `4.8` | Default | `Web.config` system.web |
| `httpRuntime.maxRequestLength` | `10240` KB | Default | `Web.config` system.web |
| `httpRuntime.executionTimeout` | `3600` seconds | Default | `Web.config` system.web |
| `requestLimits.maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` system.webServer |

No external environment-variable placeholders or configuration server references were found.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | ASP.NET on .NET Framework 4.8; IIS Express local URL is configured | Not specified | Not specified |

No explicit heap, CPU, instance scaling, or resource limit settings were found.

## Startup Dependency Chain

1. ASP.NET invokes `Application_Start` in `Global.asax.cs`.
2. The app registers areas, global filters, MVC routes, and bundles.
3. It reads `DefaultConnection`, configures SQL Server in `SchoolContext`, and calls `DbInitializer`.
4. `DbInitializer` calls `EnsureCreated`, then seeds records if there are no students.

No separate readiness probe or dependency wait mechanism is configured.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `DefaultConnection` | Local database connection | Uses Windows integrated security; no password value is stored |

### Secrets Provisioning Workflow

No Key Vault, Vault, cloud secret manager, encrypted configuration, or deployment provisioning workflow was found. The only connection string is for LocalDB and relies on the current Windows identity.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None identified | — | No feature-flag framework or conditional application feature settings were found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`, `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| MSBuild project format | Legacy non-SDK style | `ContosoUniversity.csproj` |
| IIS Express | Port 44300 local | `ContosoUniversity.csproj` |

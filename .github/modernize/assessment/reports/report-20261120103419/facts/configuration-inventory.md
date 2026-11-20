# Configuration & Externalized Settings Inventory

Configuration is held primarily in `Web.config` and the legacy MSBuild project. There are no environment-specific application settings files, external configuration service, or secret-store integration.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Runtime and application settings | `Web.config` | Connection string, app settings, ASP.NET runtime limits, IIS request limits, and binding redirects |
| Web.Debug.config | Build transform | `Web.Debug.config` | Debug configuration transform |
| Web.Release.config | Build transform | `Web.Release.config` | Release configuration transform |
| ContosoUniversity.csproj | MSBuild and IIS Express settings | `ContosoUniversity.csproj` | Target framework, build configurations, references, ports, and Windows authentication settings |
| packages.config | NuGet package manifest | `packages.config` | Pinned package versions for the legacy project |
| Solution | Project composition | `ContosoUniversity.sln` | Contains the ContosoUniversity web project |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug` configuration | Debug symbols, no optimization, `DEBUG;TRACE` constants, output to `bin\` | Legacy Web Application targets |
| Release | MSBuild `Release` configuration | PDB-only symbols, optimization, `TRACE` constant, output to `bin\` | Legacy Web Application targets |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | IIS / IIS Express application configuration | `Web.config` | No `Web.config` transforms are wired to named runtime environments |

No `appsettings.{Environment}.json`, ASP.NET Core environment selector, or profile-specific database configuration was found.

## Properties Inventory

### ContosoUniversity

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `connectionStrings:DefaultConnection` | LocalDB `MSSQLLocalDB`; database `ContosoUniversityNoAuthEFCore`; integrated security; multiple active result sets | Default | `Web.config` |
| `appSettings:webpages:Version` | `3.0.0.0` | Default | `Web.config` |
| `appSettings:webpages:Enabled` | `false` | Default | `Web.config` |
| `appSettings:ClientValidationEnabled` | `true` | Default | `Web.config` |
| `appSettings:UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` |
| `appSettings:NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config`; code uses the same fallback |
| `system.web:compilation.debug` | `true` | Default | `Web.config` |
| `system.web:compilation.targetFramework` | `4.8` | Default | `Web.config` |
| `system.web:httpRuntime.targetFramework` | `4.8` | Default | `Web.config` |
| `system.web:httpRuntime.maxRequestLength` | `10240` KB | Default | `Web.config` |
| `system.web:httpRuntime.executionTimeout` | `3600` seconds | Default | `Web.config` |
| `system.webServer:requestFiltering.requestLimits.maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` |
| `system.webServer:validation.validateIntegratedModeConfiguration` | `false` | Default | `Web.config` |
| `runtime:assemblyBinding` | Binding redirects for MVC, WebPages, Newtonsoft.Json, EF Core support packages, and related libraries | Default | `Web.config` |
| `VisualStudioVersion` | `10.0` when unset | Build | `ContosoUniversity.csproj` |
| `DevelopmentServerPort` / `IISUrl` | `58801` / `https://localhost:44300/` | IIS Express | `ContosoUniversity.csproj` |
| `IISExpressAnonymousAuthentication` / `IISExpressWindowsAuthentication` | `disabled` / `enabled` | IIS Express | `ContosoUniversity.csproj` |

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8; ASP.NET runtime request timeout is 3600 seconds | Not specified | Not specified |

IIS Express is configured with HTTP port 58801 and HTTPS URL port 44300 in the project file. No CPU or memory limits are defined.

## Startup Dependency Chain

1. ASP.NET starts the application and registers areas, filters, routes, and bundles.
2. `Application_Start` initializes the database through `SchoolContext` and `DbInitializer`; SQL Server LocalDB must be available.
3. When a controller is constructed, `BaseController` opens its context and `NotificationService` checks or creates the configured MSMQ queue.

No readiness probe, startup wait policy, or queue health endpoint was found.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `DefaultConnection` | SQL connection | LocalDB uses Windows integrated security; no password is stored |

### Secrets Provisioning Workflow

No application secret provisioning workflow or external secret store is configured. LocalDB authentication uses the running Windows identity; deployments must supply protected database credentials and access policies through their hosting environment if the database changes.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature-flag framework or application toggles found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj` and `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` and project references |
| Entity Framework Core | 3.1.32 | `packages.config` and project references |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| MSBuild project format | Legacy, ToolsVersion 15.0 | `ContosoUniversity.csproj` |

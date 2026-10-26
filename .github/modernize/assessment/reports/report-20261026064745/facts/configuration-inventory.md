# Configuration & Externalized Settings Inventory

The application has one primary runtime configuration source (`Web.config`) and MSBuild configuration in the legacy project file. No environment-specific configuration files, external configuration service, or secrets provider were found.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| ASP.NET runtime configuration | XML | `Web.config` | Contains connection string, app settings, runtime settings, and request limits |
| Build and IIS Express settings | MSBuild XML | `ContosoUniversity.csproj` | Defines .NET Framework target, Debug/Release properties, and development server ports |
| NuGet package declarations | XML | `packages.config` | Pins package versions |
| MVC route registration | C# | `App_Start/RouteConfig.cs` | Defines the default controller/action/id route |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | Selected by MSBuild configuration; default when unspecified | Builds with symbols, no optimization, `DEBUG;TRACE` | Legacy .NET Framework web project |
| Release | Selected by MSBuild configuration | Builds optimized output with `TRACE` | Same package set as Debug |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | ASP.NET application configuration | `Web.config` | LocalDB connection and private MSMQ queue path |
| Development / IIS Express | Visual Studio web project settings | `ContosoUniversity.csproj`, `Web.config` | IIS Express port 58801; SSL URL `https://localhost:44300/` |

No `Web.Debug.config` or `Web.Release.config` transform is listed as a runtime override; no environment-specific configuration profile was detected.

## Properties Inventory

### ContosoUniversity

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `DefaultConnection` | LocalDB `MSSQLLocalDB`, database `ContosoUniversityNoAuthEFCore`, integrated security enabled | Default | `Web.config` connection string |
| `webpages:Version` | `3.0.0.0` | Default | `Web.config` app setting |
| `webpages:Enabled` | `false` | Default | `Web.config` app setting |
| `ClientValidationEnabled` | `true` | Default | `Web.config` app setting |
| `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` app setting |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default; `NotificationService` uses the same fallback if absent | `Web.config` app setting |
| `compilation debug` | `true` | Default | `Web.config` system.web compilation |
| `compilation targetFramework` | `4.8` | Default | `Web.config` system.web compilation |
| `httpRuntime targetFramework` | `4.8` | Default | `Web.config` system.web runtime |
| `httpRuntime maxRequestLength` | `10240` KB | Default | `Web.config` system.web runtime |
| `httpRuntime executionTimeout` | `3600` seconds | Default | `Web.config` system.web runtime |
| `requestLimits maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` request filtering |

No environment-variable property placeholders were found. The database connection uses integrated security and contains no password.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | ASP.NET on .NET Framework 4.8; IIS Express development server | Not specified | Not specified |
| SQL Server LocalDB | Local machine SQL Server LocalDB instance | Not specified | One configured local database |
| MSMQ | Windows Message Queuing private queue | Not specified | One local queue |

No JVM parameters, container resource settings, or application-level process limits were found.

## Startup Dependency Chain

1. IIS/IIS Express loads the ASP.NET application and runs `Application_Start`.
2. MVC routes, global filters, and bundles are registered.
3. The app creates an EF Core context and initializes SQL Server LocalDB; successful database access is required for initialization.
4. `DbInitializer` ensures the schema exists and conditionally seeds sample records.
5. Notification queue access is initialized when a controller constructs `NotificationService`; the queue is created if it does not already exist.

No readiness checks, explicit startup retries, or health probes were found.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `DefaultConnection` | Database connection | LocalDB with integrated security; no embedded password or credential |
| `NotificationQueuePath` | Messaging configuration | Local private queue path; not a secret |

No API keys, passwords, secret references, encryption settings, or external secret-store integration were detected.

### Secrets Provisioning Workflow

No secret provisioning workflow is configured. Database access relies on the Windows identity through integrated security, and the MSMQ path is a non-secret application setting. No managed identity, service principal, vault, or deployment-time secret binding is documented in the project configuration.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature-flag framework or conditional feature configuration found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`, `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config`, project references |
| Entity Framework Core | 3.1.32 | `packages.config`, project references |
| EF Core SQL Server provider | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| .NET build | MSBuild legacy project format | `ContosoUniversity.csproj` |
| IIS Express | Project-configured development host | `ContosoUniversity.csproj` |

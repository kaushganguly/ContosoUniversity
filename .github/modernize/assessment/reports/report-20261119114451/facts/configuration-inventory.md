# Configuration & Externalized Settings Inventory

The application’s configuration is concentrated in `Web.config`, `packages.config`, and the legacy project file. No environment-specific configuration files, external configuration service, or secret-store integration was identified.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web.config | Runtime configuration | `Web.config` | Connection string, application settings, request limits, framework settings, and binding redirects |
| packages.config | Dependency configuration | `packages.config` | Declares NuGet package versions for the .NET Framework project |
| ContosoUniversity.csproj | Build configuration | `ContosoUniversity.csproj` | Legacy MSBuild project and target framework |
| AssemblyInfo.cs | Assembly metadata | `Properties/AssemblyInfo.cs` | Assembly and file versions are 1.0.0.0 |
| README.md | Setup documentation | `README.md` | Documents LocalDB and MSMQ prerequisites |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | Visual Studio/MSBuild `Debug` configuration | Development build; `Web.config` enables compilation debugging | No profile-specific package changes identified |
| Release | Visual Studio/MSBuild `Release` configuration | Release build | No profile-specific package changes identified |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | ASP.NET application configuration; no environment variable/profile selector found | `Web.config` | LocalDB connection, notification queue path, request limits, and MVC validation settings |

No `appsettings.{Environment}.json`, launch settings, or alternate runtime-profile configuration was found.

## Properties Inventory

### ContosoUniversity

| Property Key | Default | Profiles | Source |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | LocalDB database `ContosoUniversityNoAuthEFCore`; integrated security; multiple active result sets enabled | Default | `Web.config` |
| `webpages:Version` | `3.0.0.0` | Default | `Web.config` |
| `webpages:Enabled` | `false` | Default | `Web.config` |
| `ClientValidationEnabled` | `true` | Default | `Web.config` |
| `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | Default | `Web.config` |
| `system.web/compilation.debug` | `true` | Default | `Web.config` |
| `system.web/compilation.targetFramework` | `4.8` | Default | `Web.config` |
| `system.web/httpRuntime.targetFramework` | `4.8` | Default | `Web.config` |
| `system.web/httpRuntime.maxRequestLength` | `10240` KB | Default | `Web.config` |
| `system.web/httpRuntime.executionTimeout` | `3600` seconds | Default | `Web.config` |
| `system.webServer/security/requestFiltering/requestLimits.maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` |
| `runtime/assemblyBinding` | Binding redirects for declared assemblies | Default | `Web.config` |

No environment-variable placeholders or property override chains were identified.

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | ASP.NET Framework target 4.8; max request body 10 MB; request execution timeout 3600 seconds | Not specified | Not specified |

No container, cloud deployment, heap, CPU, or instance-scaling settings were found.

## Startup Dependency Chain

1. IIS/IIS Express loads the ASP.NET application.
2. `Application_Start` registers MVC areas, filters, routes, and bundles.
3. Application startup creates a `SchoolContext` and initializes/seeds the LocalDB database.
4. Each MVC controller constructs a `NotificationService`, which verifies or creates the configured MSMQ queue when instantiated.

No health-check wait mechanism, readiness probe, or startup timeout policy was identified.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | Database connection | LocalDB with integrated Windows authentication; no password is present |
| `NotificationQueuePath` | Local resource identifier | Private queue path; not a credential |

No password, API key, cryptographic key, encrypted setting, or external secret reference was identified in the configuration.

### Secrets Provisioning Workflow

No secret provisioning workflow is configured. The database uses integrated Windows authentication, and the MSMQ location is configured directly in `Web.config`. No Key Vault, managed identity, Vault, AWS Secrets Manager, or CI secret binding was identified.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature-flag framework or application toggle was identified |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`, `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config`, `Web.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| Microsoft Identity Client | 4.21.1 | `packages.config` |
| Build system | MSBuild legacy project format | `ContosoUniversity.csproj` |
| Assembly | 1.0.0.0 | `Properties/AssemblyInfo.cs` |

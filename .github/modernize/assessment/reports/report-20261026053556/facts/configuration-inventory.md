# Configuration & Externalized Settings Inventory

Configuration comes from the legacy ASP.NET `Web.config` and project/MSBuild settings, with no environment-specific application config files or external secret provider identified. The connection string uses integrated Windows authentication and the notification queue path is configurable through an app setting.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web configuration | Runtime and application settings | `Web.config` | Connection string, app settings, compilation/runtime, request filtering, redirects |
| MVC view configuration | Runtime settings | `Views/Web.config` | Razor view configuration |
| Project file | Build/runtime | `ContosoUniversity.csproj` | .NET Framework 4.8, IIS Express and compilation settings |
| NuGet package list | Dependency config | `packages.config` | Declared package versions; packages target net482 |
| Assembly metadata | Build | `Properties/AssemblyInfo.cs` | Assembly attributes |
| External config/secret store | Not found | — | No Config Server, Key Vault, Vault, or environment-specific configuration source found |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild configuration | Development build with debug symbols and DEBUG/TRACE constants | No profile-specific dependency changes |
| Release | MSBuild configuration | Optimized release build with TRACE constant | No profile-specific dependency changes |

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | IIS/IIS Express application startup | `Web.config` | One LocalDB connection and MSMQ queue setting; no Development/Production variants detected |

## Properties Inventory

| Service | Property Key | Default | Profiles | Source |
|---|---|---|---|---|
| ContosoUniversity | `DefaultConnection` | LocalDB integrated-security connection to `ContosoUniversityNoAuthEFCore` | Default | `Web.config` |
| ContosoUniversity | `NotificationQueuePath` | `.*Private$.*ContosoUniversityNotifications` | Default | `Web.config`; service has matching fallback |
| ContosoUniversity | `webpages:Version` | `3.0.0.0` | Default | `Web.config` |
| ContosoUniversity | `webpages:Enabled` | `false` | Default | `Web.config` |
| ContosoUniversity | `ClientValidationEnabled` | `true` | Default | `Web.config` |
| ContosoUniversity | `UnobtrusiveJavaScriptEnabled` | `true` | Default | `Web.config` |
| ContosoUniversity | `compilation debug` | `true` | Default | `Web.config` |
| ContosoUniversity | `httpRuntime targetFramework` | `4.8` | Default | `Web.config` |
| ContosoUniversity | `httpRuntime maxRequestLength` | `10240` KB | Default | `Web.config` |
| ContosoUniversity | `httpRuntime executionTimeout` | `3600` seconds | Default | `Web.config` |
| ContosoUniversity | `requestLimits maxAllowedContentLength` | `10485760` bytes | Default | `Web.config` |

## Startup Parameters & Resource Requirements

| Service | JVM/Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | IIS/IIS Express; Windows authentication enabled in the IIS Express project profile | Not specified | Not specified |

## Startup Dependency Chain

1. ASP.NET application startup registers areas, global filters, routes, and bundles.
2. Startup creates `SchoolContext`, invokes `EnsureCreated`, and seeds initial data when no students exist.
3. MVC controllers create a `NotificationService`, which creates or opens the configured MSMQ queue.
4. No health-check/wait mechanism or explicit startup timeout is configured.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage (masked) |
|---|---|---|
| `DefaultConnection` | Database connection | Integrated security; no password is stored in the configuration |

### Secrets Provisioning Workflow

No secret store or provisioning pipeline was found. Database access relies on the hosting Windows identity and LocalDB integrated security; queue access relies on Windows MSMQ permissions. No managed identity, service principal, or external secret binding is configured.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None detected | — | No feature-flag framework or conditional feature configuration found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj`; `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| SQL Server provider | 3.1.32 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| Bootstrap | 5.3.3 | `packages.config` |
| jQuery | 3.7.1 | `packages.config` |
| Build tool | MSBuild / Visual Studio project | Legacy project file |

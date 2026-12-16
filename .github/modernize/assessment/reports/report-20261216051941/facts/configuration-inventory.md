# Configuration & Externalized Settings Inventory

Configuration is primarily held in the classic ASP.NET `Web.config` and the MSBuild project file. No application environment profiles, external configuration service, or secret-store integration was identified; the GitHub workflow references a repository secret without embedding its value.

## Configuration Sources

| Source | Type | Path/Location | Notes |
|---|---|---|---|
| Web application configuration | Runtime XML | `Web.config` | Connection string, application settings, compilation/runtime settings, and binding redirects |
| Razor configuration | Runtime XML | `Views/Web.config` | Razor view engine and namespace settings |
| Project file | Build and IIS Express settings | `ContosoUniversity.csproj` | .NET target, Debug/Release groups, and local IIS Express authentication settings |
| NuGet package manifest | Dependency configuration | `packages.config` | Explicit package versions for the .NET Framework project |
| Solution | Build composition | `ContosoUniversity.sln` | One web project with Debug/Release configurations |
| Modernization workflow | CI configuration | `.github/workflows/modernize-cicd.yml` | Uses the GitHub Actions secret `GH_TOKEN`; value is external to the repository |
| Copilot setup workflow | CI configuration | `.github/workflows/copilot-setup-steps.yml` | Manual Windows runner setup |

## Build Profiles

| Profile | Activation | Purpose | Key Dependencies/Plugins |
|---|---|---|---|
| Debug | MSBuild `Debug|AnyCPU` configuration | Development build with symbols and no optimization | `DEBUG;TRACE` constants |
| Release | MSBuild `Release|AnyCPU` configuration | Optimized build with symbols | `TRACE` constant |

Both project configurations target .NET Framework 4.8 and output to `bin\`. The project is a traditional non-SDK-style web project.

## Runtime Profiles

| Profile | Activation Method | Config Files | Key Overrides |
|---|---|---|---|
| Default | No application-specific environment profile detected | `Web.config` | Uses LocalDB and a configured MSMQ queue path |
| IIS Express development | Project-level IIS Express settings | `ContosoUniversity.csproj` | Windows authentication enabled; anonymous authentication disabled; SSL port is not explicitly set |

No `Web.{Environment}.config` transform or environment-specific app configuration was found.

## Properties Inventory

| Service | Property Key | Default / Value | Profiles | Source |
|---|---|---|---|---|
| ContosoUniversity | `DefaultConnection` | Local SQL Server LocalDB; integrated security; no username/password | Default | `Web.config` |
| ContosoUniversity | `NotificationQueuePath` | Private MSMQ queue path (value omitted here) | Default | `Web.config`; fallback also defined in `NotificationService` |
| ContosoUniversity | `webpages:Version` | 3.0.0.0 | Default | `Web.config` |
| ContosoUniversity | `webpages:Enabled` | false | Default | `Web.config` |
| ContosoUniversity | `ClientValidationEnabled` | true | Default | `Web.config` |
| ContosoUniversity | `UnobtrusiveJavaScriptEnabled` | true | Default | `Web.config` |
| ContosoUniversity | `compilation.debug` | true | Default | `Web.config` |
| ContosoUniversity | `compilation.targetFramework` | 4.8 | Default | `Web.config` |
| ContosoUniversity | `httpRuntime.targetFramework` | 4.8 | Default | `Web.config` |
| ContosoUniversity | `httpRuntime.maxRequestLength` | 10240 KB | Default | `Web.config` |
| ContosoUniversity | `httpRuntime.executionTimeout` | 3600 seconds | Default | `Web.config` |

## Startup Parameters & Resource Requirements

| Service | Runtime Options | Memory | Instance Count |
|---|---|---|---|
| ContosoUniversity | IIS Express or a compatible IIS host; no JVM or explicit application startup arguments found | Not specified | Not specified |

`Web.config` permits request bodies up to 10 MB and specifies a 3600-second request execution timeout. No CPU or memory quota is configured in the repository.

## Startup Dependency Chain

1. ASP.NET initializes the application and registers routes, filters, and bundles in `Global.asax.cs`.
2. Application startup opens SQL Server LocalDB, runs `EnsureCreated()`, and seeds initial records if no students are present.
3. Each controller instance creates a `SchoolContext` and `NotificationService` through `BaseController`; the notification service opens or creates the configured MSMQ queue.

No readiness probe, startup wait script, or explicit database retry policy was found.

## Secrets & Sensitive Configuration

| Secret Reference | Type | Storage |
|---|---|---|
| `DefaultConnection` | Database connection setting | LocalDB integrated security; no password is configured |
| `GH_TOKEN` | CI access token | Referenced as a GitHub Actions secret; actual value is not present in the repository |

No hard-coded database password, API key, or cryptographic key was identified in the application configuration. No Key Vault, Vault, AWS Secrets Manager, or encryption provider configuration was found.

### Secrets Provisioning Workflow

The modernization workflow receives `GH_TOKEN` from GitHub Actions secrets. The application database uses the current Windows identity through LocalDB integrated security, and the notification queue path is configuration rather than a credential. No managed identity or secret-vault provisioning sequence is configured.

## Feature Flags

| Flag Name | Default | Controlled By |
|---|---|---|
| None identified | — | No feature-flag framework or conditional feature toggles found |

## Framework & Runtime Versions

| Component | Version | Source |
|---|---:|---|
| .NET Framework | 4.8 | `ContosoUniversity.csproj` and `Web.config` |
| ASP.NET MVC | 5.2.9 | `packages.config` |
| Entity Framework Core | 3.1.32 | `packages.config` |
| Microsoft.Data.SqlClient | 2.1.4 | `packages.config` |
| Newtonsoft.Json | 13.0.3 | `packages.config` |
| IIS Express | Host-provided; project uses IIS Express | `ContosoUniversity.csproj` |
| MSBuild project format | ToolsVersion 15.0, legacy project format | `ContosoUniversity.csproj` |

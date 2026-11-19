# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`. The packages support its MVC user interface, EF Core and SQL Server access, and .NET compatibility libraries; no test-scoped packages are declared.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks and UI"]
        Mvc["ASP.NET MVC 5.2.9"]
        Razor["Razor 3.2.9"]
        Bootstrap["Bootstrap 5.3.3"]
        WebUi["9 UI, validation, and bundling packages"]
    end
    subgraph Data["Database and ORM"]
        EfCore["EF Core 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
        DataExtras["6 EF Core and SQL client companion packages"]
    end
    subgraph Cache["Caching"]
        MemoryCache["Microsoft.Extensions.Caching.Memory 3.1.32"]
        CacheAbstractions["Microsoft.Extensions.Caching.Abstractions 3.1.32"]
    end
    subgraph Identity["Identity"]
        IdentityClient["Microsoft.Identity.Client 4.21.1"]
    end
    subgraph Platform["Configuration, Logging, and Dependency Injection"]
        Config["Microsoft.Extensions.Configuration 3.1.32"]
        Injection["Microsoft.Extensions.DependencyInjection 3.1.32"]
        Logging["Microsoft.Extensions.Logging 3.1.32"]
        PlatformExtras["6 related Microsoft.Extensions packages"]
    end
    subgraph Utility["Utilities and Compatibility"]
        Json["Newtonsoft.Json 13.0.3"]
        Bcl["Microsoft.Bcl packages 1.1.1"]
        RuntimePackages["NETStandard.Library 2.0.3 and System packages"]
    end

    App -->|"web interface"| Mvc
    App -->|"view rendering"| Razor
    App -->|"responsive styles"| Bootstrap
    App -->|"browser assets"| WebUi
    App -->|"persistence"| EfCore
    App -->|"SQL Server provider"| SqlClient
    App -->|"data provider support"| DataExtras
    App -->|"cache libraries declared"| MemoryCache
    MemoryCache -.->|"abstraction"| CacheAbstractions
    App -->|"identity library declared"| IdentityClient
    App -->|"configuration"| Config
    App -->|"dependency injection"| Injection
    App -->|"logging"| Logging
    App -->|"platform extensions"| PlatformExtras
    App -->|"serialization and compatibility"| Json
    App -->|"compatibility"| Bcl
    App -->|"runtime support"| RuntimePackages
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks and UI | 12 | ASP.NET MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9, jQuery 3.7.1, Bootstrap 5.3.3 | Legacy System.Web MVC application with client-side assets |
| Database and ORM | 8 | EF Core 3.1.32, Microsoft.Data.SqlClient 2.1.4 | SQL Server provider and EF tooling/companion packages |
| Caching | 2 | Microsoft.Extensions.Caching.Memory 3.1.32 | Packages are declared; no application cache use was found |
| Identity | 1 | Microsoft.Identity.Client 4.21.1 | Declared package; no active identity integration was found |
| Configuration, Logging, and Dependency Injection | 9 | Microsoft.Extensions.Configuration, DependencyInjection, Logging 3.1.32 | These libraries are declared but application startup builds EF Core options directly |
| Utilities and Compatibility | 13 | Newtonsoft.Json 13.0.3, NETStandard.Library 2.0.3, System.* packages | Includes JSON serialization, BCL compatibility, and framework support packages |

### Version & Compatibility Risks

The application targets .NET Framework 4.8 and EF Core 3.1.32, while its SQL client is 2.1.4. EF Core 3.1 is an older release line, and the .NET 10 upgrade assessment reports package incompatibilities and upgrade recommendations. The Microsoft.Data.SqlClient 2.1.4 package is affected by CVE-2024-0056; the advisory lists 2.1.7 as a patched version in that release line.

### Notable Observations

- `packages.config` lists packages individually, including EF Core tooling and supporting packages; the package manager could not resolve a dependency tree because the legacy web-project targets are unavailable in this environment.
- MSMQ and `System.Messaging` are Windows framework dependencies, not NuGet packages in `packages.config`.
- Caching and Microsoft Identity Client packages are declared, but no configured cache or identity client usage was identified in application sources.
- No test framework or test-scoped NuGet package is declared.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped packages or test project were declared |

Total test-scope dependencies: 0

No test dependencies were detected in `packages.config`; a separate test framework or integration-test harness was not found.

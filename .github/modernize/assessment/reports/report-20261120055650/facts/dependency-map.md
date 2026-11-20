# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`. The diagram highlights the principal runtime dependencies; the remaining dependencies are grouped to keep the view readable.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]

    subgraph Web["Web Frameworks"]
        MVC["Microsoft.AspNet.Mvc 5.2.9"]
        Razor["Microsoft.AspNet.Razor 3.2.9"]
        WebPages["Microsoft.AspNet.WebPages 3.2.9"]
        Bundles["Microsoft.AspNet.Web.Optimization 1.1.3"]
    end
    subgraph DB["Database and ORM"]
        EFCore["Microsoft.EntityFrameworkCore 3.1.32"]
        EFSql["Microsoft.EntityFrameworkCore.SqlServer 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
    end
    subgraph Cache["Caching"]
        Memory["Microsoft.Extensions.Caching.Memory 3.1.32"]
    end
    subgraph Log["Logging"]
        Logging["Microsoft.Extensions.Logging 3.1.32"]
    end
    subgraph Sec["Security and Identity"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end
    subgraph Util["Utilities"]
        Json["Newtonsoft.Json 13.0.3"]
        Frontend["Bootstrap 5.3.3 and jQuery 3.7.1"]
        Other["Remaining declared packages"]
    end

    App -->|"web"| Web
    App -->|"data access"| DB
    App -->|"caching APIs"| Cache
    App -->|"logging APIs"| Log
    App -->|"identity library"| Sec
    App -->|"serialization and UI"| Util
    EFSql -.->|"provider"| EFCore
    SqlClient -.->|"SQL transport"| EFSql
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 8 | ASP.NET MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9 | Classic System.Web MVC |
| Database / ORM | 7 | EF Core 3.1.32, EF Core SQL Server 3.1.32, Microsoft.Data.SqlClient 2.1.4 | EF Core is a later-generation ORM used on .NET Framework |
| Caching | 2 | Microsoft.Extensions.Caching.Memory 3.1.32 | Package APIs are present; no application cache usage was identified |
| Logging | 2 | Microsoft.Extensions.Logging 3.1.32 | Application code mainly uses `System.Diagnostics` tracing/debug output |
| Security | 1 | Microsoft.Identity.Client 4.21.1 | Package is declared; active authentication integration was not identified |
| Utilities and UI | 25 | Newtonsoft.Json 13.0.3, Bootstrap 5.3.3, jQuery 3.7.1 | Includes framework support packages and browser-side libraries |

### Version & Compatibility Risks

The application targets .NET Framework 4.8 and ASP.NET MVC 5, so modernization is constrained by System.Web dependencies. EF Core 3.1 is out of support, and Microsoft.Data.SqlClient 2.1.4 is affected by CVE-2024-0056; the first patched version for that branch is 2.1.7.

### Notable Observations

- EF Core and multiple `Microsoft.Extensions.*` packages are pinned to 3.1.32.
- `packages.config` is the package-management format; no central package management or lock file was found.
- No test-scoped NuGet packages or test project were detected.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped packages or test project found |

Total test-scope dependencies: 0

No test dependencies were detected in the declared package inventory.

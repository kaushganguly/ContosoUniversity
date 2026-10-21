# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`, alongside its .NET Framework and ASP.NET platform dependencies. The diagram groups these external dependencies by function.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks and UI"]
        MVC["ASP.NET MVC 5.2.9"]
        Razor["Razor and WebPages 3.2.9"]
        Opt["Web Optimization 1.1.3"]
        Bootstrap["Bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        JQueryVal["jQuery Validation 1.21.0"]
        JQueryUnob["Microsoft jQuery Unobtrusive Validation 4.0.0"]
        CodeDom["CodeDom Compiler 2.0.1"]
        WebInfra["Microsoft Web Infrastructure 2.0.1"]
        Modernizr["Modernizr 2.6.2"]
        Antlr["Antlr 3.4.1.9004"]
        Grease["WebGrease 1.5.2"]
    end
    subgraph DB["Database and ORM"]
        EF["Entity Framework Core 3.1.32"]
        EFRel["EF Core Relational 3.1.32"]
        EFSql["EF Core SQL Server 3.1.32"]
        SQL["Microsoft.Data.SqlClient 2.1.4"]
        SNI["SqlClient SNI runtime 2.1.1"]
    end
    subgraph Sec["Security and Identity"]
        Identity["Microsoft Identity Client 4.21.1"]
    end
    subgraph Platform["Microsoft Extensions and Runtime"]
        Ext["Microsoft.Extensions packages 3.1.32"]
        Async["Bcl.AsyncInterfaces 1.1.1; Tasks.Extensions 4.5.4"]
        Hash["Microsoft.Bcl.HashCode 1.1.1"]
        Standard["NETStandard.Library 2.0.3"]
        Buffers["System.Buffers 4.5.1; Memory 4.5.4; Immutable 1.7.1; Annotations 4.7.0; DiagnosticSource 4.7.1; Vectors 4.5.0; Unsafe 4.5.3"]
    end
    subgraph Util["Utilities"]
        Json["Newtonsoft.Json 13.0.3"]
    end
    App -->|"web presentation"| Web
    App -->|"persistence"| DB
    App -->|"identity library"| Sec
    App -->|"runtime support"| Platform
    App -->|"serialization and tooling"| Util
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web frameworks and UI | 13 | ASP.NET MVC, Razor, WebPages, Bootstrap, jQuery | Legacy System.Web stack and bundled front-end dependencies |
| Database and ORM | 8 | Entity Framework Core, SQL Server provider, Microsoft.Data.SqlClient | EF Core 3.1 generation; SqlClient is flagged by the CVE assessment |
| Security and identity | 1 | Microsoft.Identity.Client | No evidence of active authentication integration in application code |
| Microsoft extensions and runtime | 22 | Microsoft.Extensions 3.1.32, NETStandard.Library 2.0.3, System runtime libraries | Legacy compatibility dependencies targeting .NET Framework |
| Utilities | 1 | Newtonsoft.Json 13.0.3 | JSON serialization |
| **Total** | **45** |  | Counts reflect declared packages in `packages.config` |

### Version & Compatibility Risks

The application targets .NET Framework 4.8, ASP.NET MVC 5.2.9, and EF Core 3.1.32. The .NET upgrade assessment identifies legacy System.Web and package compatibility work for a move to .NET 10; Microsoft.Data.SqlClient 2.1.4 is affected by CVE-2024-0056 and is below the first patched 2.1.x version.

### Notable Observations

- Entity Framework Core 3.1.32 is substantially older than current EF Core releases and is flagged for upgrade assessment.
- Microsoft.Data.SqlClient 2.1.4 is within the vulnerable range for CVE-2024-0056.
- The project uses both the ASP.NET MVC/Razor stack and newer .NET Standard / Microsoft.Extensions packages for EF Core compatibility.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped packages or test project were found in the solution |

Total test-scope dependencies: 0

No test framework or integration-test infrastructure is declared in the solution.

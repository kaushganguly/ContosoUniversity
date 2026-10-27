# Dependency Map

ContosoUniversity declares 45 NuGet packages in its legacy `packages.config` project.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks"]
        MVC["Microsoft.AspNet.Mvc 5.2.9"]
        Razor["Microsoft.AspNet.Razor 3.2.9"]
        Pages["Microsoft.AspNet.WebPages 3.2.9"]
        Optimization["Microsoft.AspNet.Web.Optimization 1.1.3"]
        Infrastructure["Microsoft.Web.Infrastructure 2.0.1"]
        Compiler["Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1"]
    end
    subgraph Database["Database and ORM"]
        EF["Entity Framework Core 3.1.32"]
        EFRelational["EF Core Relational 3.1.32"]
        EFSql["EF Core SQL Server 3.1.32"]
        EFSupport["EF Core Abstractions and Analyzers 3.1.32"]
        EFTools["EF Core Tools 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
        SNI["Microsoft.Data.SqlClient SNI 2.1.1"]
    end
    subgraph Utilities["Utilities"]
        Json["Newtonsoft.Json 13.0.3"]
        Extensions["Microsoft.Extensions libraries 3.1.32"]
        Async["Microsoft.Bcl and System async libraries"]
        Standard["NETStandard.Library 2.0.3"]
        UI["Bootstrap, jQuery, validation, Modernizr"]
        Other["Antlr, WebGrease, and supporting libraries"]
    end

    App -->|"web interface"| Web
    App -->|"persistence"| Database
    App -->|"support"| Utilities
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 6 | ASP.NET MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9 | Classic System.Web MVC application |
| Database and ORM | 8 | EF Core 3.1.32, SQL Server provider 3.1.32, SqlClient 2.1.4 | EF Core 3.1 is out of support |
| Utilities | 31 | Newtonsoft.Json 13.0.3, Microsoft.Extensions 3.1.32, front-end libraries | Includes UI, framework support and transitive-style compatibility libraries |
| **Total** | **45** |  | Declared in `packages.config` |

### Version & Compatibility Risks

The application targets .NET Framework 4.8 and uses ASP.NET MVC 5.2.9 and EF Core 3.1.32, which are older generation frameworks; EF Core 3.1 is out of support. The project uses a non-SDK-style `packages.config` setup, and its .NET Standard compatibility packages add migration and dependency-management considerations.

### Notable Observations

- The project combines classic ASP.NET MVC 5 with EF Core 3.1 rather than EF6.
- The SQL Server provider and `Microsoft.Data.SqlClient` versions are relatively old and need compatibility review during modernization.
- The declared package list includes a large set of `Microsoft.Extensions` 3.1.32 packages, plus separate browser UI packages.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped packages are declared in `packages.config` |

Total test-scope dependencies: 0

No test dependencies were detected in the declared package configuration.

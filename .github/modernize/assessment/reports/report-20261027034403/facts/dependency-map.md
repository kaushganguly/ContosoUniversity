# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`, plus framework and platform references in its project file. The dependency diagram groups smaller compatibility and UI packages to keep the graph readable.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks"]
        Mvc["ASP.NET MVC 5.2.9"]
        Razor["Razor 3.2.9"]
        WebOpt["Web Optimization 1.1.3"]
    end
    subgraph Data["Database and ORM"]
        EF["EF Core 3.1.32"]
        Sql["Microsoft.Data.SqlClient 2.1.4"]
        Sni["SqlClient SNI 2.1.1"]
    end
    subgraph Client["Client UI"]
        Bootstrap["Bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        UiOther["4 validation and optimization packages"]
    end
    subgraph Runtime["Runtime Infrastructure"]
        Extensions["Microsoft.Extensions 3.1.32 packages"]
        Compat["11 compatibility and system packages"]
    end
    subgraph Security["Security"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end
    subgraph Serialization["Serialization"]
        Json["Newtonsoft.Json 13.0.3"]
    end

    App -->|"web"| Web
    App -->|"persistence"| Data
    App -->|"browser assets"| Client
    App -->|"runtime"| Runtime
    App -->|"identity library"| Security
    App -->|"JSON"| Serialization
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 6 | ASP.NET MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9, Web Optimization 1.1.3 | Legacy System.Web MVC application |
| Database / ORM | 8 | EF Core 3.1.32 family, Microsoft.Data.SqlClient 2.1.4, SqlClient SNI 2.1.1 | EF Core targets .NET Standard and is hosted by .NET Framework |
| Runtime Infrastructure | 11 | Microsoft.Extensions configuration, dependency injection, logging, options, and caching 3.1.32 | No separate test-scope packages are declared |
| Client UI | 7 | Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0 | Includes legacy asset optimizers and validation integration |
| Security | 1 | Microsoft.Identity.Client 4.21.1 | Package is declared; no application authentication flow was identified |
| Serialization | 1 | Newtonsoft.Json 13.0.3 | Used for notification payloads |
| Utilities / Compatibility | 11 | .NET Standard and System compatibility libraries | Mostly supporting dependencies for EF Core and Microsoft.Extensions |

### Version & Compatibility Risks

The web application targets .NET Framework 4.8 and uses ASP.NET MVC 5.2.9 with EF Core 3.1.32. The EF Core 3.1 line is out of support, and Microsoft.Data.SqlClient 2.1.4 is affected by CVE-2024-0056; the dependency scan found the installed version is below the patched 2.1.7 release for that affected range. Moving to a modern .NET target also requires replacing System.Web and MSMQ-dependent integration.

### Notable Observations

- There are 45 declared packages and no test-scoped packages or test project in the solution.
- `packages.config` records `net482` as the package target metadata while the project targets .NET Framework 4.8.
- `System.Messaging`/MSMQ is a Windows framework capability, not a package listed in `packages.config`.
- `Microsoft.Identity.Client` is present but no authentication or authorization use was found in the application code.

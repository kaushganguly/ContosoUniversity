# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`, in addition to framework assemblies and bundled browser libraries. The diagram highlights the dependencies most directly relevant to application modernization.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks"]
        MVC["ASP.NET MVC 5.2.9"]
        Razor["Razor and WebPages 3.2.9"]
        Optimization["Web Optimization 1.1.3"]
        Infrastructure["Microsoft.Web.Infrastructure 2.0.1"]
    end
    subgraph Database["Database and ORM"]
        EF["Entity Framework Core 3.1.32"]
        SqlProvider["EF Core SQL Server 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
    end
    subgraph Messaging["Messaging"]
        MSMQ["System.Messaging framework assembly"]
    end
    subgraph WebAssets["Browser Libraries"]
        Bootstrap["Bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        Validation["jQuery Validation 1.21.0"]
    end
    subgraph Utilities["Utilities"]
        Json["Newtonsoft.Json 13.0.3"]
        Extensions["Microsoft.Extensions libraries 3.1.32"]
        CodeDom["CodeDom Provider 2.0.1"]
        WebGrease["WebGrease 1.5.2"]
        Antlr["Antlr 3.4.1.9004"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end

    App -->|"web"| Web
    App -->|"persistence"| Database
    App -->|"notifications"| Messaging
    App -->|"browser assets"| WebAssets
    App -->|"supporting libraries"| Utilities
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 8 | MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9 | Classic `System.Web` MVC application |
| Database / ORM | 9 | EF Core 3.1.32, SQL Server provider 3.1.32, SqlClient 2.1.4 | EF Core is used from a .NET Framework web project |
| Messaging | 0 NuGet packages | `System.Messaging` | Windows MSMQ framework assembly; not included in the 45 NuGet packages |
| Browser libraries | 5 | Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0 | Browser libraries are packaged with the project |
| Utilities and runtime support | 23 | Newtonsoft.Json 13.0.3, Microsoft.Extensions 3.1.32 | Includes EF support libraries and .NET Standard compatibility packages |

### Version & Compatibility Risks

The application targets .NET Framework 4.8 and uses ASP.NET MVC 5, which is based on the legacy `System.Web` pipeline. Entity Framework Core 3.1 and the Microsoft.Extensions 3.1 libraries are out of support. MSMQ and the project's legacy web project format also constrain migration to modern .NET.

### Notable Observations

- EF Core, its SQL Server provider, and supporting Microsoft.Extensions packages are pinned to the 3.1 line.
- `System.Messaging` is a Windows framework dependency, so the notification integration is not portable to modern cross-platform .NET without replacement.
- The project has no declared test-scoped packages or test project.
- Browser assets are included as static files rather than resolved through a current frontend package manager.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped NuGet dependencies or test project were found. |

Total test-scope dependencies: 0

No test dependencies detected.

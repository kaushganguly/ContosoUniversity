# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`. The legacy project file also references framework assemblies; no lock file was available to resolve a complete transitive dependency graph.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks and UI"]
        MVC["ASP.NET MVC 5.2.9"]
        Razor["ASP.NET Razor 3.2.9"]
        WebStack["ASP.NET WebPages and Optimization"]
        Client["Bootstrap 5.3.3 and jQuery 3.7.1"]
        UIHelpers["Validation, Modernizr, WebGrease, Antlr"]
    end
    subgraph Data["Database and ORM"]
        EFCore["Entity Framework Core 3.1.32"]
        SQLClient["Microsoft.Data.SqlClient 2.1.4"]
        SQLNative["Microsoft.Data.SqlClient.SNI.runtime 2.1.1"]
        EFSupport["EF Core Tools, Relational, Analyzers, Abstractions"]
    end
    subgraph Utilities["Runtime and Utilities"]
        Newtonsoft["Newtonsoft.Json 13.0.3"]
        Identity["Microsoft.Identity.Client 4.21.1"]
        Extensions["Microsoft.Extensions libraries 3.1.32"]
        Runtime["NETStandard and System runtime support libraries"]
        Build["CodeDom and Microsoft.Bcl support libraries"]
    end

    App -->|"presentation"| Web
    App -->|"persistence"| Data
    App -->|"support"| Utilities
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks and UI | 12 | ASP.NET MVC, Razor, WebPages, Bootstrap, jQuery | Legacy server-rendered MVC and client-side UI packages |
| Database and ORM | 8 | EF Core packages, Microsoft.Data.SqlClient | EF Core 3.1.32 and SqlClient 2.1.4 are declared |
| Runtime and Utilities | 25 | Microsoft.Extensions, Newtonsoft.Json, NETStandard support | Supporting libraries and runtime compatibility packages |
| **Total** | **45** | | All declared in `packages.config`; no test-only dependencies found |

### Version & Compatibility Risks

The application targets .NET Framework 4.8 and uses ASP.NET MVC 5.2.9 with EF Core 3.1.32. The EF Core 3.1 line is out of support, and Microsoft.Data.SqlClient 2.1.4 is affected by CVE-2024-0056; the first patched 2.1.x version is 2.1.7. Refer to the security assessment for the vulnerability finding.

### Notable Observations

- The project uses the non-SDK-style project format with `packages.config`, so package versions are not centrally managed.
- EF Core and Microsoft.Extensions versions are pinned to 3.1.32 across multiple packages.
- No test-scoped packages or lock file were detected.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped NuGet dependencies declared |

Total test-scope dependencies: 0

No test dependencies were detected in `packages.config`.

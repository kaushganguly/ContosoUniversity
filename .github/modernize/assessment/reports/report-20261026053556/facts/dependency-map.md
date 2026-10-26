# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`; no lock file was found, so transitive resolution is unavailable in this legacy project format.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Frameworks"]
        MVC["ASP.NET MVC 5.2.9"]
        Razor["ASP.NET Razor 3.2.9"]
        WebPages["ASP.NET WebPages 3.2.9"]
        Optimization["Web Optimization 1.1.3"]
    end
    subgraph Data["Database and ORM"]
        EF["Entity Framework Core 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
    end
    subgraph Security["Security and Identity"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end
    subgraph WebAssets["UI Libraries"]
        Bootstrap["Bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        JQueryVal["jQuery.Validation 1.21.0"]
    end
    subgraph Serialization["Serialization"]
        Newtonsoft["Newtonsoft.Json 13.0.3"]
    end
    subgraph Utility["Utilities and Runtime Support"]
        Runtime["Microsoft.Extensions and System support packages"]
        Legacy["Antlr, WebGrease, Modernizr, compiler support"]
    end
    App -->|"web"| Web
    App -->|"persistence"| Data
    App -->|"identity library"| Security
    App -->|"browser assets"| WebAssets
    App -->|"JSON"| Serialization
    App -->|"runtime and build support"| Utility
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 4 | MVC 5.2.9, Razor 3.2.9, WebPages 3.2.9, Web Optimization 1.1.3 | Classic System.Web MVC stack |
| Database and ORM | 8 | EF Core 3.1.32, SQL Server provider 3.1.32, Microsoft.Data.SqlClient 2.1.4 | Legacy EF Core on .NET Framework |
| Security and Identity | 1 | Microsoft.Identity.Client 4.21.1 | No application authentication integration was found |
| UI libraries | 5 | Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0 | Client-side assets are package-managed |
| Serialization | 1 | Newtonsoft.Json 13.0.3 | Used for notification messages |
| Utilities and runtime support | 26 | Microsoft.Extensions 3.1.32, System.* support packages | Includes compatibility/runtime packages, Antlr, WebGrease, and compiler support |

### Version & Compatibility Risks

The project targets .NET Framework 4.8 and uses ASP.NET MVC 5.2.9 and EF Core 3.1.32, which are legacy/end-of-support components for modernization planning. Microsoft.Data.SqlClient 2.1.4 is affected by CVE-2024-0056; version 2.1.7 is the first patched release in that branch. The declared packages target `net482`, while the project file targets `v4.8`.

### Notable Observations

- Package versions are recorded in `packages.config`; the project has no dependency lock file.
- The CLI dependency tree could not load the legacy Visual Studio WebApplication targets, so only declared packages were assessed for CVEs.
- `System.Messaging` is a framework reference and ties notification delivery to Windows MSMQ.
- No test project or test-scoped package dependencies were detected.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test project or test-scoped package references were found. |

Total test-scope dependencies: 0
No test dependencies detected.


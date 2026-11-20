# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`. The map groups the declared packages by application role; framework assemblies are not counted as NuGet packages.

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
        CodeDom["Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1"]
    end
    subgraph Data["Database and ORM"]
        EF["Microsoft.EntityFrameworkCore 3.1.32"]
        EFSQL["Microsoft.EntityFrameworkCore.SqlServer 3.1.32"]
        EFRel["Microsoft.EntityFrameworkCore.Relational 3.1.32"]
        SQL["Microsoft.Data.SqlClient 2.1.4"]
        SNI["Microsoft.Data.SqlClient.SNI.runtime 2.1.1"]
    end
    subgraph Security["Security and Identity"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end
    subgraph Framework["Framework Support"]
        NetStd["NETStandard.Library 2.0.3"]
        ExtDI["Microsoft.Extensions.DependencyInjection 3.1.32"]
        ExtConfig["Microsoft.Extensions.Configuration 3.1.32"]
        ExtLogging["Microsoft.Extensions.Logging 3.1.32"]
    end
    subgraph WebAssets["Web Assets and Utilities"]
        Json["Newtonsoft.Json 13.0.3"]
        Bootstrap["bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        JQueryValidation["jQuery.Validation 1.21.0"]
        Antrl["Antlr 3.4.1.9004"]
        WebGrease["WebGrease 1.5.2"]
    end
    App -->|"web"| Web
    App -->|"persistence"| Data
    App -->|"identity"| Security
    App -->|"runtime support"| Framework
    App -->|"assets and serialization"| WebAssets
    EF -->|"provider"| EFSQL
    EFSQL -->|"database client"| SQL
    SQL -->|"native runtime"| SNI
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Frameworks | 8 | ASP.NET MVC, Razor, WebPages, Web Optimization | Classic MVC stack on .NET Framework |
| Database / ORM | 8 | EF Core, SQL Server provider, Microsoft.Data.SqlClient | EF Core 3.1 packages and SQL client are dated |
| Security | 1 | Microsoft.Identity.Client | Declared package; no active authentication flow identified in application code |
| Framework Support | 22 | NETStandard.Library, Microsoft.Extensions, System support libraries | Compatibility support for EF Core on .NET Framework |
| Web Assets / Utilities | 6 | Newtonsoft.Json, jQuery, Bootstrap, Antlr, WebGrease | Browser assets, serialization, and bundling dependencies |

Counts are grouped by their primary role; transitive packages are not resolved because the legacy project cannot be evaluated by `dotnet list package`.

The diagram shows the principal packages to stay readable; the complete declared package list is:

| Category | Package | Version |
|---|---|---:|
| Web Frameworks | Antlr | 3.4.1.9004 |
| Web Assets | bootstrap | 5.3.3 |
| Web Assets | jQuery | 3.7.1 |
| Web Assets | jQuery.Validation | 1.21.0 |
| Web Frameworks | Microsoft.AspNet.Mvc | 5.2.9 |
| Web Frameworks | Microsoft.AspNet.Razor | 3.2.9 |
| Web Frameworks | Microsoft.AspNet.Web.Optimization | 1.1.3 |
| Web Frameworks | Microsoft.AspNet.WebPages | 3.2.9 |
| Framework Support | Microsoft.Bcl.AsyncInterfaces | 1.1.1 |
| Framework Support | Microsoft.Bcl.HashCode | 1.1.1 |
| Web Frameworks | Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 2.0.1 |
| Database / ORM | Microsoft.Data.SqlClient | 2.1.4 |
| Database / ORM | Microsoft.Data.SqlClient.SNI.runtime | 2.1.1 |
| Security | Microsoft.Identity.Client | 4.21.1 |
| Database / ORM | Microsoft.EntityFrameworkCore | 3.1.32 |
| Database / ORM | Microsoft.EntityFrameworkCore.Abstractions | 3.1.32 |
| Database / ORM | Microsoft.EntityFrameworkCore.Analyzers | 3.1.32 |
| Database / ORM | Microsoft.EntityFrameworkCore.Relational | 3.1.32 |
| Database / ORM | Microsoft.EntityFrameworkCore.SqlServer | 3.1.32 |
| Database / ORM | Microsoft.EntityFrameworkCore.Tools | 3.1.32 |
| Framework Support | Microsoft.Extensions.Caching.Abstractions | 3.1.32 |
| Framework Support | Microsoft.Extensions.Caching.Memory | 3.1.32 |
| Framework Support | Microsoft.Extensions.Configuration | 3.1.32 |
| Framework Support | Microsoft.Extensions.Configuration.Abstractions | 3.1.32 |
| Framework Support | Microsoft.Extensions.Configuration.Binder | 3.1.32 |
| Framework Support | Microsoft.Extensions.DependencyInjection | 3.1.32 |
| Framework Support | Microsoft.Extensions.DependencyInjection.Abstractions | 3.1.32 |
| Framework Support | Microsoft.Extensions.Logging | 3.1.32 |
| Framework Support | Microsoft.Extensions.Logging.Abstractions | 3.1.32 |
| Framework Support | Microsoft.Extensions.Options | 3.1.32 |
| Framework Support | Microsoft.Extensions.Primitives | 3.1.32 |
| Web Assets | Microsoft.jQuery.Unobtrusive.Validation | 4.0.0 |
| Web Frameworks | Microsoft.Web.Infrastructure | 2.0.1 |
| Web Assets | Modernizr | 2.6.2 |
| Framework Support | NETStandard.Library | 2.0.3 |
| Utilities | Newtonsoft.Json | 13.0.3 |
| Framework Support | System.Buffers | 4.5.1 |
| Framework Support | System.Collections.Immutable | 1.7.1 |
| Framework Support | System.ComponentModel.Annotations | 4.7.0 |
| Framework Support | System.Diagnostics.DiagnosticSource | 4.7.1 |
| Framework Support | System.Memory | 4.5.4 |
| Framework Support | System.Numerics.Vectors | 4.5.0 |
| Framework Support | System.Runtime.CompilerServices.Unsafe | 4.5.3 |
| Framework Support | System.Threading.Tasks.Extensions | 4.5.4 |
| Web Frameworks | WebGrease | 1.5.2 |

### Version & Compatibility Risks

The project targets .NET Framework 4.8 and uses EF Core 3.1.32 and Microsoft.Data.SqlClient 2.1.4. These older package lines require compatibility review for modernization; the NuGet dependency scan also found a high-severity advisory affecting Microsoft.Data.SqlClient 2.1.4.

### Notable Observations

- `packages.config` is used instead of SDK-style `PackageReference`, and the CLI dependency graph could not be resolved because the Visual Studio Web Applications build targets are unavailable.
- MSMQ and `System.Messaging` are platform-specific dependencies of the notification feature, though `System.Messaging` is a framework reference rather than a NuGet package.
- The project contains no declared test-scoped packages or test project.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test-scoped NuGet packages or test project were found |

Total test-scope dependencies: 0

No test dependencies detected.

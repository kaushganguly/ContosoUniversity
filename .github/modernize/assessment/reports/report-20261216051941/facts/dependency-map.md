# Dependency Map

ContosoUniversity declares 45 NuGet packages in `packages.config`. The diagram highlights primary dependency groups; the inventory below records each declared package and version.

## Dependencies

```mermaid
flowchart LR
    App["ContosoUniversity"]
    subgraph Web["Web Framework and UI"]
        MVC["Microsoft.AspNet.Mvc 5.2.9"]
        Razor["Microsoft.AspNet.Razor 3.2.9"]
        WebPages["Microsoft.AspNet.WebPages 3.2.9"]
        Optimization["Microsoft.AspNet.Web.Optimization 1.1.3"]
        Bootstrap["bootstrap 5.3.3"]
        JQuery["jQuery 3.7.1"]
        Validation["jQuery.Validation 1.21.0"]
        JQueryUnobtrusive["Microsoft.jQuery.Unobtrusive.Validation 4.0.0"]
        WebInfra["Microsoft.Web.Infrastructure 2.0.1"]
        Compiler["Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1"]
        Modernizr["Modernizr 2.6.2"]
        WebGrease["WebGrease 1.5.2"]
    end
    subgraph Data["Database and ORM"]
        EFCore["Microsoft.EntityFrameworkCore 3.1.32"]
        EFRelational["Microsoft.EntityFrameworkCore.Relational 3.1.32"]
        EFSqlServer["Microsoft.EntityFrameworkCore.SqlServer 3.1.32"]
        EFTools["Microsoft.EntityFrameworkCore.Tools 3.1.32"]
        SqlClient["Microsoft.Data.SqlClient 2.1.4"]
        SqlSNI["Microsoft.Data.SqlClient.SNI.runtime 2.1.1"]
    end
    subgraph Runtime["Runtime Support"]
        Extensions["Microsoft.Extensions libraries 3.1.32"]
        SystemPackages["System and compatibility packages"]
        Json["Newtonsoft.Json 13.0.3"]
    end
    subgraph Security["Authentication Library"]
        Identity["Microsoft.Identity.Client 4.21.1"]
    end

    App -->|"web and UI"| Web
    App -->|"persistence"| Data
    App -->|"runtime support"| Runtime
    App -->|"identity library"| Security
```

### Dependency Summary

| Category | Count | Key Libraries | Notes |
|---|---:|---|---|
| Web Framework and UI | 12 | ASP.NET MVC, Razor, WebPages, Bootstrap, jQuery | Includes web build and unobtrusive-validation support |
| Database and ORM | 8 | EF Core, SQL Server provider, Microsoft.Data.SqlClient | EF Core packages are version 3.1.32 |
| Caching and Logging | 4 | Microsoft.Extensions.Caching and Logging | Declared libraries; no application-level cache was found |
| Security | 1 | Microsoft.Identity.Client | Package is declared; no usage in inspected application code |
| Utilities and Runtime Support | 20 | Newtonsoft.Json, System libraries, Microsoft.Extensions configuration and DI | Includes compatibility and framework support packages |

#### Declared Package Inventory

| Category | Packages |
|---|---|
| Web Framework and UI (12) | bootstrap 5.3.3; jQuery 3.7.1; jQuery.Validation 1.21.0; Microsoft.AspNet.Mvc 5.2.9; Microsoft.AspNet.Razor 3.2.9; Microsoft.AspNet.Web.Optimization 1.1.3; Microsoft.AspNet.WebPages 3.2.9; Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1; Microsoft.jQuery.Unobtrusive.Validation 4.0.0; Microsoft.Web.Infrastructure 2.0.1; Modernizr 2.6.2; WebGrease 1.5.2 |
| Database and ORM (8) | Microsoft.Data.SqlClient 2.1.4; Microsoft.Data.SqlClient.SNI.runtime 2.1.1; Microsoft.EntityFrameworkCore 3.1.32; Microsoft.EntityFrameworkCore.Abstractions 3.1.32; Microsoft.EntityFrameworkCore.Analyzers 3.1.32; Microsoft.EntityFrameworkCore.Relational 3.1.32; Microsoft.EntityFrameworkCore.SqlServer 3.1.32; Microsoft.EntityFrameworkCore.Tools 3.1.32 |
| Caching and Logging (4) | Microsoft.Extensions.Caching.Abstractions 3.1.32; Microsoft.Extensions.Caching.Memory 3.1.32; Microsoft.Extensions.Logging 3.1.32; Microsoft.Extensions.Logging.Abstractions 3.1.32 |
| Security (1) | Microsoft.Identity.Client 4.21.1 |
| Utilities and Runtime Support (20) | Antlr 3.4.1.9004; Microsoft.Bcl.AsyncInterfaces 1.1.1; Microsoft.Bcl.HashCode 1.1.1; Microsoft.Extensions.Configuration 3.1.32; Microsoft.Extensions.Configuration.Abstractions 3.1.32; Microsoft.Extensions.Configuration.Binder 3.1.32; Microsoft.Extensions.DependencyInjection 3.1.32; Microsoft.Extensions.DependencyInjection.Abstractions 3.1.32; Microsoft.Extensions.Options 3.1.32; Microsoft.Extensions.Primitives 3.1.32; NETStandard.Library 2.0.3; Newtonsoft.Json 13.0.3; System.Buffers 4.5.1; System.Collections.Immutable 1.7.1; System.ComponentModel.Annotations 4.7.0; System.Diagnostics.DiagnosticSource 4.7.1; System.Memory 4.5.4; System.Numerics.Vectors 4.5.0; System.Runtime.CompilerServices.Unsafe 4.5.3; System.Threading.Tasks.Extensions 4.5.4 |

### Version & Compatibility Risks

EF Core 3.1.32 and Microsoft.Data.SqlClient 2.1.4 are legacy versions. The dependency advisory scan matched Microsoft.Data.SqlClient 2.1.4 to high-severity CVE-2024-0056; the detailed finding is included in the security assessment. The application also targets .NET Framework 4.8 and uses the legacy ASP.NET MVC 5 stack.

### Notable Observations

- The project uses both legacy ASP.NET MVC packages and EF Core 3.1.32 on .NET Framework 4.8.
- `packages.config` includes packages that are transitively related to the app's primary framework dependencies.
- No test project or test-scoped NuGet dependency was found.
- MSMQ is referenced through the Windows `System.Messaging` framework assembly and is not one of the 45 NuGet packages.

## Test Dependencies

| Framework | Version | Notes |
|---|---|---|
| None detected | — | No test project or test-scoped package reference was found |

Total test-scope dependencies: 0

No test dependencies or integration-test framework were detected in the solution.

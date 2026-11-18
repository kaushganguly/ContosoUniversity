# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 to .NET 10.0

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 1 project, all on .NET Framework 4.8, low assessed difficulty.

## Upgrade Options

- Upgrade Strategy: All-at-Once
- Project Approach (web): In-place rewrite
- Unsupported Packages: Resolve Inline
- System.Web Adapters: Direct Migration to ASP.NET Core APIs
- Assembly Binding Redirects: Remove Binding Redirects
- Nullable Reference Types: Enable
- Test Coverage: Not applicable (not recommended by assessment; disabled by success criteria)

## Projects

ContosoUniversity.csproj — legacy non-SDK-style ASP.NET MVC 5 web project using packages.config, currently targeting net48, proposed target net10.0.

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity to SDK-style project format

Convert the legacy, non-SDK-style ContosoUniversity.csproj to SDK-style project format while remaining on its current target framework net48. This is a structural change only, kept separate from the TFM upgrade task because it has a different failure mode. It includes verifying the .NET SDK toolchain is available and migrating packages.config entries to PackageReference as part of the conversion, since that work belongs to SDK-style conversion rather than a standalone task.

**Done when**: ContosoUniversity.csproj is SDK-style, still targets net48, all NuGet references are PackageReference based, and the project builds with the legacy ASP.NET MVC 5 stack intact.

### 02-upgrade-to-net10: Upgrade ContosoUniversity to .NET 10.0 and ASP.NET Core MVC

Upgrade the SDK-style ContosoUniversity project from net48 to net10.0 and migrate its ASP.NET MVC 5 and System.Web based stack to ASP.NET Core MVC, in a single atomic pass across controllers, views, data access, and services. This covers Global.asax and App_Start initialization moving to Program.cs and endpoint routing, replacing System.Web.Optimization bundling with static files, migrating all controllers and Razor views to ASP.NET Core MVC equivalents, upgrading Entity Framework Core from 3.1.32 to the 10.x line together with its connection-string configuration, and updating all other NuGet dependencies flagged by the assessment, including the Microsoft.Data.SqlClient security vulnerability fix, the incompatible Microsoft.AspNet.Web.Optimization package, and packages whose functionality is now included with the framework reference. The project also uses System.Messaging (MSMQ) in its notification service, which has no first-class .NET Core equivalent and needs dedicated research before replacement, and exposes JSON endpoints from NotificationsController consumed by client-side script polling, which should be treated as HTTP host endpoint migration work even though it is not OData. Binding redirects are removed as part of this task, and Nullable Reference Types is enabled across the project, with resulting warnings fixed rather than suppressed.

**Done when**: the project targets net10.0, uses ASP.NET Core MVC exclusively with no remaining System.Web references, all package references are updated to .NET 10 compatible versions including the EF Core and SqlClient security updates, binding redirects are removed, Nullable Reference Types is enabled, the whole solution builds with 0 errors and 0 warnings, and existing application behavior (routing, views, data access, notifications) is preserved.

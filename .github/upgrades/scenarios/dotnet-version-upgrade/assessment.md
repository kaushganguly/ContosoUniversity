# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 0 | All compatible |
| Total Code Files | 0 |  |
| Total Code Files with Incidents | 0 |  |
| Total Lines of Code | 0 |  |
| Total Number of Issues | 0 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 0+ | at least 0.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 0 | 0.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***0*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

> **Tooling note:** `generate_dotnet_upgrade_assessment` could not MSBuild-evaluate
> `ContosoUniversity.csproj` in this environment because it is a legacy (non-SDK-style)
> ASP.NET Web Application project that imports `Microsoft.WebApplication.targets`, which
> ships only with Visual Studio / the Microsoft.Net.Compilers VS workload — not available
> on this Linux build agent. The automated tables above are therefore empty. The manual
> analysis below (from direct source inspection) is used in place of the automated report.

#### Manual Analysis — ContosoUniversity.csproj

- **Current**: Legacy (non-SDK) `.csproj`, `TargetFrameworkVersion=v4.8`, ASP.NET MVC 5 /
  `System.Web` hosting model (Global.asax, `HttpApplication`, `System.Web.Mvc`,
  `System.Web.Routing`, `System.Web.Optimization` bundling), packages via `packages.config`.
- **Target**: SDK-style project, `net10.0`, ASP.NET Core MVC hosting model
  (`Program.cs` minimal hosting, Kestrel, `WebApplicationBuilder`), `PackageReference`.
- **Data access**: Already on **EF Core 3.1.32** (not EF6) — referenced via raw `HintPath`
  to `packages\Microsoft.EntityFrameworkCore.*` DLLs rather than PackageReference. Needs
  upgrade to an EF Core version compatible with net10.0 (EF Core 10.x) via PackageReference,
  plus `Microsoft.Data.SqlClient` upgrade.
- **Controllers** (`Controllers/*.cs`): `System.Web.Mvc.Controller` base class,
  `ActionResult`, `[HttpPost]`/`[ValidateAntiForgeryToken]` attributes — namespace swap to
  `Microsoft.AspNetCore.Mvc` largely mechanical; check for `HttpContext`, `Session`,
  `Server.MapPath`, `Request.Files` usages needing ASP.NET Core equivalents.
- **Views** (`Views/**/*.cshtml`): Razor views using classic `@Html` helpers, `_ViewStart.cshtml`,
  `~/Views/Web.config` (not needed in Core) — should port largely as-is with `_ViewImports.cshtml`
  added and `@model`/`Html.ActionLink` etc. checked for ASP.NET Core Razor compatibility.
- **App_Start/***: `RouteConfig` (simple default MVC route) → `MapControllerRoute` in
  `Program.cs`. `FilterConfig` (global `HandleErrorAttribute`, authorization filter commented
  out) → exception handling middleware / `UseExceptionHandler`. `BundleConfig`
  (`System.Web.Optimization` bundling of jquery/bootstrap/modernizr/respond) →
  `System.Web.Optimization` has no ASP.NET Core equivalent; replace with static file
  serving + `<script>`/`<link>` tags (or a lightweight bundler) since there's no build
  pipeline currently for bundling.
- **Global.asax.cs**: `Application_Start` wires routes/filters/bundles and calls
  `DbInitializer.Initialize` against `SchoolContext` built from
  `ConfigurationManager.ConnectionStrings` — migrate to `Program.cs` top-level statements,
  configuration via `appsettings.json`, and DI-registered `DbContext`.
- **Web.config**: connection string, `appSettings` (webpages flags unused under Core,
  `NotificationQueuePath` used by `Services/NotificationService.cs` likely via MSMQ or file
  queue — verify), binding redirects (not needed under modern .NET — assemblies unify via
  NuGet). Migrate connection string + custom settings to `appsettings.json`.
- **Services/NotificationService.cs, LoggingService.cs**: check for `System.Web`/MSMQ
  (`System.Messaging`) dependencies — `System.Messaging` (MSMQ) is Windows-only and has no
  first-class .NET 10 cross-plat package; evaluate replacement or conditional compilation.
- **Packages requiring modernization** (from `packages.config`): `Microsoft.AspNet.Mvc`,
  `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization`,
  `Microsoft.Web.Infrastructure`, `WebGrease`, `Antlr` → all removed (built into ASP.NET
  Core / replaced). `Microsoft.EntityFrameworkCore*` 3.1.32 → EF Core 10.x.
  `Microsoft.Data.SqlClient` 2.1.4 → latest compatible. `Newtonsoft.Json` 13.0.3 → can stay
  or move to `System.Text.Json` (keep Newtonsoft unless a specific need to migrate — not in
  scope of this task). `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` → removed (Core
  compiles views differently / Razor runtime compilation package only if needed). jQuery/
  bootstrap/Modernizr/jquery-validation client libraries → kept as static files under
  `wwwroot`.
- **Security**: Removing abandoned/legacy packages (old `Microsoft.AspNet.*` 5.2.9 line,
  `WebGrease`, `Antlr`) and old EF Core 3.1.x (out of support) addresses the main
  vulnerability/support-lifecycle exposure; EF Core 3.1 is out of support — upgrading to a
  currently-serviced EF Core version is a security/support requirement, included in this
  upgrade by default.


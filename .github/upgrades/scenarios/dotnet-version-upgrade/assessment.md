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




---

## Addendum: Environment Limitation & Manual Analysis

The automated `generate_dotnet_upgrade_assessment` tool could not fully evaluate `ContosoUniversity.csproj` in this Linux CI environment because the project is a **legacy (non-SDK-style) ASP.NET Web Application project** that imports `Microsoft.WebApplication.targets`, which ships only with Visual Studio / Build Tools on Windows and is not present here. As a result, the generated tables above show 0 projects/packages/issues — this reflects a tooling limitation, not an empty project.

### Manual Project Summary

- **Project type**: ASP.NET MVC 5 (System.Web), legacy non-SDK-style `.csproj`, `TargetFrameworkVersion=v4.8`
- **Solution**: single project `ContosoUniversity.csproj` (no test projects in the solution)
- **Source size**: ~1,890 LOC across Controllers, Models, Data, Services, App_Start
- **Controllers**: BaseController, CoursesController, DepartmentsController, HomeController, InstructorsController, NotificationsController, StudentsController — all derive from `System.Web.Mvc.Controller`
- **Data access**: Already uses **EF Core 3.1.32** (`Microsoft.EntityFrameworkCore*` 3.1.32 packages) via `SchoolContext` — not legacy EF6. This significantly reduces ORM migration risk; EF Core packages need bumping to a version compatible with net10.0 (EF Core 9/10).
- **Views**: Razor `.cshtml` views under `Views/*` using standard MVC 5 conventions (`@model`, `Html.BeginForm`, etc.) — compatible in shape with ASP.NET Core Razor views, but helpers/tag helpers differ (`Html.ActionLink`, `@Html.AntiForgeryToken()`, etc. need review).
- **App_Start**: `RouteConfig` (MVC attribute/conventional routing), `FilterConfig` (global filters), `BundleConfig` (`System.Web.Optimization` bundling — **no ASP.NET Core equivalent**, must be replaced with modern static asset pipeline or simple `<link>/<script>` tags / BundlerMinifier alternative).
- **Global.asax.cs**: `Application_Start` wires areas, filters, routes, bundles, and performs EF Core DB initialization — needs to move to `Program.cs` minimal hosting model.
- **Notifications feature**: `Services/NotificationService.cs` references `NotificationQueuePath` app setting — appears to use MSMQ (`.\Private$\...` path format) which is Windows-only and has **no direct .NET 10 / cross-plat equivalent**; requires an alternative (e.g., in-memory/channel-based background queue, or Azure Storage Queue) — flagged as a key risk/decision point for planning.
- **Packages (from packages.config, 44 total)** — key ones requiring replacement or upgrade:
  - `Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.AspNet.Web.Optimization`, `Microsoft.Web.Infrastructure` → **removed**, replaced by ASP.NET Core MVC (framework reference, no package needed)
  - `Microsoft.EntityFrameworkCore*` 3.1.32 → upgrade to EF Core version compatible with net10.0 (10.x oder latest LTS-aligned release)
  - `Microsoft.Data.SqlClient` 2.1.4 → upgrade to latest
  - `Newtonsoft.Json` 13.0.3 → can stay (or migrate to System.Text.Json; default ASP.NET Core serialization is STJ) — keep as explicit dependency only if custom code requires it
  - `bootstrap`, `jQuery`, `jQuery.Validation`, `Modernizr`, `WebGrease`, `Antlr` → client-side libs tied to `System.Web.Optimization` bundling; migrate static assets to `wwwroot` and reference directly (or via libman/npm), drop `WebGrease`/`Antlr` (bundling-only transitive deps)
  - `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` → **removed** (Roslyn is built into modern SDK)
- **Web.config**: connection string (`DefaultConnection`, LocalDB), app settings (`webpages:Version`, `ClientValidationEnabled`, `UnobtrusiveJavaScriptEnabled`, `NotificationQueuePath`) — migrate to `appsettings.json` + `IConfiguration`; binding redirects become obsolete under .NET 10 (no GAC/binding-redirect model).
- **No existing automated test project** — `passUnitTests=true` is satisfied vacuously (no tests to run); per task requirements `generateNewUnitTests=false`, no new test project will be authored.

### Risks Identified
1. **MSMQ-based notification queue** (`NotificationQueuePath`) — Windows-only API, must be redesigned (highest risk item).
2. **System.Web.Optimization bundling** — no direct ASP.NET Core equivalent; static assets must be restructured under `wwwroot`.
3. **Full runtime model change**: IIS-hosted `HttpApplication`/`Global.asax` → Kestrel/`WebApplication` minimal hosting model in `Program.cs`.
4. **EF Core major version jump** (3.1 → 10.x) — review provider API changes (`UseSqlServer`, migrations, LINQ translation changes).
5. **Session/identity**: no ASP.NET Identity detected in reviewed files — confirm no other auth mechanism depends on `System.Web` session/membership providers.

This manual analysis supersedes the empty automated tables above for planning purposes.

# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

> ## ⚠️ Automated Analysis Unavailable — Manual Assessment Below
>
> `generate_dotnet_upgrade_assessment` could not load the project: it depends on MSBuild's
> `Microsoft.WebApplication.targets` (a Visual Studio component) to parse the legacy non-SDK-style
> `System.Web` project file, and that file is not installed on this Linux build agent. This is
> expected for a legacy ASP.NET MVC 5 project outside Windows/Visual Studio — the template below
> (Executive Summary / tables) is consequently all zeros and is **not representative**. A manual
> assessment, produced by direct inspection of the project file, `packages.config`, and all 32
> `.cs` + 27 `.cshtml` source files, follows immediately below; the automated template is kept
> underneath for structural reference only.
>
> ## Manual Assessment Summary
>
> | Item | Current | Target |
> |---|---|---|
> | Project | ContosoUniversity.csproj | SDK-style, `Microsoft.NET.Sdk.Web` |
> | Target Framework | `net48` (legacy csproj, `TargetFrameworkVersion=v4.8`) | `net10.0` |
> | Hosting model | ASP.NET MVC 5 (`System.Web`, `System.Web.Mvc` 5.2.9, IIS/IIS Express, `Global.asax`) | ASP.NET Core (Kestrel, `Program.cs` minimal hosting, endpoint routing) |
> | Package management | `packages.config` | `PackageReference` (SDK-style) |
> | Data access | EF Core 3.1.32 (already EF Core, not EF6/EDMX) | EF Core (latest, EF Core 10 track) |
> | DB Provider | `Microsoft.Data.SqlClient` 2.1.4 | Latest `Microsoft.Data.SqlClient` |
> | JSON | `Newtonsoft.Json` 13.0.3 (used for MSMQ message payloads) | Keep `Newtonsoft.Json` (explicitly requested); ASP.NET Core MVC JSON results use `System.Text.Json` by default |
> | Messaging | `System.Messaging` (MSMQ, Windows-only, **not available at all** in .NET Core/.NET 5+) | `MSMQ.Messaging` NuGet (netstandard2.0-compatible drop-in replacement) |
> | Test projects | None found in solution | None — `generateNewUnitTests=false`, no new tests will be created |
>
> ### Project Inventory
>
> - Solution: `ContosoUniversity.sln` — single project `ContosoUniversity.csproj`. No test projects.
> - Controllers (6, all MVC, no Web API `ApiController`): `BaseController`, `HomeController`, `StudentsController`, `CoursesController`, `DepartmentsController`, `InstructorsController`, `NotificationsController`
> - Models (plain POCOs with DataAnnotations — fully Core-compatible as-is): `Person` (abstract base, TPH), `Student`, `Instructor`, `Course`, `CourseAssignment`, `Department`, `Enrollment`, `OfficeAssignment`, `Notification`, `ErrorViewModel`, plus `Models/SchoolViewModels/*`
> - Data layer: `SchoolContext` (EF Core `DbContext`, already Code-First — **no EDMX, no EF6**), `SchoolContextFactory` (static factory using `ConfigurationManager`), `DbInitializer` (seed data)
> - Services: `NotificationService` (MSMQ producer/consumer, JSON via Newtonsoft), `LoggingService` (empty file, no-op)
> - `App_Start/`: `RouteConfig.cs` (one conventional route + `IgnoreRoute`), `FilterConfig.cs` (global `HandleErrorAttribute` only — auth filter commented out), `BundleConfig.cs` (script/CSS bundles)
> - `Global.asax.cs`: wires routes/filters/bundles, calls `DbInitializer.Initialize` via `DbContextOptionsBuilder` built from `ConfigurationManager`
> - `PaginatedList.cs`: framework-agnostic, no changes needed
> - Views: 27 `.cshtml` — standard Razor (`Html.ActionLink/BeginForm/LabelFor/EditorFor/DisplayFor/ValidationMessageFor/ValidationSummary`), `@Scripts.Render`/`@Styles.Render` in `_Layout.cshtml` and all `Create`/`Edit` views
> - Static assets: `Content/`, `Scripts/` — must move to `wwwroot/`
> - `Web.config`: connection string (LocalDB), `appSettings` (`NotificationQueuePath`, webpages/client-validation flags), binding redirects (irrelevant to net10.0), no custom config sections, no auth config
>
> ### Compatibility Findings
>
> - **No wire-contract / OData / Web API concerns** — only one `JsonResult` (`NotificationsController`), uses `JsonRequestBehavior.AllowGet` which has no Core equivalent (`Json()` always allows GET in Core).
> - **No authentication/authorization** — no `FormsAuthentication`, membership, OWIN/Katana, `[Authorize]`, or `<authorization>` rules. Global `AuthorizeAttribute` is commented out. No auth migration phase needed.
> - **Minimal TempData usage** — one `TempData["ErrorMessage"]` call; supported out of the box in Core.
> - **No third-party DI container** — manual `new`/static-factory DI today; convert to constructor injection via `Program.cs`.
> - **No `HttpContext.Current` static access** outside of `Server.MapPath` for file uploads.
> - **File upload**: `CoursesController` uses `HttpPostedFileBase` + `Server.MapPath(...).SaveAs(...)` → needs `IFormFile` + `IWebHostEnvironment`.
> - **`TryUpdateModel` string-list overload** (`InstructorsController.Edit`) has no direct Core equivalent — needs rewrite to async expression-based `TryUpdateModelAsync`.
> - **Bundling (`System.Web.Optimization`)** has no Core equivalent — replace with direct `<script>`/`<link>` tags against files moved to `wwwroot`.
> - **`System.Messaging` (MSMQ)** does not exist at all in .NET Core/.NET 5+ — migrate to `MSMQ.Messaging` NuGet (namespace-compatible drop-in, available for `netstandard2.0`, verified compatible with `net10.0`); move `NotificationQueuePath` to `appsettings.json` via Options pattern.
> - **EF Core already in place** — only needs a version bump (3.1.32 → EF Core 10 track) plus provider/package compatibility pass (`Microsoft.Data.SqlClient`, `Microsoft.EntityFrameworkCore.SqlServer`). No EDMX/EF6 migration required.
>
> ### Package Actions (from `packages.config`)
>
> | Package | Current | Action |
> |---|---|---|
> | Microsoft.AspNet.Mvc / Razor / WebPages / Web.Optimization | 5.2.9 / 3.2.9 / 3.2.9 / 1.1.3 | **Remove** — superseded by ASP.NET Core shared framework |
> | Microsoft.EntityFrameworkCore* (6 packages) | 3.1.32 | Upgrade to latest EF Core compatible with net10.0 |
> | Microsoft.Data.SqlClient(.SNI.runtime) | 2.1.4 / 2.1.1 | Upgrade to latest |
> | Microsoft.Extensions.* (Caching/Configuration/DependencyInjection/Logging/Options/Primitives) | 3.1.32 | Superseded by shared framework in net10.0; any explicit remaining refs upgraded |
> | Newtonsoft.Json | 13.0.3 | Keep, upgrade to latest 13.x (explicitly requested; used by `NotificationService`) |
> | Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Microsoft.Web.Infrastructure, WebGrease, Antlr, Microsoft.jQuery.Unobtrusive.Validation | various | **Remove** — legacy ASP.NET shims, no Core need |
> | bootstrap, jQuery, jQuery.Validation, Modernizr | 5.3.3 / 3.7.1 / 1.21.0 / 2.6.2 | Keep as static assets moved to `wwwroot/lib` |
> | Microsoft.Identity.Client, NETStandard.Library, System.* BCL shim packages | various | **Remove** — supplied by net10.0 shared framework |
>
> No CVEs were identified for the current package set via this manual review (automated vulnerability
> scanning was unavailable in this environment); regardless, every outdated package above is upgraded
> to its latest supported version as part of this upgrade, addressing any undetected vulnerabilities.
>
> ### Risks
>
> 1. **MSBuild tooling gap on this build agent** — cannot validate the pre-upgrade legacy build; validation happens post-conversion once the project is SDK-style (builds with `dotnet` CLI on Linux).
> 2. **MSMQ is Windows-only at runtime** — `MSMQ.Messaging` compiles/restores on Linux but the queue feature cannot be functionally exercised outside Windows (pre-existing constraint, not introduced by this upgrade).
> 3. **Bundling/minification behavior change** — scripts/styles served unbundled/unminified; functionally equivalent.
> 4. **No automated tests exist** — `passUnitTests=true` is satisfied vacuously; per `generateNewUnitTests=false`, no new test project is created.
>
> ### Strategy
>
> Single project, **in-place** conversion (per `migrating-aspnet-framework-to-core` orchestration skill — no side-by-side host, nothing to migrate incrementally into). Proceeding directly to Planning.

---

## Automated Template (unpopulated — tool could not load the project, see note above)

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




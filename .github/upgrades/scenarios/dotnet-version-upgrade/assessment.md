> **⚠️ Tooling note**: The automated `generate_dotnet_upgrade_assessment` analyzer could not load
> `ContosoUniversity.csproj` — it is a legacy ASP.NET Web Application project
> (`ProjectTypeGuids` includes `{349c5851-65df-11da-9384-00065b846f21}`) whose MSBuild import,
> `Microsoft.WebApplication.targets`, ships only with Visual Studio on Windows and is not present on
> this Linux agent. The tables below were therefore populated via **manual source analysis**
> (reading `packages.config`, `Web.config`, `Global.asax.cs`, `App_Start/*`, `Controllers/*`,
> `Models/*`, `Data/*`, `Services/*`, and all `Views/*.cshtml`) rather than the automated analyzer.

# Projects and dependencies analysis (manual)

This document provides a comprehensive overview of the project and its dependencies in the context of upgrading to net10.0 / ASP.NET Core MVC.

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
| Total Projects | 1 | Requires upgrade |
| Total NuGet Packages (packages.config) | 43 | Most incompatible with net10.0 as-is |
| Controllers | 6 | BaseController, Home, Students, Courses, Instructors, Departments, Notifications |
| Views (.cshtml) | 27 | System.Web.Mvc Razor views, mostly portable to ASP.NET Core HtmlHelper syntax |
| Proposed Target Framework | net10.0 |  |

### Projects Compatibility

| Project | Current TFM | Target TFM | Difficulty | Package Issues | API Issues | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| ContosoUniversity.csproj | net48 (legacy, non-SDK) | net10.0 (SDK-style) | High | Many (System.Web.* stack) | Many (System.Web, System.Messaging, HttpPostedFileBase, Server.MapPath) | ASP.NET MVC 5 web app → ASP.NET Core MVC |

### Package Compatibility (packages.config → target)

| Package | Current | Action |
| :--- | :---: | :--- |
| Microsoft.AspNet.Mvc / WebPages / Razor / Web.Optimization | 5.2.9 / 3.2.9 / 3.2.9 / 1.1.3 | ❌ Remove — replaced by built-in ASP.NET Core MVC (`Microsoft.NET.Sdk.Web`), no bundling package needed (serve static files directly) |
| Microsoft.EntityFrameworkCore(.*) | 3.1.32 | 🔄 Upgrade to latest 10.x (out of support, pre-dates .NET Core 3.1 EOL) |
| Microsoft.Data.SqlClient(.SNI.runtime) | 2.1.4 / 2.1.1 | 🔄 Upgrade to latest 6.x (via `Microsoft.EntityFrameworkCore.SqlServer`, SNI runtime no longer needed) |
| Microsoft.Extensions.* (DI, Logging, Configuration, Caching, Options, Primitives) | 3.1.32 | ❌ Remove explicit refs — provided transitively by the ASP.NET Core 10 shared framework |
| Newtonsoft.Json | 13.0.3 | ✅ Keep (still used by NotificationService for queue message serialization); compatible with net10.0 |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform, WebGrease, Antlr, Microsoft.Web.Infrastructure, Microsoft.jQuery.Unobtrusive.Validation, NETStandard.Library, System.* polyfills (Buffers/Memory/Collections.Immutable/etc.) | various | ❌ Remove — artifacts of the old System.Web/.NET Framework stack, unnecessary on net10.0 |
| bootstrap, jQuery, jQuery.Validation, Modernizr | 5.3.3 / 3.7.1 / 1.21.0 / 2.6.2 | ✅ Keep as static `wwwroot` assets (no longer NuGet-managed; served as static files) |
| Microsoft.Identity.Client | 4.21.1 | ❌ Remove — unused (no Azure AD/MSAL code present) |

### API Compatibility — Top Migration Challenges

| Technology / API | Where Used | Migration Path |
| :--- | :--- | :--- |
| `System.Web.Mvc` (`Controller`, `ActionResult`, `HttpPostedFileBase`, `JsonRequestBehavior`, `HttpNotFoundHandler`, `[Bind(Include=...)]`) | All controllers | `Microsoft.AspNetCore.Mvc` (`Controller`, `IActionResult`, `IFormFile`, `[Bind(...)]` without named `Include`); `Json()` always allows GET |
| `System.Web.Optimization` (`BundleConfig`, `@Scripts.Render`, `@Styles.Render`) | `App_Start/BundleConfig.cs`, `_Layout.cshtml` | Remove bundling package; reference static files directly from `wwwroot` via `<script>`/`<link>` tags (or `Microsoft.AspNetCore.StaticFiles` + optional client build tooling) |
| `System.Web.Routing` (`RouteConfig`, `RouteCollection`) | `App_Start/RouteConfig.cs`, `Global.asax.cs` | `app.MapControllerRoute(...)` in `Program.cs` |
| `GlobalFilters` / `HandleErrorAttribute` | `App_Start/FilterConfig.cs` | `UseExceptionHandler` / `UseStatusCodePagesWithReExecute` middleware in `Program.cs` |
| `HttpApplication` / `Global.asax(.cs)` | `Global.asax.cs` | `Program.cs` minimal hosting (`WebApplication.CreateBuilder`) |
| `System.Configuration.ConfigurationManager` (connection strings, appSettings) | `SchoolContextFactory`, `NotificationService` | `IConfiguration` / `appsettings.json`, injected via DI |
| `Server.MapPath` | `CoursesController` file upload | `IWebHostEnvironment.WebRootPath` injected via DI |
| `HttpContext.Current` | `Views/Shared/Error.cshtml` (`IsDebuggingEnabled`) | `IWebHostEnvironment.IsDevelopment()` passed to the view / `IHostEnvironment` |
| `System.Messaging` (MSMQ) | `Services/NotificationService.cs` | **No cross-platform .NET Core equivalent.** Replaced with an in-process `ConcurrentQueue<Notification>`-backed singleton service (see Decisions in `scenario-instructions.md`) |
| `@model System.Web.Mvc.HandleErrorInfo` | `Views/Shared/Error.cshtml` | Replace with the existing `ErrorViewModel` + standard ASP.NET Core error-handling pattern |
| `packages.config` | Project root | `PackageReference` in SDK-style csproj |
| Non-SDK-style `.csproj` with `Microsoft.WebApplication.targets` import | `ContosoUniversity.csproj` | Rewrite as `Microsoft.NET.Sdk.Web` SDK-style project targeting `net10.0` |

## Estimated Scope

- 1 project, ~1,800 LOC across Controllers/Models/Data/Services (excluding Views)
- 27 Razor views — most HtmlHelper calls (`Html.ActionLink`, `Html.EditorFor`, `Html.DisplayFor`,
  `Html.BeginForm`, `Html.AntiForgeryToken`, `Html.ValidationSummary`, etc.) are supported unchanged
  by `Microsoft.AspNetCore.Mvc.ViewFeatures`' `IHtmlHelper` — expect low view-level churn except for
  bundling (`@Scripts.Render`/`@Styles.Render`) and the `Error.cshtml` model type
- Data layer already uses `Microsoft.EntityFrameworkCore` (not EF6) — version bump + provider update,
  no ORM migration needed
- Primary risk areas: project file rewrite, hosting model change (`Global.asax` → `Program.cs`),
  file upload (`HttpPostedFileBase` → `IFormFile`), and MSMQ replacement



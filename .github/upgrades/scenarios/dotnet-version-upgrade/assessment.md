# Projects and Dependencies Analysis — ContosoUniversity

> **Note on tooling**: `generate_dotnet_upgrade_assessment` could not evaluate this project via
> MSBuild in this sandbox — the legacy web-application project type requires
> `Microsoft.WebApplication.targets`, which ships only with Visual Studio / the full MSBuild
> toolset on Windows and is not present in this Linux CLI environment. The tool returned an
> empty analysis (0 projects). The findings below were produced by direct manual inspection of
> the repository (project file, `packages.config`, controllers, views, `Data/`, `Services/`,
> `App_Start/`, `Global.asax.cs`, `Web.config`) in place of the automated assessment.

## Executive Summary

| Metric | Value |
|---|---|
| Total Projects | 1 (`ContosoUniversity.csproj`) |
| Project Type | ASP.NET MVC 5 Web Application (old-style csproj, `packages.config`) |
| Current Target Framework | .NET Framework 4.8 (`v4.8`) |
| Proposed Target Framework | net10.0 |
| Total Code Files (`*.cs`) | 24 |
| Total Lines of Code (`*.cs`) | ~1,979 |
| Test Projects | None found in solution |
| Solution Projects | 1 (single-project solution) |

## Projects Compatibility

| Project | Current TFM | SDK-style? | Difficulty | Description |
|---|---|---|---|---|
| ContosoUniversity.csproj | net48 | No (legacy, `packages.config`) | High | ASP.NET MVC 5 web app with System.Web, System.Messaging (MSMQ), EF Core 3.1 data layer |

## Package Compatibility (from `packages.config`, 43 packages)

| Status | Package(s) | Notes |
|---|---|---|
| ✅ Already modern / net10-compatible | Newtonsoft.Json 13.0.3, Microsoft.Data.SqlClient 2.1.4 | Will bump Microsoft.Data.SqlClient to latest supported |
| ⚠️ Needs major bump | Microsoft.EntityFrameworkCore* 3.1.32 (6 packages) | EF Core 3.1 is long out of support; upgrade to EF Core 10 (aligns with net10.0) |
| ⚠️ Needs major bump | Microsoft.Extensions.* 3.1.32 (8 packages) | Superseded by the BCL-provided versions that ship with net10.0 SDK; most become implicit/no-op after SDK-style conversion |
| ❌ Removed (ASP.NET MVC 5 / System.Web stack, no net10 equivalent) | Microsoft.AspNet.Mvc 5.2.9, Microsoft.AspNet.Razor 3.2.9, Microsoft.AspNet.Web.Optimization 1.1.3, Microsoft.AspNet.WebPages 3.2.9, Microsoft.jQuery.Unobtrusive.Validation, Microsoft.Web.Infrastructure, WebGrease, Antlr | Entire System.Web/MVC5 stack replaced by ASP.NET Core MVC (built into the net10.0 SDK, no package needed) |
| ⚠️ Platform-specific, no direct net10 equivalent | (implicit) `System.Messaging` via framework assembly reference, used by `Services/NotificationService.cs` for MSMQ | `System.Messaging` is not available on .NET Core/.NET 10. Replace with the `MSMQ.Messaging` NuGet package (same API surface, different namespace) per the `migrating-to-msmq-messaging` pattern. MSMQ itself remains a Windows-only runtime dependency regardless of package; code must degrade gracefully on non-Windows/no-MSMQ hosts since this app now targets a cross-platform runtime. |
| ℹ️ Client-side libraries (bootstrap, jQuery, jQuery.Validation, Modernizr) | Kept as static assets, moved to `wwwroot`, no longer NuGet-managed via `packages.config` |
| ℹ️ `Microsoft.Identity.Client`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `NETStandard.Library`, `System.ComponentModel.Annotations`, misc `System.*` polyfills (Buffers, Memory, etc.) | Not referenced directly in app code; polyfills for net48 that become redundant/implicit on net10.0 and can be dropped |

No CVEs were identified against the pinned versions during manual review, but several packages
(EF Core 3.1.x, Microsoft.Extensions.* 3.1.x) are multiple major versions behind current support
and are superseded as part of this upgrade regardless.

## API / Technology Compatibility Issues (manual inventory)

| Technology / API | Where used | Impact |
|---|---|---|
| `System.Web.Mvc` (Controller, ActionResult, Bind, ValidateAntiForgeryToken, JsonRequestBehavior) | All 6 controllers, `BaseController` | No equivalent on net10 — rewrite against `Microsoft.AspNetCore.Mvc` |
| `System.Web.Routing` / `RouteConfig.cs` | `App_Start/RouteConfig.cs`, `Global.asax.cs` | Replace with ASP.NET Core endpoint routing (`MapControllerRoute`) in `Program.cs` |
| `System.Web.Optimization` (Bundles) / `BundleConfig.cs` | `App_Start/BundleConfig.cs`, `Views/Shared/_Layout.cshtml` (`@Scripts.Render`, `@Styles.Render`) | No built-in equivalent; migrate static assets to `wwwroot` and reference directly, or adopt a bundler. Given the app's size (4 small bundles), direct `<script>`/`<link>` references are used |
| `HttpApplication` / `Global.asax` lifecycle (`Application_Start`) | `Global.asax.cs` | Replace with `Program.cs` minimal hosting model |
| `HttpPostedFileBase`, `Server.MapPath` | `Controllers/CoursesController.cs` (teaching-material image upload) | Replace with `IFormFile` and `IWebHostEnvironment.WebRootPath`/`ContentRootPath` |
| `System.Configuration.ConfigurationManager` (`AppSettings`, `ConnectionStrings`) | `Global.asax.cs`, `Data/SchoolContextFactory.cs`, `Services/NotificationService.cs` | Replace with `IConfiguration` / options pattern, bound from `appsettings.json` |
| `System.Messaging` (`MessageQueue`, `Message`, `XmlMessageFormatter`) | `Services/NotificationService.cs` | Not available on .NET Core. Swap to `MSMQ.Messaging` NuGet package; guard construction so the app still starts on hosts without MSMQ (e.g., Linux CI, containers) |
| `System.Web.Mvc.HandleErrorAttribute` global filter | `App_Start/FilterConfig.cs` | Replace with ASP.NET Core exception-handling middleware (`UseExceptionHandler`) |
| `[Bind(Include = "...")]` | Courses/Departments/Instructors controllers | ASP.NET Core `[Bind("Prop1,Prop2")]` (no named `Include` parameter) |
| `TryUpdateModel(model, prefix, includeExpr...)` | `InstructorsController.Edit` | ASP.NET Core `TryUpdateModelAsync` (async) |
| `ViewBag` | `HomeController`, views | Supported as-is in ASP.NET Core MVC — no change needed |
| EF Core `DbContext` (`SchoolContext`), fluent configuration (TPH discriminator, composite keys) | `Data/SchoolContext.cs` | Already EF Core — upgrade package version only, API is unchanged for this model |
| Data annotations model validation | `Models/*.cs` | Carries over as-is; client-side unobtrusive validation re-wired via `_ValidationScriptsPartial` equivalent |

## Wire-Contract / JSON Endpoint Review

`NotificationsController.GetNotifications` / `MarkAsRead` return `JsonResult` built from anonymous
objects and the `Notification` model. This endpoint is consumed **only** by the app's own
same-origin script (`Scripts/notifications.js`, `fetch('/Notifications/GetNotifications', ...)`);
there is no OData package, no custom `MediaTypeFormatter`/serializer, no documented external API
contract, and no third-party consumer evidence in the repository. Per the `migrating-webapi-odata`
compatibility gate, this is recorded as **NOT APPLICABLE** (internal-only, no pinned external wire
contract) — the gate's STOP conditions (Atom formatters, custom OData serializer, pinned external
shape, explicit repository hint to preserve a contract) are all absent.

The existing MVC 5 `JsonResult` serializer (`JavaScriptSerializer`) preserves CLR member names
(PascalCase), and `Scripts/notifications.js` reads `notification.Operation`, `.EntityType`,
`.Message`, `.CreatedAt`, `.CreatedBy` — i.e. PascalCase. To avoid a client-visible behavior
change, System.Text.Json will be configured with `PropertyNamingPolicy = null` (preserve CLR
names) for this project, matching the documented "proven source policy preserves CLR property
names" recipe.

## Risks / Notes for Planning

1. **No automated assessment data available** (see tooling note above) — planning and execution
   rely on the manual inventory in this document plus the `migrating-aspnet-framework-to-core`
   skill's standard phase sequence.
2. **MSMQ/System.Messaging** has no cross-platform .NET Core equivalent; behavior will be
   best-effort preserved via `MSMQ.Messaging`, with defensive error handling so the app remains
   usable on hosts without MSMQ (this CI environment included).
3. **No test projects exist** in the solution — `passUnitTests` / `generateNewUnitTests=false`
   criteria are trivially satisfied (no tests to run, none to generate); validation relies on a
   successful build.
4. Single-project solution with no project-to-project dependencies — All-at-Once strategy per the
   .NET Framework migration override rule (single project ⇒ All-at-Once), executed as a single
   in-place migration task (not side-by-side, per explicit user requirement to migrate fully to
   ASP.NET Core MVC).

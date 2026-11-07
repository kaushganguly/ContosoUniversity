# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

> **Note on tooling**: The automated `generate_dotnet_upgrade_assessment` analyzer could not fully
> evaluate this project via MSBuild because the legacy ASP.NET MVC 5 web application project
> (`ContosoUniversity.csproj`) imports `Microsoft.WebApplication.targets`, which ships with Visual
> Studio's web tooling and is not present on this Linux build host. This is expected for a
> non-SDK-style ASP.NET web project outside Windows/VS. The findings below were produced by manual
> inspection of the codebase (controllers, views, `Web.config`, `packages.config`, `Global.asax`,
> data access, and services) and are used in place of the automated report.

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | Requires upgrade |
| Total NuGet Packages (packages.config) | 42 | Mixed — see Package Compatibility |
| Total Code Files (cs) | ~26 | |
| Total Lines of Code (cs, approx.) | ~1,930 | |
| Views (.cshtml) | 19 | Razor views — mostly portable to ASP.NET Core Razor |
| Proposed Target Framework | net10.0 | |
| Estimated effort | Medium | Small app, but full MVC5→ASP.NET Core rewrite + MSMQ replacement required |

### Projects Compatibility

| Project | Current TFM | Target TFM | Difficulty | Project Style | Description |
| :--- | :---: | :---: | :---: | :---: | :--- |
| ContosoUniversity.csproj | net48 (v4.8) | net10.0 | High | Legacy (non-SDK) | ASP.NET MVC 5 web app (System.Web), EF Core 3.1 data layer, MSMQ-based notifications |

**Why "High" difficulty**: this is not a simple TFM retarget. `System.Web`/ASP.NET MVC 5 has no
direct runtime equivalent on modern .NET — the web layer must be rewritten on ASP.NET Core MVC
(Kestrel/hosting model, routing, filters, bundling, `Server.MapPath` → `IWebHostEnvironment`,
`HttpPostedFileBase` → `IFormFile`, `Web.config` → `appsettings.json` + Generic Host). In addition,
`System.Messaging` (MSMQ client) has **no replacement in .NET (Core) on any OS** — it is a legacy
Windows-only API not supported beyond .NET Framework, so `NotificationService` must be
re-implemented on a cross-platform mechanism.

### Package Compatibility (from packages.config)

| Status | Packages |
| :--- | :--- |
| ✅ Already modern / net10-compatible (update version only) | `Microsoft.EntityFrameworkCore*` (3.1.32 → EF Core 9/10), `Microsoft.Data.SqlClient` (2.1.4 → latest), `Newtonsoft.Json` (13.0.3, keep or replace with `System.Text.Json`), `Microsoft.Extensions.*` (3.1.32 → 10.x, superseded by framework-provided versions) |
| ⚠️ Framework-only / must be removed, replaced by ASP.NET Core built-ins | `Microsoft.AspNet.Mvc` 5.2.9, `Microsoft.AspNet.Razor` 3.2.9, `Microsoft.AspNet.WebPages` 3.2.9, `Microsoft.AspNet.Web.Optimization` 1.1.3, `Microsoft.jQuery.Unobtrusive.Validation`, `Microsoft.Web.Infrastructure`, `WebGrease` |
| ⚠️ Client-side libs, keep but modernize delivery | `bootstrap` 5.3.3, `jQuery` 3.7.1, `jQuery.Validation` 1.21.0, `Modernizr` 2.6.2 (move to `wwwroot` + `libman`/CDN, no more `System.Web.Optimization` bundling) |
| 🔴 No modern replacement — requires redesign | `System.Messaging` (MSMQ, implicit framework reference used by `NotificationService`) — not a NuGet package, but a `System.Web`-era Windows-only API |
| ➖ Legacy/transitive, drop | `Antlr` 3.4.1.9004 (Razor-generator era dependency), `NETStandard.Library` 2.0.3, `System.Buffers`, `System.Memory`, `System.Runtime.CompilerServices.Unsafe`, `System.Threading.Tasks.Extensions`, `System.Collections.Immutable`, `System.ComponentModel.Annotations`, `System.Numerics.Vectors`, `System.Diagnostics.DiagnosticSource` — all built into the modern .NET BCL, remove explicit references |
| ➖ Auth libs, unused | `Microsoft.Identity.Client` 4.21.1 — no visible usage found (no auth in controllers); verify and drop if unused |

### API / Technology Compatibility — Top Migration Challenges

| Technology / API | Where Used | Category | Migration Path |
| :--- | :--- | :---: | :--- |
| `System.Web.Mvc` (Controller, ActionResult, HttpPostedFileBase, Bind, JsonResult, HttpStatusCodeResult) | All 6 controllers | 🔴 Binary incompatible | `Microsoft.AspNetCore.Mvc` — `Controller`→ same name (different namespace), `IActionResult`, `[Bind]` still exists, `HttpPostedFileBase`→`IFormFile`, `JsonRequestBehavior.AllowGet` has no meaning in ASP.NET Core (GET json allowed by default) |
| `Server.MapPath(...)` | `CoursesController` (teaching material upload) | 🔴 Binary incompatible | Inject `IWebHostEnvironment`, use `WebRootPath`/`ContentRootPath` + `Path.Combine` |
| `System.Web.Optimization` (`BundleConfig`, `BundleTable`, `ScriptBundle`/`StyleBundle`) | `App_Start/BundleConfig.cs`, `Global.asax.cs`, `_Layout.cshtml` | 🔴 Binary incompatible | Replace with static files served from `wwwroot` (optionally bundle/minify at build time, or just reference files directly — app is small) |
| `RouteConfig` / `RouteCollection` / `RouteTable.Routes` | `App_Start/RouteConfig.cs`, `Global.asax.cs` | 🔴 Binary incompatible | ASP.NET Core endpoint routing — `app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")` |
| `FilterConfig` / `GlobalFilterCollection` | `App_Start/FilterConfig.cs` | 🔴 Binary incompatible | `MvcOptions.Filters` in `AddControllersWithViews(...)` |
| `HttpApplication` / `Global.asax(.cs)` / `Application_Start` | `Global.asax.cs` | 🔴 Binary incompatible | `Program.cs` top-level statements with the Generic Host (`WebApplication.CreateBuilder`) |
| `ConfigurationManager.AppSettings` / `ConnectionStrings` | `Global.asax.cs`, `NotificationService.cs` | 🟡 Source incompatible | `IConfiguration` (appsettings.json) injected via DI |
| `System.Messaging.MessageQueue` (MSMQ) | `Services/NotificationService.cs`, consumed by `NotificationsController`, `BaseController` | 🔴 No equivalent API — Windows-only, unsupported on modern .NET | Replace with an in-process notification mechanism available cross-platform, e.g. `System.Threading.Channels.Channel<Notification>` as a singleton service (keeps the same "producer enqueues / dashboard polls" behavior without an external broker). This is a design substitution, not a 1:1 API swap — documented as a Decision. |
| `@Html.BeginForm`, `@Html.ActionLink`, `@Html.DropDownList`, `@Html.ValidationSummary`, etc. in `.cshtml` | 19 Razor views | 🔵 Behavioral / source incompatible | ASP.NET Core `Microsoft.AspNetCore.Mvc.Rendering` HTML helpers — mostly same names/signatures; `@Html.AntiForgeryToken()` still exists; `Url.Action` same |
| `JsonRequestBehavior.AllowGet` | `NotificationsController.GetNotifications` | 🔵 Behavioral | Drop parameter — not needed in ASP.NET Core `Json(...)` |
| `[Bind(Include = "...")]` | `CoursesController`, others | 🟡 Source incompatible | Supported in ASP.NET Core MVC model binding (`[Bind(nameof(...))]`), but consider view models instead |
| `HttpStatusCodeResult` | `CoursesController`, others | 🟡 Source incompatible | `StatusCode(...)` / `BadRequest()` / `NotFound()` |
| `Web.config` `<system.web>`, `<appSettings>`, `<connectionStrings>`, `<runtime><assemblyBinding>` (binding redirects) | `Web.config` | 🟡 Source incompatible | `appsettings.json` (+ `appsettings.{Environment}.json`); binding redirects are obsolete under modern .NET (no GAC, no legacy assembly binding) |
| `Views/Web.config` (view engine registration) | `Views/Web.config` | 🟡 Source incompatible | Not needed — Razor view discovery is convention-based in ASP.NET Core; delete the file |
| EF Core 3.1.32 | `Data/SchoolContext.cs`, `DbInitializer.cs`, `SchoolContextFactory.cs` | 🔵 Behavioral (version upgrade only) | Already EF Core (not EF6) — straightforward upgrade to EF Core 9/10 package versions; watch for EF Core 3→9/10 behavior changes (e.g. `Single()` client-eval changes, query translation changes, `HasColumnType` unaffected) |

### Other Observations

- **No test project** exists in the solution today (`ContosoUniversity.sln` has exactly one
  project). Success criteria for this upgrade require `passUnitTests=true`; a test project needs
  to be created to have any tests to run (xUnit, targeting net10.0), covering at minimum data
  layer/service logic and/or controller actions, since none currently exist to validate regression.
- `Microsoft.Identity.Client` is referenced but no usage was found in the codebase — candidate for
  removal (needs confirmation during execution, not just assumption).
- Windows Authentication mentioned in `SETUP_TESTING_GUIDE.md`/`IISExpressWindowsAuthentication`
  is an IIS Express / web.config hosting setting, not application code — no code depends on
  `System.Web.Security` or role-based `[Authorize]` attributes (`FilterConfig` even comments out
  the global `AuthorizeAttribute`). No in-app authentication logic needs migrating.
- Teaching-material image upload (`CoursesController`) writes to `~/Uploads/TeachingMaterials/`
  via `Server.MapPath` — becomes `IWebHostEnvironment.WebRootPath` + `Path.Combine`, using
  `IFormFile.CopyToAsync`.
- Client assets (`bootstrap`, `jQuery`, `jQuery.Validation`, `Modernizr`) currently live under
  `Content/` and `Scripts/` and are referenced via `System.Web.Optimization` bundles — need to move
  to `wwwroot/lib` (or keep in place and serve as static files) and be referenced directly or via
  a lightweight bundling approach (no bundling package is required for an app this size).

## Risks

| Risk | Impact | Mitigation |
| :--- | :--- | :--- |
| MSMQ has no modern/cross-platform equivalent | High — `NotificationService` cannot compile/run as-is on .NET 10 | Replace with an in-process `Channel<T>`-based notification service (same producer/consumer shape, same `Notification` model, same controller contract) |
| No existing tests to validate behavior preservation | Medium | Create a minimal xUnit test project covering `SchoolContext`/`DbInitializer` seeding and the new notification service, plus a smoke test per controller action where feasible |
| EF Core 3.1 → EF Core 9/10 behavioral changes | Medium | Review LINQ translation warnings during build/run; `SchoolContext` uses TPH discriminator + composite keys — verify model still builds identically |
| Full Razor view rewrite surface (19 views) | Medium | Views are largely portable; most `@Html.*` helpers have 1:1 ASP.NET Core equivalents; `_ViewStart.cshtml`/`_Layout.cshtml` need `@model`/`@using` adjustments only |
| File upload path handling (`Server.MapPath`) | Low | Direct, well-known substitution (`IWebHostEnvironment`) |

## Conclusion

This is a small (~1,930 LOC) but structurally significant migration: full replacement of the
`System.Web`/ASP.NET MVC 5 hosting and routing model with ASP.NET Core MVC, project file conversion
to SDK-style targeting `net10.0`, `Web.config` → `appsettings.json`, and a necessary design change
to replace MSMQ (no modern equivalent) with an in-process channel-based notification mechanism.
The EF Core data layer requires only a version bump, not a rewrite. A new test project will be
created since none exists today, to satisfy the `passUnitTests=true` success criterion.

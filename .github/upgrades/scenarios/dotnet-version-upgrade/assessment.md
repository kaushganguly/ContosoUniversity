# .NET Upgrade Assessment — ContosoUniversity

> **Note on tooling**: The MCP `generate_dotnet_upgrade_assessment` tool could not load
> `ContosoUniversity.csproj` in this environment — the Linux build agent lacks
> `Microsoft.WebApplication.targets` (a Visual-Studio-only MSBuild target required to
> evaluate legacy ASP.NET web application projects: `The imported project
> ".../WebApplications/Microsoft.WebApplication.targets" was not found`). This
> assessment was produced by direct source analysis of the repository instead.

## Executive Summary

| Metric | Value |
|---|---|
| Projects | 1 (`ContosoUniversity.csproj`) |
| Current TFM | `net48` (.NET Framework 4.8), non-SDK-style, `packages.config` |
| Target TFM | `net10.0` |
| Project type | ASP.NET MVC 5 web application (`System.Web`) |
| Controllers | 7 (Base, Home, Students, Courses, Instructors, Departments, Notifications) |
| Views | 25 `.cshtml` files (Razor, MVC5 `WebViewPage`) |
| Data access | EF Core 3.1.32 (already EF Core, code-first — **not** EF6/EDMX) |
| LOC (C#) | ~1,900 |
| Test projects | None found |
| Upgrade Strategy | **All-at-Once** (single project, no dependency graph) |
| Project Approach | **In-place rewrite** (≤10 controllers, small LOC, no CI-green constraint) |

## Key Findings

### 1. Non-SDK-style project / `packages.config`
`ContosoUniversity.csproj` uses the legacy `ToolsVersion="15.0"` format with
`packages.config` and `<Reference>`/`HintPath` entries. Must convert to SDK-style
`Microsoft.NET.Sdk.Web` with `<PackageReference>` items as part of the retarget
(format conversion and TFM/stack change happen together here because the old and
new web stacks cannot coexist in one project — see Project Approach below).

### 2. ASP.NET MVC 5 → ASP.NET Core MVC
Uses `System.Web`, `System.Web.Mvc` 5.2.9, `System.Web.Optimization` (bundling),
`System.Web.Razor`/`WebPages` 3.2.9. All controllers derive from a custom
`BaseController : Controller` (`System.Web.Mvc.Controller`). No authentication/
membership provider, no Forms Authentication, no OWIN — `FilterConfig` registers
only `HandleErrorAttribute` (commented-out `AuthorizeAttribute`). Routing is a
single conventional `MapRoute` in `RouteConfig` plus one `IgnoreRoute`. No Web API
controllers, no OData.

### 3. `Global.asax` / `App_Start`
`Global.asax.cs` (`HttpApplication.Application_Start`) wires `RouteConfig`,
`FilterConfig`, `BundleConfig`, and calls a custom `InitializeDatabase()` that
builds an EF Core `DbContextOptionsBuilder` from `ConfigurationManager`. All of
this must move to `Program.cs` (minimal hosting model) + middleware pipeline +
`DbInitializer.Initialize` call after `app.Build()`.

### 4. `Web.config`
- `connectionStrings:DefaultConnection` → move to `appsettings.json`
  `ConnectionStrings:DefaultConnection`.
- `appSettings` (`NotificationQueuePath`, validation flags) → move to
  `appsettings.json` (validation flags are MVC5-era client-validation settings,
  no longer needed under ASP.NET Core's built-in unobtrusive validation).
- `system.web`/`system.webServer`/`runtime` assembly binding redirects → not
  applicable under .NET (no GAC/binding-redirect model); drop entirely.
- `Views/Web.config` (Razor view web.config) → not used by ASP.NET Core Razor,
  remove.

### 5. `System.Messaging` (MSMQ) — cross-platform incompatibility
`Services/NotificationService.cs` uses `System.Messaging.MessageQueue` /
`Message` / `XmlMessageFormatter`, which do not exist in .NET (Core) — this is a
hard compile break. Official migration path is the `MSMQ.Messaging` NuGet
package (`#skill:migrating-to-msmq-messaging`): same type names, new namespace,
plus moving `NotificationQueuePath` from `ConfigurationManager` to the options
pattern (`IOptions<MessageQueueOptions>`) and registering `NotificationService`
for DI instead of `new NotificationService()` in `BaseController`.

### 6. Package inventory & target versions

| Package | Current | Action |
|---|---|---|
| Microsoft.AspNet.Mvc / Razor / WebPages / Web.Optimization | 5.2.9 / 3.2.9 / 3.2.9 / 1.1.3 | **Remove** — replaced by `Microsoft.NET.Sdk.Web` (built-in MVC, Razor, bundling via `wwwroot` static files) |
| Microsoft.Web.Infrastructure, WebGrease, Antlr | various | **Remove** — MVC5/ASP.NET-classic-only |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 2.0.1 | **Remove** — Roslyn is built into the SDK |
| Microsoft.EntityFrameworkCore* | 3.1.32 (EOL, out of support) | **Upgrade** → latest EF Core 10.x (`Microsoft.EntityFrameworkCore.SqlServer` 10.x) |
| Microsoft.Data.SqlClient / SNI.runtime | 2.1.4 / 2.1.1 | **Upgrade** → latest 6.x (SNI runtime no longer needed — modern SqlClient ships managed SNI) |
| Microsoft.Extensions.* (DI, Logging, Caching, Configuration, Options) | 3.1.32 | **Remove explicit refs** — provided transitively by `Microsoft.NET.Sdk.Web` / ASP.NET Core shared framework |
| Newtonsoft.Json | 13.0.3 | **Keep** (still used for queue message JSON serialization); no known vulnerability at 13.0.3 |
| Microsoft.Identity.Client | 4.21.1 | **Remove** — unused (no auth code references it) |
| System.Messaging (framework assembly) | n/a | **Replace** with `MSMQ.Messaging` NuGet package |
| jQuery / jQuery.Validation / bootstrap / Modernizr (NuGet front-end packages) | various | **Convert to static `wwwroot` assets** (already vendored under `Scripts`/`Content` — move under `wwwroot`, drop the NuGet front-end package entries which only existed to vendor files into a legacy ASP.NET project) |

No packages were found with known **critical** CVEs at their pinned versions, but
`Microsoft.EntityFrameworkCore 3.1.x` and `Microsoft.Data.SqlClient 2.1.4` are both
long out of support — upgrading both is required for `securityComplianceCheck`.

### 7. File upload / `Server.MapPath` / `HttpPostedFileBase`
`CoursesController` uses `Server.MapPath`, `HttpPostedFileBase`, `teachingMaterialImage.SaveAs`
— migrate to `IWebHostEnvironment.WebRootPath` / `IFormFile` / `CopyToAsync`.

### 8. Model binding / validation
Controllers use `[Bind(Include = "...")]` (MVC5 allow-list binding) and
`TryUpdateModel(instructorToUpdate, "", new[] {...})` (classic prefix-based
binder). ASP.NET Core model binding does not support `[Bind(Include=)]` the same
way (framework-level `BindAttribute` exists but is commonly replaced with
view-models); `TryUpdateModelAsync` is the Core equivalent for the instructor
update path. `[ValidateAntiForgeryToken]` has a direct Core equivalent.
Concurrency handling in `DepartmentsController.Edit` (`DbUpdateConcurrencyException`,
`RowVersion`) carries over to EF Core largely unchanged.

### 9. Error handling
`HomeController.Error`/`Unauthorized` views and `HandleErrorAttribute` → ASP.NET
Core uses `UseExceptionHandler`/`UseStatusCodePagesWithReExecute` middleware
instead of the attribute-based `HandleErrorAttribute`.

### 10. Routing
Single default route (`{controller}/{action}/{id}`) → `MapControllerRoute` in
`Program.cs` (`#skill:migrating-mvc-routing`).

## Risks

| Risk | Severity | Mitigation |
|---|---|---|
| `System.Messaging` has no first-party .NET Core API | High (compile break) | `MSMQ.Messaging` package; runtime MSMQ behavior is Windows-only but this matches existing Windows-only MSMQ semantics — no behavior change, only API surface |
| EF Core 3.1 → 10 is a 6-major-version jump | Medium | 3.1→10 query/LINQ-translation behavior changes are narrow for this codebase (simple LINQ, `Include`/`ThenInclude`, no raw SQL); validate via build + manual review of LINQ queries |
| `[Bind(Include=)]` semantics | Low | Preserve same explicit property allow-lists using ASP.NET Core `[Bind(nameof(...))]`/view-model equivalent |
| No automated tests exist | Low (no regression safety net) | `generateNewUnitTests=false` per task instructions — rely on successful build + manual code-path review |

## Upgrade Options (confirmed — Automatic mode, no applicable alternatives to show)

- **Strategy**: All-at-Once *(single project; no dependency graph to tier)*
- **Project Approach**: In-place rewrite *(≤10 controllers, ~1,900 LOC, low complexity, no CI-green/continuous-deployment constraint stated)*
- **Package Management (CPM)**: Not applicable *(single-project solution)*
- **Entity Framework**: Not applicable *(already EF Core, not EF6)*
- **Test Coverage generation**: Skip *(user explicitly set `generateNewUnitTests=false`)*

## Next Step

Proceed to Planning (`plan.md`) — All-at-Once / In-place rewrite strategy.

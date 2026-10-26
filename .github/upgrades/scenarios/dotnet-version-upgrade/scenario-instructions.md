# Scenario Instructions — dotnet-version-upgrade

## Scenario Spec

- TaskId: 001-upgrade-dotnet-to-net10
- Source: ASP.NET MVC (.NET Framework 4.8), legacy-style project
- Target: .NET 10.0 (net10.0), SDK-style project, ASP.NET Core MVC
- Scope: ContosoUniversity.csproj (single project solution)
- Requirements: SDK-style conversion, ASP.NET MVC → ASP.NET Core MVC migration, dependency updates, API compatibility fixes
- Success Criteria: passBuild=true, generateNewUnitTests=false, passUnitTests=true, securityComplianceCheck=true

## User Preferences

### Execution Style
- Flow Mode: **Automatic** — do not pause for confirmation at any stage; only pause if genuinely blocked (missing info, destructive ambiguous decision). Surface assessment/plan/progress without blocking.
- generateNewUnitTests = false — do not author new unit tests; only ensure existing tests (if any) pass.

### Technical Preferences
- Target framework: net10.0 (explicitly requested by user, no alternative framework confirmation needed)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: Web Projects: In-place rewrite

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs

### Modernization
- Assembly Binding Redirects: Document and Review Before Removing
- Nullable Reference Types: Leave Disabled

## Strategy
**Selected**: All-At-Once
**Rationale**: Single project solution (ContosoUniversity.csproj only) on .NET Framework — no dependency graph to manage, so the Framework-detected override resolves to All-at-Once rather than Bottom-Up.

### Execution Constraints
- Single atomic upgrade — SDK-style conversion is a separate task (stays on net48), then TFM + ASP.NET Core migration happens together in one pass
- Build and fix all compilation errors in one bounded pass after the core upgrade task — not an iterative "rebuild forever" loop
- Testing happens AFTER the atomic upgrade completes successfully
- Web project uses In-place rewrite (not side-by-side) — no scaffold/migrate task pair, no YARP proxy, old project is fully replaced
- System.Web Adapters NOT used — migrate all System.Web usage directly to native ASP.NET Core APIs (HttpContext, IFormFile, etc.)
- Commit Strategy: Single Commit at End (matches All-at-Once strategy)

## Decisions

- Working branch `upgrade/net10-migration` created from `main` before scenario initialization (git repo had clean working tree).
- Environment note: This Linux build agent lacks `Microsoft.WebApplication.targets` (VS web tooling) under the installed .NET SDKs. A minimal no-op stub was created at
  `/usr/share/dotnet/sdk/10.0.403/Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`
  solely to allow MSBuild evaluation of the legacy project by assessment/conversion tooling. This stub only defines no-op `_WppCopyWebApplication`/`MvcBuildViews` targets and a `WebProjectOutputDir` property; it has no effect on the final SDK-style/ASP.NET Core project (which will not import it at all). This is a local, non-repo, environment-only workaround and is not part of the committed solution.
- Task 02 (SDK-style conversion) completed structurally: `ContosoUniversity.csproj` converted to SDK-style (`Microsoft.NET.Sdk.Web`), `packages.config` (45 packages) migrated to `PackageReference`, dead `CopySQLClientNativeBinaries` MSBuild target removed (referenced non-existent `packages\` folder path), `GenerateAssemblyInfo=false` added to avoid duplicate assembly attribute errors against `Properties/AssemblyInfo.cs`. `dotnet restore` succeeds cleanly on `net48`.
  - **Environment limitation**: full `net48` build validation (the planning task's literal "still builds on net48" done-when criterion) cannot be completed on this Linux sandbox — `System.Web`, `System.Web.Mvc`, `System.Web.Optimization`, `System.Web.Routing` etc. are Windows-only .NET Framework GAC assemblies with no NuGet-distributable reference-assembly package (unlike mscorlib-family BCL types covered by `Microsoft.NETFramework.ReferenceAssemblies`). The only 9 remaining build errors after conversion are exactly these `System.Web.*` missing-namespace errors — confirming the SDK-style conversion itself introduced no new issues (no MSBuild/NuGet/package-resolution errors). Proceeding directly to task 03 (net10.0 + ASP.NET Core retarget), which removes the `System.Web` dependency entirely and will be fully buildable in this environment — the real `passBuild=true` success criterion applies to the net10.0 result.
- MCP task-tracking backend (`start_task`/`complete_task`) returns a persistent error: "plan.md exists but could not be parsed into tasks ... restore its internal LLM client" on every retry (confirmed not a plan-format issue — plan.md follows the required template). This is a backend infrastructure fault in this sandbox, not something fixable by editing plan.md. Tracking progress instead via session SQL todos and this file; will keep retrying start_task/complete_task periodically in case the backend recovers, but proceeding with the actual migration work regardless since that is the user's real deliverable.
- Task 03 (net10.0 retarget + ASP.NET Core MVC migration) completed:
  - `ContosoUniversity.csproj` retargeted `net48` → `net10.0`. Removed all legacy ASP.NET MVC/Razor/Optimization/WebGrease/Antlr/Modernizr/jQuery*/bootstrap NuGet packages (no longer needed — replaced by CDN references for client-side libs, see below). Removed `<Reference Include="System.Messaging">` and other legacy `<Reference>` items (System.Configuration, System.Net.Http, netstandard, etc.) — all obsolete under the modern SDK/TFM.
  - Package upgrades: `Microsoft.EntityFrameworkCore*` 3.1.32 → 10.0.14, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (fixes the assessment's flagged vulnerability), `Microsoft.Identity.Client` 4.21.1 → 4.91.1, `Newtonsoft.Json` 13.0.3 → 13.0.4. Added `MSMQ.Messaging` 1.0.4 (replaces `System.Messaging` per the `migrating-to-msmq-messaging` skill — same API surface, new namespace).
  - **Security compliance**: `dotnet restore` surfaced two *transitive* vulnerability warnings not present in the original assessment (NU1904 `System.Drawing.Common` 4.7.0 critical, pulled in by `MSMQ.Messaging`; NU1902/NU1903 `System.Security.Cryptography.Pkcs` 9.0.18 moderate+high, pulled in transitively) — both resolved by pinning direct `PackageReference`s to the latest stable patched versions (`System.Drawing.Common` 10.0.14, `System.Security.Cryptography.Pkcs` 10.0.14). `dotnet restore` now reports zero vulnerability warnings.
  - Created `Program.cs` (minimal hosting model) replacing `Global.asax`/`Global.asax.cs`/`App_Start/{RouteConfig,FilterConfig,BundleConfig}.cs`. Registers `AddControllersWithViews()`, `AddDbContext<SchoolContext>`, `Configure<MessageQueueOptions>`, `AddSingleton<NotificationService>`; maps the same default `{controller=Home}/{action=Index}/{id?}` route; runs `DbInitializer.Initialize` once at startup against a DI scope (same behavior as the original `Application_Start`).
  - Created `appsettings.json` / `appsettings.Development.json` migrating the `DefaultConnection` connection string (added `TrustServerCertificate=True`, standard for modern SqlClient/TLS defaults) and the `NotificationQueuePath` → `MessageQueue:QueuePath` setting. Removed `Web.config` (and `Views/Web.config`, replaced by `Views/_ViewImports.cshtml`).
  - DI conversion: `BaseController` now takes `SchoolContext`/`NotificationService` via constructor injection (previously `SchoolContextFactory.Create()` / `new NotificationService()`); `SchoolContextFactory.cs` removed. All 6 concrete controllers updated to call `base(context, notificationService)`; `CoursesController` additionally injects `IWebHostEnvironment` for file-upload path resolution.
  - `NotificationService` migrated from `System.Messaging` to `MSMQ.Messaging` (namespace swap only, per the skill's API-compatibility guarantee); queue path now comes from `IOptions<MessageQueueOptions>` instead of `ConfigurationManager`.
  - Controller API migration across all 6 controllers: `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc` (+ `.Rendering` for `SelectList`), `HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`, `HttpNotFound()` → `NotFound()`, `[Bind(Include = "...")]` → `[Bind("...")]`. `CoursesController` file upload: `HttpPostedFileBase` → `IFormFile`, `.ContentLength` → `.Length`, `Server.MapPath` → `IWebHostEnvironment.WebRootPath` + `Path.Combine`, `.SaveAs()` → `FileStream` + `CopyTo`; upload target moved physically under `wwwroot/Uploads/TeachingMaterials/` so it is served as a static file. `InstructorsController.Edit` POST: `TryUpdateModel(instructor, "", string[])` → `await TryUpdateModelAsync(instructor, "", <property expressions>)` (action made `async Task<ActionResult>`). `DepartmentsController`'s `DbUpdateConcurrencyException` optimistic-concurrency handling ported as-is (API-compatible with EF Core 10). `HomeController.Unauthorized()` kept as a page action, marked `new` to avoid hiding `ControllerBase.Unauthorized()`.
  - `NotificationsController`'s two JSON endpoints (`GetNotifications`/`MarkAsRead`) ported directly — `JsonRequestBehavior.AllowGet` removed (not needed; ASP.NET Core's `Json()` has no GET/POST restriction). Confirmed earlier via the Wire-Contract Gate that these have no external consumers (only in-repo `wwwroot/js/notifications.js`), so no contract-compat risk.
  - Views: removed `Views/Web.config`, added `Views/_ViewImports.cshtml` (namespaces + `Microsoft.AspNetCore.Mvc.TagHelpers`). Existing `@Html.ActionLink`/`@Html.BeginForm`/`@Html.*For` calls all compiled unchanged — these HtmlHelper extension methods exist in ASP.NET Core MVC with compatible signatures. `Views/Shared/Error.cshtml` rewritten against the existing `Models/ErrorViewModel` (replacing `System.Web.Mvc.HandleErrorInfo`/`HttpContext.Current.IsDebuggingEnabled`).
  - Bundling removal (per the confirmed "Resolve Inline" unsupported-packages option — `Microsoft.AspNet.Web.Optimization` has no ASP.NET Core equivalent): all `@Scripts.Render`/`@Styles.Render` calls replaced with static tags. `jQuery`/`jQuery.Validation`/`jQuery.Validation.Unobtrusive`/Bootstrap CSS+JS now referenced via CDN (`cdn.jsdelivr.net`) in `_Layout.cshtml` and the 8 Create/Edit views that had a `@section Scripts { @Scripts.Render("~/bundles/jqueryval") }` block — chosen over local static files because the Bootstrap CSS files were never actually present in the repo (only a legacy `packages.config`-era `Content Include` pointing at non-existent files; the old "bootstrap" NuGet package physically copies files only via Visual-Studio-run `install.ps1`, which doesn't execute under `dotnet restore`/CLI). `Modernizr`/`respond.js` (IE/old-browser polyfills) dropped entirely as obsolete. The genuinely-present first-party static assets (`Site.css`, `notifications.css`, `notifications.js`) were moved into `wwwroot/css` / `wwwroot/js` respectively, since ASP.NET Core serves static files only from `wwwroot`.
  - Removed dead code: `Services/LoggingService.cs` (empty, 0 lines, already excluded from compilation in the original project — confirmed safe to delete), `AreaRegistration.RegisterAllAreas()` call (no Areas existed), the commented-out global `[Authorize]` filter reference in the old `FilterConfig.cs` (file itself removed; the app has no authentication/authorization implementation to begin with, so no behavior change).
  - **Build validation**: `dotnet build` (Debug) and `dotnet build -c Release` both succeed with **0 Warnings, 0 Errors**. `dotnet restore` reports no package vulnerability warnings. Verified via `dotnet run` that the app host starts, DI container resolves all registrations (SchoolContext, NotificationService/MSMQ wiring, all 6 controllers) successfully, and the only runtime failure is `PlatformNotSupportedException: LocalDB is not supported on this platform` when `DbInitializer.Initialize` tries to open a LocalDB connection — this is a pure sandbox/OS limitation (no SQL Server/LocalDB installed on this Linux box), not a code defect; the same applies to MSMQ at runtime (Windows-only OS feature, inherent to the original design — the original app was equally MSMQ-dependent on every request via `BaseController`'s eager `NotificationService` construction). Both are expected to work normally when deployed to a Windows host with SQL Server/MSMQ available, matching the original app's own infrastructure dependencies.
  - Created `.gitignore` (none existed previously) excluding `bin/`, `obj/`, `.vs/`, user/IDE files — required so build output doesn't get committed now that `dotnet build`/`dotnet restore` run routinely in this environment.
  - Updated `README.md` and `NOTIFICATION_SYSTEM_README.md` to reflect .NET 10.0 / ASP.NET Core Core instead of .NET Framework 4.8 / MVC 5.
  - No test project exists anywhere in the solution (`ContosoUniversity.sln` lists only the one web project) — `passUnitTests=true` success criterion is vacuously satisfied (no tests to run/fail), consistent with `generateNewUnitTests=false` (not instructed to author new tests).

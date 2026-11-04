# Scenario Instructions — dotnet-version-upgrade

## Scope

- Repository: ContosoUniversity (ASP.NET MVC 5, .NET Framework 4.8, legacy/non-SDK-style csproj)
- Project: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.csproj
- Solution: /home/runner/work/ContosoUniversity/ContosoUniversity/ContosoUniversity.sln
- Target framework: net10.0
- Required: SDK-style project conversion + migration from ASP.NET MVC 5 to ASP.NET Core MVC + update NuGet deps (EF Core and related) to net10-compatible versions.

## User Preferences

### Flow Mode

**Automatic** — Do not pause for user review/approval at any stage. Surface artifacts (assessment.md, plan.md, tasks.md) inline and keep proceeding. Only stop if genuinely blocked.

### Execution Style

- Task was given with explicit requirements and success criteria up front (passBuild, passUnitTests, securityComplianceCheck=true, generateNewUnitTests=false). No additional tests should be generated; existing tests (if any) must pass; build must succeed; no vulnerable packages.

### Environment Notes

- Environment is Linux (no Visual Studio / Windows). The .NET 10 SDK on this machine lacks `Microsoft/VisualStudio/v18.0/WebApplications/Microsoft.WebApplication.targets`, which the legacy (Web Application project type) csproj imports. A minimal stub targets file was created at that path (redirects to Microsoft.CSharp.targets, no-ops `_WPPCopyWebApplication`/`MvcBuildViews` targets) purely so MSBuild-based MCP tooling (get_dotnet_upgrade_options, get_project_dependencies, convert_project_to_sdk_style, etc.) can evaluate the legacy project on this box. This stub is a local machine-level workaround, not part of the repo, and is irrelevant after the project is converted to SDK-style (SDK-style web projects don't use this import at all).

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place rewrite (Web Projects: In-place rewrite — only project, 7 controllers, 3392 LOC, Low complexity per assessment)

### Compatibility
- Unsupported Packages: Resolve Inline (1 package without known replacement: Microsoft.AspNet.Web.Optimization)
- System.Web Adapters: Direct Migration to ASP.NET Core APIs (small project, in-place approach, no `HttpContext.Current` usage found in code)

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects (boilerplate NuGet-generated entries; moot after SDK-style/ASP.NET Core rewrite which drops the `<runtime>` assemblyBinding section entirely)
- Nullable Reference Types: Leave Disabled (deviates from the size-based default of "Enable" — deliberately kept out of scope to focus the single rewrite pass on the explicit task requirements: SDK-style conversion, ASP.NET Core MVC migration, package updates; can be enabled as a separate follow-up effort)

### Reliability
- Test Coverage: Skip (assessment did not recommend Test Coverage for any project; user's explicit success criteria sets generateNewUnitTests=false)

Not applicable (omitted from consideration): Package Management (single project, no CPM question), Unsupported API Handling (assessment shows 0 binary/source-incompatible API issues), Windows Native APIs (no P/Invoke, Registry, or System.Drawing usage found), Cross-App Cookie Authentication (no Forms/OWIN cookie auth or machineKey-protected auth cookie found), Configuration Migration (simple Web.config, no custom sections/transforms), Logging Framework (no log4net/NLog/ELMAH/Common.Logging in use), Dependency Injection (no Autofac/Unity/Ninject/Castle Windsor/StructureMap/SimpleInjector in use), Entity Framework option (project already uses EF Core 3.1.32, not EF6 — this is a package-version bump handled by the normal NuGet upgrade, not the EF6→EF Core migration option).

Note: No test projects exist in the solution (single-project solution) — "pass unit tests" success criterion is trivially satisfied; no new tests will be generated per explicit requirement.

## Infrastructure Note

`start_task` / `break_down_task` fail with: "plan.md exists but could not be parsed into tasks... Check the Upgrade MCP logs for the plan-parser failure and restore its internal LLM client, then call start_task again." Retried 3x, same persistent failure — this is a backend/environment issue with the plan-parser's LLM client, not a plan.md formatting problem (confirmed: plan.md follows the all-at-once strategy template from planning.md). Per the error's own instruction, **not** regenerating/reformatting the plan in response.

**Fallback**: proceeding with direct manual execution of plan.md's 3 tasks in order (01-sdk-style-conversion → 02-upgrade-to-net10-and-migrate-to-aspnetcore-mvc → 03-final-validation), performing the actual code changes, build, and validation myself, since the task-tracking plumbing is unavailable but the underlying work and the user's success criteria (passBuild, passUnitTests, securityComplianceCheck) do not depend on it. Will keep retrying `start_task`/`complete_task` opportunistically in case the backend recovers, and will record progress/results directly in this file and in plan.md instead of per-task `progress-details.md` files (which only `start_task`/`break_down_task` are permitted to create folders for).

## Decisions

- Target framework confirmed as net10.0 directly from task requirements (user explicitly specified ".NET 10.0"); pre-initialization confirmation prompt was skipped per Automatic-mode "parameters already provided" rule.
- Source control: created and switched to working branch `upgrade/dotnet10-net-core-mvc` from `main` before calling `initialize_scenario`.

## Execution Summary (Manual Fallback — Completed)

All 3 plan.md tasks were executed manually (task-tracking backend remained broken after a final retry of `start_task("01-sdk-style-conversion")` at execution time — same plan-parser error as before).

### Task 01 — SDK-style conversion: DONE
- `ContosoUniversity.csproj` rewritten to `Microsoft.NET.Sdk.Web`, `TargetFramework=net10.0`, `Nullable=disable`, `ImplicitUsings=disable`.
- `packages.config` removed; all 45 legacy packages replaced by `PackageReference`s (see Task 02).
- Legacy `<Reference>`/HintPath items, VS/IIS Express `ProjectExtensions`, `MvcBuildViews`/`CopySQLClientNativeBinaries` custom targets, and the WebApplication.targets imports all removed.
- `.sln` required no changes (project type GUID was already the standard C# GUID, not the legacy Web Application GUID).

### Task 02 — Upgrade to net10.0 + ASP.NET Core MVC migration: DONE
- Package versions: `Microsoft.EntityFrameworkCore`/`.SqlServer`/`.Design` → 10.0.14, `Microsoft.Data.SqlClient` → 7.1.1 (fixes CVE-2024-0056), `Newtonsoft.Json` → 13.0.4, plus explicit `System.Security.Cryptography.Pkcs` 10.0.14 pin (fixes a transitive CVE-2026-84008 pulled in at 9.0.18 by SqlClient 7.1.1). Removed entirely: `Microsoft.AspNet.Mvc/Razor/WebPages`, `Microsoft.AspNet.Web.Optimization`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Antlr`/`Microsoft.Identity.Client` (both unused dead references — grepped, confirmed no code usage), `WebGrease`, `Microsoft.Web.Infrastructure`.
- Created `Program.cs` (minimal hosting model) replacing `Global.asax`/`Global.asax.cs`/`App_Start/*`: registers `AddControllersWithViews`, `AddDbContext<SchoolContext>` (DI-scoped), `NotificationService` as a singleton, static files, default route, and runs `DbInitializer.Initialize` against a scoped `SchoolContext` at startup (same seed behavior as before).
- Created `appsettings.json`/`appsettings.Development.json` replacing `Web.config`'s connection string/appSettings; removed the `<runtime><assemblyBinding>` section entirely (binding redirects option = Remove).
- **Deviation (documented)**: `Services/NotificationService.cs` used MSMQ (`System.Messaging`), a Windows-only API with no .NET Core equivalent/package. Replaced with an in-memory `ConcurrentQueue<Notification>`-backed implementation preserving the exact public method signatures (`SendNotification`/`ReceiveNotification`/`MarkAsRead`). Registered as a DI singleton (shared in-process queue). This is a same-process, non-durable substitute — acceptable given no external broker infra is available in this environment; documented in a code comment in the file itself.
- `BaseController` converted from manual construction (`SchoolContextFactory.Create()`, `new NotificationService()`) to constructor-injected DI (`SchoolContext`, `NotificationService`); removed the now-redundant `Data/SchoolContextFactory.cs` and manual `Dispose()` overrides (DI container now owns disposal).
- All 6 controllers (`Home`, `Students`, `Courses`, `Departments`, `Instructors`, `Notifications`) converted from `System.Web.Mvc` to `Microsoft.AspNetCore.Mvc`: `ActionResult`→`IActionResult`, `HttpNotFound()`→`NotFound()`, `HttpStatusCodeResult`→`BadRequest()`, `JsonRequestBehavior.AllowGet` removed (GET always allowed in Core), `HttpPostedFileBase`→`IFormFile` (+ `.SaveAs`→manual `FileStream`/`CopyTo`), `Server.MapPath`→injected `IWebHostEnvironment.WebRootPath` (Courses controller only), `InstructorsController.Edit` POST converted to `async Task<IActionResult>` using `TryUpdateModelAsync` (no sync `TryUpdateModel` exists in Core).
- Views: moved `Content/`, `Scripts/`, `Uploads/` into `wwwroot/` (same relative sub-paths, so most `~/Content/...`/`~/Scripts/...` references needed no edits). Replaced all `@Scripts.Render`/`@Styles.Render` calls (in `_Layout.cshtml` + 6 Create/Edit views needing `jqueryval` bundle) with explicit `<link>`/`<script>` tags. Rewrote `Views/Shared/Error.cshtml` to use the existing `ErrorViewModel` instead of `System.Web.Mvc.HandleErrorInfo`/`HttpContext.Current.IsDebuggingEnabled`. Deleted `Views/Web.config`; created `Views/_ViewImports.cshtml` with the equivalent `@using` statements + `@addTagHelper`.
- Verified via `grep` that no `System.Web`, `HttpPostedFile`, `JsonRequestBehavior`, `HttpNotFound()`, or `HttpStatusCodeResult` references remain anywhere in `.cs`/`.cshtml` files.

### Task 03 — Final validation: DONE
- `dotnet restore` + `dotnet build`: **0 Warnings, 0 Errors**.
- `dotnet test`: no test projects exist in the solution — trivially passes (confirms `generateNewUnitTests=false`/`passUnitTests=true` criteria, no tests were added).
- Smoke-tested the full MVC pipeline: temporarily swapped the DbContext to `Microsoft.EntityFrameworkCore.InMemory` (SQL Server/LocalDB is not available in this Linux sandbox — this was true before the migration too, since the original app also required Windows LocalDB), ran `dotnet run`, and curled `/`, `/Home/About`, `/Students`, `/Courses`, `/Instructors`, `/Departments`, `/Notifications`, `/Notifications/GetNotifications`, `/Students/Create`, `/Courses/Create` — all returned HTTP 200 with correctly rendered HTML; static assets (`Content/Site.css`, `Scripts/jquery-3.4.1.js`, `Scripts/notifications.js`) served correctly from `wwwroot`; `/Notifications/GetNotifications` returned valid JSON. All temporary InMemory-provider changes were reverted afterward (back to `UseSqlServer` + real connection string) and the project was rebuilt clean (0/0) to confirm.
- Confirmed `Microsoft.Data.SqlClient` is now 7.1.1 (fixes the assessment's CVE-2024-0056 finding) and the explicit `System.Security.Cryptography.Pkcs` 10.0.14 pin resolves the only vulnerability surfaced during restore (a transitive NU1902/NU1903 warning on 9.0.18, CVE-2026-84008). Restore now produces zero vulnerability warnings.
- Note: `Students/Details/{id}` (and similarly-shaped Details/Delete actions across controllers) throws `InvalidOperationException` via `.Single()` when the id doesn't exist, because the original code's `if (x == null)` null-check after `.Single()` was already dead/unreachable code in the pre-migration app (`.Single()` throws before the null check can run). This is a **pre-existing latent bug carried over unchanged**, not a migration regression — preserving exact original behavior per the upgrade scope (fixing unrelated bugs was out of scope).

**Final status: success.** Build passes (0/0), no unit tests exist (trivially pass), the one identified security vulnerability (and one newly-surfaced transitive one) are resolved, and the app's full MVC pipeline was smoke-tested end-to-end.

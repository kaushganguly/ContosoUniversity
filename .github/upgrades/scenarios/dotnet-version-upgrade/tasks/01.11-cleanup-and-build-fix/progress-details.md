# Progress — 01.11-cleanup-and-build-fix

## Final cleanup verification
- Grepped the entire repo for `System.Web`, `HttpContext.Current`, `System.Messaging`,
  `ConfigurationManager` across all `.cs` files — the only remaining match is a doc-comment mention
  of the old technology name in `Services/INotificationService.cs` (historical context, not code).
- Confirmed `packages.config`, `Global.asax`/`Global.asax.cs`, `App_Start/` (entire folder),
  `Views/Web.config`, root `Web.config`, `Data/SchoolContextFactory.cs` were already removed in
  prior subtasks (01.01/01.02/01.04) — nothing left to delete here.
- Discovered and removed `Properties/AssemblyInfo.cs` (a legacy manual assembly-attributes file not
  previously inventoried) — this was **not** on the original removal list in the parent task.md, and
  caused `CS0579: Duplicate 'AssemblyXxxAttribute'` build errors because SDK-style projects
  auto-generate these same attributes (`GenerateAssemblyInfo` defaults to `true`). Deleting the file
  (rather than setting `GenerateAssemblyInfo=false`) was chosen to keep the csproj minimal, since the
  file carried no custom values worth preserving (empty description/company, auto-generated GUID).
- Added `.gitignore` (none existed previously) excluding `bin/`, `obj/`, `.vs/`, `.vscode/`,
  `*.user`/`*.suo`, `*.nupkg` — standard SDK-style project hygiene; a stray `.vs/` folder was found
  as an untracked build/tooling artifact in the repo root.

## Build-and-fix pass (single bounded pass per All-at-Once execution rules)
1. `dotnet restore` — succeeded, but flagged **NU1902/NU1903** (moderate/high severity vulnerability)
   on the transitively-pulled `System.Security.Cryptography.Pkcs` 9.0.18 (via `Microsoft.Data.SqlClient`
   7.1.1). Fixed by adding an explicit direct `PackageReference` pinning
   `System.Security.Cryptography.Pkcs` to `10.0.13` (latest patched stable release per the public NuGet
   index), which overrides the vulnerable transitive version. Re-ran `dotnet restore` — clean, no
   vulnerability warnings. Verified with `dotnet list package --vulnerable --include-transitive` →
   "has no vulnerable packages given the current sources." This satisfies the
   `securityComplianceCheck=true` success criterion.
2. `dotnet build` (first pass) surfaced:
   - 6x `CS0579` duplicate assembly attribute errors → fixed by removing `Properties/AssemblyInfo.cs`
     (see above) and clearing the stale `obj/`/`bin/` from earlier tool-invocation attempts.
   - `CS0234`: `Views/Shared/Error.cshtml` used `@model System.Web.Mvc.HandleErrorInfo` and
     `HttpContext.Current.IsDebuggingEnabled` — neither exists in ASP.NET Core. This file was missed by
     the per-controller subtasks (01.05–01.10) because it's a shared view with no dedicated controller
     action parameter — simplified to a static error message (`<h1>Error.</h1>` + description), dropping
     the exception/controller/action detail display (that debug-only detail dump is intentionally not
     reproduced, since ASP.NET Core's standard pattern for rich dev-time error detail is the built-in
     `UseDeveloperExceptionPage()` middleware, not a custom view — out of scope to add here since it's
     equivalent production behavior either way: generic error page shown).
   - `CS0114` warning: `HomeController.Unauthorized()` hides inherited `ControllerBase.Unauthorized()`
     (new API that didn't exist in MVC5's `Controller` base class) → added `new` keyword to make the
     intentional shadowing explicit and silence the warning.
   - `Program.cs` — `WebApplication`/`GetConnectionString` not found: because `ImplicitUsings` is
     disabled (01.01 config decision), explicit `using Microsoft.AspNetCore.Builder;`,
     `Microsoft.AspNetCore.Hosting`, `Microsoft.Extensions.Configuration`,
     `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Hosting` were required and added.
   - Removed `<InvariantGlobalization>true</InvariantGlobalization>` from the csproj (added in 01.01) —
     discovered during the smoke-test step that it's incompatible with `Microsoft.Data.SqlClient`
     (`System.NotSupportedException: Globalization Invariant Mode is not supported` when opening a SQL
     connection). Not needed for this app (no culture-sensitive requirement driving that setting).
3. `dotnet build` (second pass) — **0 errors, 0 warnings**. Confirmed with a clean rebuild
   (`rm -rf obj bin && dotnet build`) and also via `dotnet build ContosoUniversity.sln` to confirm the
   solution file still resolves correctly against the new SDK-style project.

## Smoke test
Ran `dotnet run --no-build` with `ASPNETCORE_URLS` set. The process starts, builds the DI container,
configures the full middleware pipeline (`UseExceptionHandler`/`UseHsts` in non-dev, `UseStaticFiles`,
`UseRouting`, `UseAuthorization`, default `MapControllerRoute`) and reaches
`DbInitializer.Initialize(context)` — at which point it throws
`System.PlatformNotSupportedException: LocalDB is not supported on this platform` /
`Microsoft.Data.SqlClient` connection failure.

**This is an expected, pre-existing environment limitation, not a migration regression.** Confirmed via
`git show HEAD:Global.asax.cs` that the original legacy app's `Application_Start` → `InitializeDatabase()`
had the exact same unconditional, uncaught `DbInitializer.Initialize(context)` call against the same
LocalDB-only connection string — i.e. the original MVC5 app also required a live SQL Server/LocalDB
instance (Windows-only) to start successfully, with no fallback. This Linux CI sandbox has no SQL
Server/LocalDB available, so neither the pre-migration nor post-migration app can complete startup here.
The fact that the process reaches this exact, identical point (DB connection attempt) — after
successfully initializing the entire ASP.NET Core hosting/DI/routing pipeline with zero exceptions up to
that line — is the strongest smoke-test confirmation available in this sandboxed environment. No code
or configuration change was made to alter this behavior, preserving production parity with the original
app's startup contract.

## Wire Compatibility (reaffirmed)
**NOT APPLICABLE.** As originally determined in subtask 01.01's research: the only JSON endpoints in this
app are `NotificationsController.GetNotifications()`/`MarkAsRead()`, consumed exclusively by this same
application's own `wwwroot/js/notifications.js` (same deployable, no external callers, no OData, no
published/versioned API contract). No breaking wire-format changes were introduced in the migration
(response shapes are identical anonymous objects `{ success, notifications, count }` /
`{ success, message }`).

## Summary of all file moves/deletions across Task 01 subtasks
- **Removed project format**: `packages.config` → `PackageReference`s in new SDK-style
  `ContosoUniversity.csproj` (net10.0, `Microsoft.NET.Sdk.Web`).
- **Removed hosting/startup**: `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`,
  `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`, `Properties/AssemblyInfo.cs` → `Program.cs`
  (minimal hosting model).
- **Removed config**: `Web.config`, `Views/Web.config` → `appsettings.json` +
  `appsettings.Development.json`.
- **Removed MSMQ**: `Services/NotificationService.cs` → `Services/INotificationService.cs` +
  `Services/ChannelNotificationService.cs` (System.Threading.Channels-based).
- **Removed static asset bundling**: `Content/`, `Scripts/`, `App_Start/BundleConfig.cs` →
  `wwwroot/css/`, `wwwroot/js/` + direct `<link>`/`<script>` tags.
- **Removed DI-incompatible data factory**: `Data/SchoolContextFactory.cs` → `AddDbContext<SchoolContext>`
  in `Program.cs`.
- **Migrated controllers**: all 6 controllers (`Home`, `Students`, `Courses`, `Departments`,
  `Instructors`, `Notifications`) + `BaseController` to `Microsoft.AspNetCore.Mvc` with constructor DI.
- **Views**: no `.cshtml` files were deleted; `Views/Shared/_Layout.cshtml` and 8 Create/Edit views
  updated for static-asset/bundling references, `Views/Shared/Error.cshtml` simplified, added
  `Views/_ViewImports.cshtml`.

## Files touched (this subtask only)
- Removed: `Properties/AssemblyInfo.cs`
- Added: `.gitignore`
- Modified: `ContosoUniversity.csproj` (added `System.Security.Cryptography.Pkcs` pin, removed
  `InvariantGlobalization`), `Program.cs` (added explicit usings), `Controllers/HomeController.cs`
  (added `new` modifier), `Views/Shared/Error.cshtml` (simplified for ASP.NET Core)

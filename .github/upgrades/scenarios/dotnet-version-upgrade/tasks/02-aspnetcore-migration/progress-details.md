# Task 02 — Progress Details

## Summary
Migrated ContosoUniversity from ASP.NET MVC 5 (System.Web, net48, SDK-style-but-still-net48
after Task 01) to ASP.NET Core running on .NET 10.0. Build is clean: **0 errors, 0 warnings**.

## Files modified
- `ContosoUniversity.csproj` — `TargetFramework net10.0`, `OutputType Exe`,
  `Nullable enable`; package list reduced from 45 to 9 (`Microsoft.Data.SqlClient`,
  5x `Microsoft.EntityFrameworkCore.*`, `MSMQ.Messaging`, `Newtonsoft.Json`,
  `System.Drawing.Common`/`System.Security.Cryptography.Pkcs` pins).
- `Program.cs` (new) — minimal hosting model: `AddControllersWithViews`,
  `AddDbContext<SchoolContext>` (reads `ConnectionStrings:DefaultConnection`),
  `Configure<NotificationQueueOptions>` + `AddScoped<NotificationService>`,
  endpoint routing (`{controller=Home}/{action=Index}/{id?}` — same default route as
  the old `RouteConfig.cs`), static files, exception handler, and a startup scope that
  calls `DbInitializer.Initialize` (replacing `Global.asax`'s `Application_Start`).
- `appsettings.json` / `appsettings.Development.json` (new) — connection string,
  `MessageQueue:QueuePath`, logging levels. Replaces `Web.config` entirely (including
  removing all 22 assembly binding-redirect entries, which don't apply to .NET Core).
- `Controllers/BaseController.cs` — now takes `SchoolContext`/`NotificationService` via
  constructor DI instead of constructing them manually; removed the `Dispose` override
  since DI-managed services must not be disposed by the controller.
- `Controllers/{Courses,Departments,Home,Instructors,Notifications,Students}Controller.cs`
  — `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`; `HttpNotFound()` → `NotFound()`;
  `HttpStatusCodeResult` → `StatusCode(...)`; each controller now has a constructor
  forwarding `SchoolContext`/`NotificationService` to `BaseController`.
  - `CoursesController`: `HttpPostedFileBase` → `IFormFile`; `Server.MapPath` →
    `IWebHostEnvironment.WebRootPath` (constructor-injected); upload save now uses
    `FileStream`/`CopyTo` instead of `HttpPostedFileBase.SaveAs`.
  - `InstructorsController`: the `TryUpdateModel(model, prefix, string[] includeProperties)`
    overload doesn't exist in ASP.NET Core — converted `Edit` POST to
    `async Task<ActionResult>` using `TryUpdateModelAsync(model, prefix, expr1, expr2, ...)`
    with property-expression lambdas instead of string names.
  - `HomeController.Unauthorized()` — added the `new` modifier; it was unintentionally
    hiding `ControllerBase.Unauthorized()` (CS0114) once the base class gained that method
    in ASP.NET Core. No route/other code referenced this action, so behavior is unchanged.
- `Services/NotificationService.cs` — migrated per the `migrating-to-msmq-messaging`
  skill: `using System.Messaging` → `using MSMQ.Messaging` (same type/method names,
  different namespace); queue path now comes from `IOptions<NotificationQueueOptions>`
  (bound from `appsettings.json` `MessageQueue:QueuePath`) instead of
  `ConfigurationManager.AppSettings` (not available in ASP.NET Core).
- `Data/SchoolContextFactory.cs` — **removed**; its only job (building a `SchoolContext`
  from `ConfigurationManager`) is now handled by `AddDbContext` in `Program.cs`.
- All files under `Models/` — added nullable annotations: required scalar strings
  (`Title`, `Name`, `LastName`, etc.) default to `string.Empty`; EF navigation
  properties (`Department`, `Administrator`, `OfficeAssignment`, `Course`, `Student`,
  `Instructor` on join/FK types) became `Type?`; collection navigation properties
  initialize to `new List<T>()`. No entity shape/column changes — purely nullability
  annotations layered onto the existing EF Core 10 model.
- `Views/_ViewImports.cshtml` (new) — `@using` for `ContosoUniversity`/`Models`/
  `SchoolViewModels`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`.
- `Views/Shared/_Layout.cshtml` — removed `@Styles.Render`/`@Scripts.Render` bundle
  calls, replaced with direct `<link>`/`<script>` tags pointing at the physical files
  now under `wwwroot/Content`/`wwwroot/Scripts` (confirmed "Resolve Inline" option).
  Note: `~/Content/bootstrap.min.css` was referenced by the old bundle config but the
  physical file never existed in the repo (verified via `find`) — this was already a
  dead/no-op reference before the upgrade, so it was dropped rather than carried forward.
- `Views/Shared/Error.cshtml` — rewritten to use `ContosoUniversity.Models.ErrorViewModel`
  (already present, unused, standard ASP.NET Core Core template model) instead of
  `System.Web.Mvc.HandleErrorInfo`/`HttpContext.Current`, which don't exist in Core.
  `HomeController.Error()` now populates `RequestId` from `Activity.Current`/
  `HttpContext.TraceIdentifier`.
- 14 other `.cshtml` files — replaced `@Scripts.Render("~/bundles/jqueryval")` sections
  with direct `<script>` tags; added `!` null-forgiving operators where `Html.DisplayFor`/
  `DisplayNameFor`/`LabelFor`/`EditorFor` dereference now-nullable navigation properties
  (`Department`, `Administrator`, `OfficeAssignment`, `Course`, `Student`) in a context
  where the include/query already guarantees a value server-side.
- `Content/`, `Scripts/`, `Uploads/` → moved (`git mv`) to `wwwroot/Content`,
  `wwwroot/Scripts`, `wwwroot/Uploads` so ASP.NET Core's static file middleware can
  serve them; `~/`-rooted paths in views (`Url.Content`, `<link>`/`<script> src`)
  continue to resolve the same way since they map to the app's static web root.
- Removed: `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`,
  `App_Start/BundleConfig.cs`, `App_Start/FilterConfig.cs`, `Web.config`,
  `Views/Web.config` (legacy Razor-engine registration, not used by ASP.NET Core).

## Issues found & resolved
1. **MSMQ usage** (`System.Messaging.MessageQueue` in `NotificationService.cs`) — no
   direct .NET Core equivalent exists in the BCL. Resolved via the `MSMQ.Messaging`
   NuGet package (API-compatible drop-in), per the matching skill. This keeps the
   solution on MSMQ as the underlying queue technology (no infrastructure change),
   consistent with Automatic-mode "don't block when a clear default exists."
2. **`convert_project_to_sdk_style`/original project had several "ghost" `<Content>`
   entries** (`favicon.ico`, `Content/bootstrap.css(.map)`, `Content/bootstrap.min.css(.map)`,
   `Uploads/TeachingMaterials/course_...jpg`, `Project_Readme.txt`,
   `Scripts/jquery-3.4.1.intellisense.js`) that don't exist anywhere in the repo or its
   git history. These were silently dropped when the csproj was rewritten for
   SDK-style/net10.0 (SDK-style web projects glob `wwwroot/**` automatically, so no
   explicit `<Content>` items are needed at all now).
3. **`TryUpdateModel(model, prefix, string[] propertyNames)`** (legacy MVC overload)
   has no equivalent in ASP.NET Core — `TryUpdateModelAsync` only accepts
   `Expression<Func<T, object>>[]`. Converted the one call site
   (`InstructorsController.Edit`) to the async expression-based overload.
4. **Nullable reference types**: enabling `<Nullable>enable</Nullable>` surfaced ~50
   warnings (CS8618 on EF navigation/scalar properties, CS8600/CS8602/CS8625/CS8634 in
   controllers and views). All were fixed by annotating entity properties correctly
   (scalar required strings default to `string.Empty`; EF navigation properties made
   `Type?`; collections initialized) and adding `!` null-forgiving operators at call
   sites where eager-loading (`.Include`/`.ThenInclude`) already guarantees a non-null
   value that the compiler can't see statically. Zero warnings suppressed via `#pragma`
   or `<NoWarn>`.
5. **Transitive NuGet vulnerability warnings** (NU1902/NU1903/NU1904) appeared for
   `System.Security.Cryptography.Pkcs` 9.0.18 and `System.Drawing.Common` 4.7.0, both
   pulled in transitively by `MSMQ.Messaging` 1.0.4. Resolved by adding explicit
   `PackageReference` pins to the patched net10.0-aligned versions (10.0.14 for both),
   which NuGet's version-resolution honors over the transitive minimums.

## Build / validation results
```
dotnet build ContosoUniversity.csproj         → Build succeeded. 0 Warning(s), 0 Error(s)
dotnet build ContosoUniversity.csproj -c Release → Build succeeded. 0 Warning(s), 0 Error(s)
dotnet test                                   → no test projects in the solution (exit 0),
                                                 consistent with generateNewUnitTests=false
```
`dotnet run` was smoke-tested: the host starts, DI container resolves
`SchoolContext`/`NotificationService`, and the app reaches `DbInitializer.Initialize`,
which fails with `PlatformNotSupportedException: LocalDB is not supported on this
platform`. This is **expected and pre-existing** — the connection string
(`Data Source=(LocalDb)\MSSQLLocalDB;...`) requires SQL Server LocalDB, which is a
Windows-only component; the original net48 app had the exact same hard dependency on
Windows/LocalDB. This is a deployment/environment concern (documented as a follow-up
recommendation), not a regression introduced by the .NET 10 upgrade, and is out of
scope for a pure framework-version upgrade (a database migration, e.g. to Azure SQL or
SQL Server in a container, would be a separate, explicitly-requested piece of work).

## Deferred / follow-up items (not in scope for this upgrade)
- The app's default connection string targets SQL Server LocalDB, which only runs on
  Windows. To actually run/test this app end-to-end on Linux or in CI, the connection
  string would need to point at a reachable SQL Server/Azure SQL instance (or
  SQL Server running in a Linux container). Flagged for the user; not changed here
  since it's an infrastructure/deployment decision outside "upgrade the framework."
- `MSMQ.Messaging` (like the `System.Messaging` it replaces) only functions against a
  real Windows MSMQ service at runtime. The code compiles and runs identically to the
  original on any platform, but actually sending/receiving a queue message still
  requires Windows + MSMQ installed, same as before the upgrade.
- No automated tests exist in this solution before or after the upgrade
  (`generateNewUnitTests: false` in the requested success criteria), so no test
  coverage was added or could be run to validate business-logic equivalence beyond
  compilation and manual code review.

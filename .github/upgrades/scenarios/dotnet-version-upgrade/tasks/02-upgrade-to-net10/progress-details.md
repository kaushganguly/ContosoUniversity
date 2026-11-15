# Progress — 02-upgrade-to-net10

## What changed

### Project file (`ContosoUniversity.csproj`)
- `TargetFramework` `net48` → `net10.0`; `OutputType` `Exe`; `ImplicitUsings` enabled; `Nullable` left disabled.
- Removed: `OutputPath`, `GenerateAssemblyInfo=false`, all `<Reference>` items (System.Web*, System.Drawing, etc.), legacy `<Content>`/`<Compile Update>` items for Global.asax/Web.config transforms/Scripts/Content, `App_Data` folder item.
- `Properties/AssemblyInfo.cs` deleted (only generic title/product/version `1.0.0.0` metadata + a COM Guid; SDK now auto-generates assembly info).
- Kept `<Compile Remove="Services\LoggingService.cs" />` (pre-existing exclusion).

### Final package set
| Package | Version |
|---|---|
| Microsoft.EntityFrameworkCore (+ .Abstractions, .Analyzers, .Relational, .SqlServer) | 10.0.15 |
| Microsoft.EntityFrameworkCore.Tools (PrivateAssets=all) | 10.0.15 |
| Microsoft.Data.SqlClient | 6.1.8 |
| MSMQ.Messaging | 1.0.4 |
| System.DirectoryServices | 10.0.15 |
| Newtonsoft.Json | 13.0.4 |

Removed: Antlr, Microsoft.AspNet.Mvc/Razor/WebPages/Web.Optimization, Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Microsoft.Web.Infrastructure, WebGrease, NETStandard.Library, Microsoft.Bcl.*, System.* polyfill packages, all `Microsoft.Extensions.*` (provided by shared framework), Microsoft.Identity.Client (unused in code), Microsoft.Data.SqlClient.SNI.runtime, bootstrap/jQuery/jQuery.Validation/Microsoft.jQuery.Unobtrusive.Validation/Modernizr (now static files).

Deviations from the task brief (with reasons):
- **`Microsoft.Windows.Compatibility` was NOT used.** Verified in its nuspec/restored contents (10.0.15 and 11.0.0): it does not contain `System.Messaging`/MSMQ on modern .NET, so `NotificationService` could not compile with it (CS0234). It would also add the legacy `System.Data.SqlClient`. Instead the MSMQ-compatible port **`MSMQ.Messaging` 1.0.4** (namespace `MSMQ.Messaging`, Windows-only) is used — still no Azure Service Bus migration. It transitively pulled `System.DirectoryServices 4.7.0` → `System.Drawing.Common 4.7.0` (NU1904 critical vuln); fixed by a direct `System.DirectoryServices 10.0.15` reference.
- **`Microsoft.Data.SqlClient` 6.1.8, not 7.1.2** (latest). EF Core 10.0.15 SqlServer depends on SqlClient 6.1.x; 6.1.8 is the newest patch of that line, closes the vulnerability on 2.1.4 and keeps within the EF-tested major. `dotnet list package --outdated` shows 7.1.2 / 11.0.0 only (major-version upgrades beyond target).
- `[Bind(Include = "...")]` is not valid in ASP.NET Core (`Include` is read-only) → converted to `[Bind("A,B,C")]` (comma-separated is supported).

### Startup / hosting
- New `Program.cs` (minimal hosting): `AddControllersWithViews` (JSON naming policy = null to keep PascalCase payloads consumed by `notifications.js`), `AddDbContext<SchoolContext>` from `ConnectionStrings:DefaultConnection`, `AddSingleton<NotificationService>` (container disposes it at shutdown), `UseExceptionHandler("/Home/Error")` + `UseHsts()` outside Development, `UseHttpsRedirection`, `UseStaticFiles`, `UseRouting`, `UseAuthorization`, `MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")`, then `DbInitializer.Initialize` in a scope right after `Build()`.
- 10 MB request limit (old `maxRequestLength`/`maxAllowedContentLength`) preserved via Kestrel/IIS `MaxRequestBodySize` and `FormOptions.MultipartBodyLengthLimit`.
- Deleted: `Global.asax`, `Global.asax.cs`, `App_Start/{RouteConfig,FilterConfig,BundleConfig}.cs` (no Areas existed; `HandleErrorAttribute` → exception handler middleware; `.axd` ignore route dropped), `Data/SchoolContextFactory.cs` (replaced by DI).

### Configuration
- New `appsettings.json` (`ConnectionStrings:DefaultConnection`, `NotificationQueuePath`, logging) and `appsettings.Development.json`. Connection string gained `TrustServerCertificate=True` because modern SqlClient defaults to `Encrypt=True` (LocalDB has no trusted cert; SqlClient 2.1.4 did not encrypt by default).
- Deleted `Web.config`, `Views/Web.config` (and the transform configs were already absent). No `ConfigurationManager` usage remains.

### Services
- `NotificationService`: takes `IConfiguration`, implements `IDisposable`, queue is created lazily on first use (`Lazy`, `PublicationOnly` so failures are retried) so the host starts on machines without MSMQ; comment added noting it is Windows-only and Azure Service Bus is a recommended future improvement.

### Controllers
- All 7 migrated to `Microsoft.AspNetCore.Mvc`; `ActionResult`/`JsonResult` → `IActionResult`; `HttpNotFound()` → `NotFound()`, `HttpStatusCodeResult(400)` → `BadRequest()`; `JsonRequestBehavior.AllowGet` removed.
- `BaseController(SchoolContext, NotificationService)` constructor injection; manual `Dispose` overrides removed from Base/Courses; each derived controller got a pass-through constructor.
- `CoursesController`: `IWebHostEnvironment` injected; `HttpPostedFileBase` → `IFormFile` (`Length`, `CopyToAsync`), Create/Edit now `async Task<IActionResult>`; files saved under `wwwroot/Uploads/TeachingMaterials`; stored path is now `/Uploads/TeachingMaterials/{file}`. Stored-path → physical-path resolution uses only the file name (also tolerates legacy `~/Uploads/...` DB values, and removes a path-traversal risk). `Url.Content` in views works for both formats.
- `InstructorsController.Edit` POST: `TryUpdateModel` → `await TryUpdateModelAsync(..., property expressions)`.
- `HomeController`: `Error()` returns `ErrorViewModel` (RequestId); `Unauthorized()` renamed `UnauthorizedAccess()` with `[ActionName("Unauthorized")]` to avoid hiding `ControllerBase.Unauthorized()`.
- Sync EF calls left synchronous (not required).

### Views / static assets
- Added `Views/_ViewImports.cshtml` (+ tag helpers) and `Views/Shared/_ValidationScriptsPartial.cshtml`; `_ViewStart.cshtml` unchanged.
- `@Scripts.Render`/`@Styles.Render` replaced by explicit `<link>`/`<script>` tags in `_Layout.cshtml` and the validation partial in 10 form views; `Error.cshtml` now uses `ErrorViewModel`.
- `Content/` + `Scripts/` moved (git mv) into `wwwroot/css` and `wwwroot/js`. The committed `Scripts/` files were stale (bootstrap 3.4.1, jQuery 3.4.1, vsdoc/slim variants) vs. the NuGet-delivered versions the app actually used (bootstrap 5.3.3, jQuery 3.7.1, jquery.validation 1.21.0, unobtrusive 4.0.0); so the stale files were removed and the package versions' files taken from the NuGet cache into `wwwroot/` (bootstrap.css was never committed). Modernizr 2.6.2, respond.js, Site.css, notifications.css/js moved as-is.
- `Uploads/` → `wwwroot/Uploads/TeachingMaterials/` (`.gitkeep`). Existing uploaded files from a previous deployment must be moved there manually.
- README.md, NOTIFICATION_SYSTEM_README.md, TEACHING_MATERIAL_UPLOAD.md, SETUP_TESTING_GUIDE.md updated for the new layout/config.

## Validation

- `dotnet restore`: succeeded; no NU1605 downgrade conflicts. `dotnet list package --vulnerable --include-transitive`: none. `--deprecated`: none.
- `dotnet build -c Debug --no-incremental` and `-c Release --no-incremental`:
  ```
  Build succeeded.
      0 Warning(s)
      0 Error(s)
  ```
- Tests: solution contains only `ContosoUniversity.csproj`; no test project exists, and no new tests were generated (generateNewUnitTests=false).
- Runtime smoke check (Linux, no SQL Server):
  - Unmodified app: DI container + middleware pipeline build fine and the host reaches `DbInitializer.Initialize`, which throws `PlatformNotSupportedException: LocalDB is not supported on this platform` (expected here; the startup init is fatal exactly like the old `Application_Start`).
  - With the DB-initializer call temporarily disabled (reverted afterwards): host started on `http://127.0.0.1:5099`; `/` 200 (layout/nav rendered, static tags resolved), `/Home/Contact` 200, `/Notifications` 200, `/Notifications/GetNotifications` 200 `{"success":true,"notifications":[],"count":0}` (MSMQ absent → handled), `/css/Site.css` 200, `/js/jquery-3.7.1.js` 200, `/Home/Nope` 404, DB-backed `/Home/About` and `/Courses` → 500 rendered via `/Home/Error` (expected: no database). Host stopped.
  - Full DB-backed/MSMQ functional testing was not possible in this sandbox.

## Notes
- No `.gitignore` exists in the repo, so `bin/`, `obj/`, `.vs/` show as untracked; exclude them when committing.

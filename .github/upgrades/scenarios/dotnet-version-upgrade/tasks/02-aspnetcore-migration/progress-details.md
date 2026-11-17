# Progress Details: 02-aspnetcore-migration

## Summary
Full migration from ASP.NET MVC 5 (`System.Web.Mvc`, .NET Framework 4.8) to
ASP.NET Core MVC on .NET 10.0, using the minimal hosting model. All 7 controllers, all
22 Razor views, the data layer, configuration, and the MSMQ-based notification service
were migrated.

## Project file (`ContosoUniversity.csproj`)
- `TargetFramework` → `net10.0`, `Sdk="Microsoft.NET.Sdk.Web"`.
- `<Nullable>enable</Nullable>` added (per confirmed upgrade option).
- Removed all legacy/obsolete references: `System.Web.*`, `Microsoft.AspNet.*` (MVC/Razor/
  WebPages/Web.Optimization), `Microsoft.Web.Infrastructure`, `Microsoft.CodeDom.Providers.*`,
  `Antlr`, `WebGrease`, `Microsoft.Identity.Client`, and all `Microsoft.Extensions.*`
  packages that are now provided transitively by the `Microsoft.AspNetCore.App` shared
  framework.
- Removed phantom `<Content Include>` entries left over from the SDK-style conversion tool.
- Final `PackageReference` set: `Microsoft.EntityFrameworkCore` 10.0.15,
  `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15, `Microsoft.EntityFrameworkCore.Tools`
  10.0.15, `Microsoft.Data.SqlClient` 7.1.2 (resolves the one vulnerability flagged in the
  assessment — was 2.1.4), `Newtonsoft.Json` 13.0.4, `MSMQ.Messaging` 1.0.4,
  `System.Drawing.Common` 11.0.0 (pinned directly to override a vulnerable 4.7.0 transitive
  floor pulled in by `MSMQ.Messaging`).
- No binding redirects remain anywhere (the old `Web.config` `<runtime><assemblyBinding>`
  block — 12 entries — was deleted along with the rest of `Web.config`; SDK-style/.NET 10
  projects don't use binding redirects).

## Hosting / startup
- Deleted `Global.asax`, `Global.asax.cs`, `App_Start/RouteConfig.cs`,
  `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs`, `Web.config`, `Views/Web.config`,
  `Properties/AssemblyInfo.cs`.
- Added `Program.cs` (minimal hosting model): `AddControllersWithViews`, `AddDbContext<SchoolContext>`
  (SQL Server, connection string from `appsettings.json`), `Configure<MessageQueueOptions>` +
  `AddScoped<NotificationService>`, default MVC route (`{controller=Home}/{action=Index}/{id?}`,
  matching the original `RouteConfig`), static files, `UseExceptionHandler("/Home/Error")` for
  non-development environments (replacement for the old global `HandleErrorAttribute`), and a
  startup `DbInitializer.Initialize(context)` call (replacement for the old
  `Global.asax.Application_Start` seeding call).
- Added `appsettings.json` (connection string + `MessageQueue:QueuePath`) and
  `appsettings.Development.json`.

## Data layer
- `SchoolContext` required no changes (was already written against EF Core).
- Deleted `Data/SchoolContextFactory.cs` (static `ConfigurationManager`-based factory) —
  replaced by DI registration of `SchoolContext` in `Program.cs`.
- `DbInitializer` required no changes (already framework-agnostic).

## Controllers (all 7 migrated: `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`)
- `BaseController`: now takes `SchoolContext` and `NotificationService` via constructor DI
  instead of manually constructing them; no longer disposes them itself (container-managed,
  scoped lifetime).
- `HomeController`, `StudentsController`, `DepartmentsController`, `InstructorsController`,
  `NotificationsController`: namespace swap, `HttpNotFound()` → `NotFound()`,
  `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`,
  `[Bind(Include = "...")]` → `[Bind("...")]`, `JsonRequestBehavior.AllowGet` removed
  (`Json()` always allows GET in ASP.NET Core).
- `InstructorsController.Edit` (POST): the old synchronous `TryUpdateModel(model, prefix,
  string[] includeProperties)` has no ASP.NET Core equivalent — converted the action to
  `async Task<ActionResult>` using `await TryUpdateModelAsync(model, prefix, <property
  expressions>)`.
- `CoursesController`: file upload converted from `HttpPostedFileBase` + `Server.MapPath`
  to `IFormFile` + injected `IWebHostEnvironment.WebRootPath`; upload/validation/delete logic
  preserved as-is (extension/size checks, unique filename generation, old-file cleanup).

## Notification service (MSMQ)
- Followed the `migrating-to-msmq-messaging` skill: `Services/NotificationService.cs` now
  uses the `MSMQ.Messaging` NuGet package (same `MessageQueue`/`Message`/`XmlMessageFormatter`
  API surface as `System.Messaging`, different namespace) instead of `System.Messaging`,
  which has no .NET Core equivalent.
- Queue path configuration moved from `Web.config` `<appSettings>` to `appsettings.json`
  (`MessageQueue:QueuePath`), read via the options pattern (`IOptions<MessageQueueOptions>`)
  instead of `ConfigurationManager`.
- Public API (`SendNotification` overloads, `ReceiveNotification`, `MarkAsRead`, `Dispose`)
  preserved unchanged so `BaseController`/`NotificationsController` needed no behavioral
  changes beyond DI wiring.
- Note: `MSMQ.Messaging` is a managed wrapper around the native Windows MSMQ service: it
  compiles and runs fine as a library on any OS, but actually sending/receiving messages
  still requires the Windows MSMQ feature at runtime (same constraint the original
  `System.Messaging` implementation had — this is not a regression, just an unchanged
  platform dependency carried forward).

## Views (22 `.cshtml` files + `_Layout.cshtml` + `_ViewStart.cshtml`)
- Added `Views/_ViewImports.cshtml` (`@using ContosoUniversity[.Models]`,
  `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`).
- `Views/Shared/_Layout.cshtml`: removed all `@Styles.Render`/`@Scripts.Render` bundling
  calls (ASP.NET Core has no `System.Web.Optimization`) — replaced with direct `<link>`/
  `<script>` tags; bootstrap CSS/JS now loaded from a CDN (no local copy was present on disk
  for bootstrap's CSS, only for jQuery/validation/respond/modernizr, which are served
  directly from `wwwroot/Scripts`).
- Replaced `@Scripts.Render("~/bundles/jqueryval")` with direct `<script>` tags for
  `jquery.validate.js` / `jquery.validate.unobtrusive.js` in all 8 Create/Edit views that
  had it (Departments, Courses, Students, Instructors).
- `Views/Shared/Error.cshtml`: model changed from `System.Web.Mvc.HandleErrorInfo` to
  `ContosoUniversity.Models.ErrorViewModel` (already in ASP.NET-Core-template shape);
  `HttpContext.Current.IsDebuggingEnabled` replaced with an injected
  `IWebHostEnvironment.IsDevelopment()` check.
- All other views needed no logic changes: `Html.ActionLink`, `Html.BeginForm`,
  `Html.LabelFor`/`EditorFor`/`ValidationMessageFor`/`ValidationSummary`,
  `Html.DropDownList`, `Html.DisplayFor`/`DisplayNameFor`, `SelectList`, `Url.Action`,
  `Url.Content` all have equivalent APIs in `Microsoft.AspNetCore.Mvc.ViewFeatures` /
  `Microsoft.AspNetCore.Mvc.Rendering`.

## Static assets
- Moved `Content/` and `Scripts/` to `wwwroot/Content/` and `wwwroot/Scripts/` (ASP.NET
  Core serves static files only from `wwwroot` by convention).

## Nullable reference types (`<Nullable>enable</Nullable>`)
Per the confirmed upgrade option, fixed all resulting warnings rather than suppressing them:
- EF entity navigation properties: required single-reference navs (e.g. `Course.Department`,
  `Enrollment.Course`/`Student`, `CourseAssignment.Instructor`/`Course`,
  `OfficeAssignment.Instructor`) initialized with `= null!;` (EF sets them on load/include);
  genuinely optional ones (`Department.Administrator`, `Instructor.OfficeAssignment`) made
  `Type?`.
- Collection navigation properties initialized to empty collections
  (`= new List<T>();`) so they're never null before EF populates them.
- Required string properties (`[Required]` or otherwise always-set) given
  `= string.Empty;` defaults; genuinely optional strings (`Course.TeachingMaterialImagePath`,
  `Notification.CreatedBy`) made `string?`.
- Controller `db.Set.Find(id)` results: declared as nullable (`Type?`) where followed by an
  existing `if (x == null) return NotFound();` guard (no behavior change, just accurate
  typing); where no such guard existed and the code always assumed the entity would be found
  (e.g. `DeleteConfirmed` actions), used the null-forgiving operator `!` to preserve exact
  original behavior (same `NullReferenceException` risk as before if the assumption were
  ever violated).
- `InstructorsController`: `CourseAssignments.SingleOrDefault(...)` → `.Single(...)` in the
  one spot where the surrounding code had already proven the element exists, removing the
  need for a null check without changing behavior.
- Two `.cshtml` files (`Departments/*` for `Administrator.FullName`,
  `Instructors/Create|Edit` for `OfficeAssignment.Location`) use these members inside
  `Expression<Func<...>>` lambdas passed to `Html.DisplayFor`/`DisplayNameFor`/`LabelFor`/
  `EditorFor`/`ValidationMessageFor`. The C# null-conditional operator (`?.`) is not legal
  inside expression trees, so the null-forgiving operator (`!`) was used there instead
  (compile-time only, erased, identical runtime behavior to before nullable was enabled).

## Build/test results
- `dotnet build ContosoUniversity.csproj` (Debug) and
  `dotnet build ContosoUniversity.sln -c Release`: **0 errors, 0 warnings**.
- `dotnet list package --vulnerable --include-transitive`: **no vulnerable packages**.
- `discover_test_projects`: **no test projects in the solution** — nothing to run;
  `passUnitTests` success criterion is trivially satisfied.
- No remaining `System.Web` references anywhere in the codebase (verified via repo-wide
  grep).

## Issues resolved
- `WebApplication` not resolving in `Program.cs` — missing explicit
  `using Microsoft.AspNetCore.Builder;` (project doesn't use `ImplicitUsings`).
- `Views/Shared/Error.cshtml` `IsDevelopment()` resolving to the wrong (obsolete)
  extension method overload — fixed by using `@using Microsoft.Extensions.Hosting` instead
  of `@using Microsoft.AspNetCore.Hosting`.
- `System.Drawing.Common` 4.7.0 vulnerability (transitive via `MSMQ.Messaging`) — resolved
  by pinning a direct `PackageReference` to 11.0.0.

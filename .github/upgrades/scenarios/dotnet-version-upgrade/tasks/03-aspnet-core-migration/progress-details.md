# Progress Details — Task 03

## Outcome: ✅ Complete

`dotnet build` succeeds with **0 Warnings, 0 Errors**. Full runtime smoke test against
a live SQL Server passed (see `task.md` → "Runtime validation performed").

## Files created

- `Program.cs`
- `Services/MessageQueueOptions.cs`
- `appsettings.json`, `appsettings.Development.json`
- `Views/_ViewImports.cshtml`
- `.gitignore` (repo had none; added standard SDK-style entries for `bin/`, `obj/`, `.vs/`)

## Files rewritten (same path, full content replacement)

- `ContosoUniversity.csproj` — SDK-style, `net10.0`, `Microsoft.NET.Sdk.Web`
- `Controllers/BaseController.cs`
- `Controllers/HomeController.cs`
- `Controllers/StudentsController.cs`
- `Controllers/CoursesController.cs`
- `Controllers/DepartmentsController.cs`
- `Controllers/InstructorsController.cs`
- `Controllers/NotificationsController.cs`
- `Services/NotificationService.cs`
- `Views/Shared/Error.cshtml`
- `Views/Shared/_Layout.cshtml`
- `Views/Departments/Edit.cshtml`, `Views/Departments/Create.cshtml`
- `Views/Courses/Edit.cshtml`, `Views/Courses/Create.cshtml`
- `Views/Students/Edit.cshtml`, `Views/Students/Create.cshtml`
- `Views/Instructors/Edit.cshtml`, `Views/Instructors/Create.cshtml`

## Files/directories deleted

- `packages.config`
- `Properties/AssemblyInfo.cs` (+ empty `Properties/`)
- `Global.asax`, `Global.asax.cs`
- `App_Start/RouteConfig.cs`, `App_Start/FilterConfig.cs`, `App_Start/BundleConfig.cs` (+ empty `App_Start/`)
- `Views/Web.config`, `Web.config`
- `Data/SchoolContextFactory.cs` (superseded by DI registration in `Program.cs`)

## Files moved

- `Content/` → `wwwroot/Content/` (`Site.css` renamed to `site.css` for Linux
  case-sensitivity)
- `Scripts/` → `wwwroot/Scripts/`

## Package changes (PackageReference, replacing packages.config)

- `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.Design` → 10.0.13
- `Microsoft.Data.SqlClient` → 7.1.1
- `Newtonsoft.Json` → 13.0.4 (stable; avoided 14.0.1-beta)
- `MSMQ.Messaging` → 1.0.4 (namespace is `MSMQ.Messaging`, not `System.Messaging`
  despite nuspec description)
- Security-remediation pins: `System.DirectoryServices`, `System.Security.Cryptography.Pkcs`,
  `System.Security.Permissions` → 10.0.13 each, eliminating transitive `NU1902`-class
  vulnerability warnings pulled in by `MSMQ.Messaging` and `Microsoft.Data.SqlClient`.

## Validation performed

1. `dotnet restore` — zero `NU190x` (vulnerability) warnings.
2. `dotnet build` — 0 Warnings, 0 Errors.
3. `grep -r "System.Web\|System.Messaging"` across `*.cs`/`*.cshtml` — no remaining
   code references (only explanatory comments).
4. Live runtime smoke test against `mcr.microsoft.com/mssql/server:2022-latest`
   (Docker, since discarded after testing):
   - DB auto-creation + seeding verified.
   - All primary GET routes returned 200 (see `task.md` for the full route list).
   - POST `Students/Create` → 302, row persisted (verified via `sqlcmd`).
   - POST `Courses/Create` with multipart file upload → 302, file saved under
     `wwwroot/Uploads/TeachingMaterials/`, DB path column populated (verified, then
     test artifact deleted before commit).
   - `GET /Notifications/GetNotifications` → `{"success":true,"notifications":[],"count":0}`,
     confirming JSON casing matches the original controller's anonymous-object keys.
   - Confirmed the one 500 encountered (`Instructors/Index?id=1`) was a seeded-data
     mismatch (valid IDs are 9–13), not a bug — retested with a valid ID → 200.
   - Confirmed MSMQ-unavailable 500s (seen when testing with the real, non-stubbed
     `NotificationService`) are an environment-only constraint identical to the
     pre-migration app's behavior (MSMQ is Windows-only; `BaseController` always
     eagerly constructed `NotificationService` on every request, before and after this
     migration) — not a regression introduced by this work.
5. Test-only temporary stub of `NotificationService`'s constructor (to isolate and
   validate the rest of the stack from the Windows-only MSMQ dependency) was reverted
   and `diff`-verified byte-for-byte identical to the committed version before
   finishing the task — no stub code is present in the final `Services/NotificationService.cs`.

## Deferred / not applicable (documented, not regressions)

- MSMQ is Windows-only at runtime — pre-existing constraint.
- `~/Content/bootstrap.css` referenced by the old bundle but never existed in the repo.
- `System.Web.Optimization` bundling/minification has no ASP.NET Core equivalent —
  views now reference pre-minified files directly.
- `executionTimeout="3600"` from the old `Web.config` has no direct Kestrel
  action-level equivalent — not reproduced; flagged for follow-up if needed.

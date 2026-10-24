# Task 03 — Upgrade to net10.0 and migrate ASP.NET MVC 5 hosting to ASP.NET Core

> Hand-maintained (the `start_task`/`complete_task` MCP state tools fail in this
> environment — see `tasks.md` note). This file was written retroactively after
> execution to capture research notes, decisions, and gate records for the record.

## Scope

Single project (`ContosoUniversity.csproj`), in-place migration (per plan.md), merged
with task 02 (SDK-style conversion) into one continuous edit pass — justified by the
"All-at-Once small-solution adaptation" rule: 1 project, 1 solution, no other
dependents, no side-by-side host needed.

## Research notes

- **Controllers (6)**: Home, Students, Courses, Departments, Instructors, Notifications
  + shared `BaseController`. No Web API controllers, no OData, no auth/OWIN.
- **`NotificationsController.GetNotifications()`** returns raw JSON read by the
  in-repo `Scripts/notifications.js` (now `wwwroot/Scripts/notifications.js`).
- **File uploads**: `CoursesController` accepts `HttpPostedFileBase` for a
  "teaching material" image, saved under `Server.MapPath(...)`, with
  `Web.config`'s `maxRequestLength`/`maxAllowedContentLength` (10485760 bytes)
  enforcing the size cap.
- **Messaging**: `NotificationService` uses `System.Messaging` (MSMQ) with a queue
  path from `Web.config`'s `NotificationQueuePath` app setting, consumed by every
  request through `BaseController`'s constructor (eager, not lazy).
- **Static assets**: `Content/` and `Scripts/` referenced via
  `System.Web.Optimization` bundles (`BundleConfig.cs`) in `_Layout.cshtml` and in
  8 Create/Edit views that pull in jQuery validation scripts directly.

## Gate record — wire-compatibility gate (`migrating-webapi-odata` skill)

**Subject**: `NotificationsController.GetNotifications()` JSON response, consumed by
`notifications.js`.

**Finding**: `notifications.js` reads **PascalCase** JSON properties
(`notification.Operation`, `notification.CreatedAt`, `notification.Message`,
`notification.CreatedBy`) — this is the shape produced by ASP.NET MVC 5's legacy
`JavaScriptSerializer`, which preserves C# property casing. ASP.NET Core's default
`System.Text.Json` serializer uses a camelCase naming policy, which would silently
rename these properties and break the client.

**Decision: PASS with mitigation (not a STOP)**. This is not an external/separately
hosted consumer with a pinned wire contract outside our control — it is the in-repo
client being migrated in the very same pass. No OData, no Atom/RSS, no documented
public API contract.

**Mitigation applied**: `Program.cs` configures
`AddControllersWithViews().AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null)`
so ASP.NET Core preserves the exact original PascalCase property names. Result:
`notifications.js` required **zero changes**.

**Verification**: smoke-tested `GET /Notifications/GetNotifications` against a live
run — response `{"success":true,"notifications":[],"count":0}` confirms the top-level
anonymous-object keys match the original (author-chosen) lowercase casing byte-for-byte
(verified against `git show HEAD:Controllers/NotificationsController.cs`), and the
`PropertyNamingPolicy = null` setting is in place to preserve `Notification` POCO
casing for any non-empty list.

## Key migration decisions

- **MSMQ package**: Confirmed via a throwaway test project that `MSMQ.Messaging` 1.0.4
  restores and compiles against `net10.0`, but despite the nuspec description ("drop-in
  replacement for System.Messaging") its actual types live under the
  **`MSMQ.Messaging`** namespace, not `System.Messaging`. Verified via a
  metadata-reader-based type lister since runtime reflection failed on a missing
  `System.Security.Permissions` dependency (added as an explicit `PackageReference`).
- **Security remediation**: `MSMQ.Messaging` pulls in `System.DirectoryServices 4.7.0`
  (vulnerable `System.Drawing.Common`, GHSA-rxg9-xrhp-64gj) and
  `Microsoft.Data.SqlClient 7.1.1` pulls in a vulnerable
  `System.Security.Cryptography.Pkcs` (GHSA-2fmv-rv2c-59x7 / GHSA-846f-f764-76mx).
  Both remediated with direct `PackageReference` pins to 10.0.13. `dotnet restore`
  now reports zero `NU190x` vulnerability warnings.
- **Bundling removal**: `System.Web.Optimization` has no ASP.NET Core equivalent.
  All `@Styles.Render`/`@Scripts.Render` calls replaced with direct `<link>`/
  `<script>` tags referencing the moved files under `wwwroot/`.
- **Linux case sensitivity**: `_Layout.cshtml` referenced `~/Content/site.css`
  (lowercase) while the actual file was `Site.css` — harmless under Windows/IIS
  (case-insensitive FS) but a 404 under Kestrel/Linux once served from `wwwroot`
  (case-sensitive FS). Fixed by renaming the file.
- **`~/Content/bootstrap.css`**: referenced by the old `BundleConfig.cs` bundle but
  never existed in the repo in the first place — pre-existing gap, not a migration
  regression, left as-is (no `<link>` emitted for it).
- **`[Bind(Include = "...")]` → `[Bind("...")]`**: positional constructor in Core's
  `BindAttribute`.
- **`TryUpdateModel(model, prefix, string[] includeProperties)`** → async,
  expression-based `TryUpdateModelAsync(model, prefix, expr1, expr2, ...)`; actions
  converted to `async Task<ActionResult>`.
- **File uploads**: `HttpPostedFileBase` → `IFormFile`; `Server.MapPath(...).SaveAs(...)`
  → injected `IWebHostEnvironment.WebRootPath` + `FileStream` +
  `await file.CopyToAsync(stream)`. The `maxRequestLength`/`maxAllowedContentLength`
  constraint (10485760 bytes) reproduced via `[RequestSizeLimit(10485760)]` on the
  upload actions.
- **`JsonRequestBehavior.AllowGet`**: dropped — no ASP.NET Core equivalent/need (Core's
  `Json()` helper permits GET responses by default).
- **`HomeController.Unauthorized()` name collision**: `ControllerBase.Unauthorized()`
  already exists in Core (returns 401); the original action of the same name needed
  the `new` keyword to explicitly hide the base member and preserve its original
  "render an informational view" semantics.
- **SDK-style pitfalls**: deleted `Properties/AssemblyInfo.cs` (duplicate-attribute
  errors against SDK-style auto-generated assembly attributes). `ImplicitUsings` kept
  `disable` (existing repo style) — required explicit `using` statements in
  `Program.cs` for `Microsoft.AspNetCore.Builder`, `Microsoft.Extensions.Configuration`,
  `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Hosting`.

## Runtime validation performed

Ran the app against a real SQL Server (Docker `mcr.microsoft.com/mssql/server:2022-latest`)
with `ASPNETCORE_ENVIRONMENT=Development`:
- DB creation + seed data (`DbInitializer`) succeeded end-to-end (Students, Instructors,
  Courses, Departments, Enrollments, CourseAssignments, OfficeAssignments).
- All page routes returned HTTP 200: `/`, `/Home/About`, `/Students(+Create/Details/Edit)`,
  `/Courses(+Create/Details)`, `/Departments(+Create)`, `/Instructors/Index` (with a valid
  ID), `/Notifications`, `/Notifications/GetNotifications`, and static assets under
  `/Content`/`/Scripts`.
- POST `Students/Create` (antiforgery token + form fields) → 302 redirect, row verified
  persisted in SQL Server.
- POST `Courses/Create` with a multipart file upload → 302 redirect, file verified saved
  under `wwwroot/Uploads/TeachingMaterials/`, DB row's `TeachingMaterialImagePath`
  verified populated.
- One apparent failure (`Instructors/Index?id=1` → 500, `Sequence contains no
  elements`) was **test-data mismatch**, not a bug: the freshly seeded DB's instructor
  IDs are 9–13, not 1. Retested with `id=9` → 200.
- **Environment-only constraint confirmed, not a regression**: with the real
  (non-stubbed) `NotificationService`, every single request failed with
  `InvalidOperationException: Message Queuing has not been installed on this
  computer.` — because `BaseController`'s constructor eagerly constructs
  `NotificationService`, which calls `MessageQueue.Exists(...)` immediately. This is
  identical pre-existing architecture (the original MVC 5 `BaseController` also
  eagerly `new`'d a `NotificationService` on every request) — MSMQ is a Windows-only
  feature that was never going to be available on this Linux sandbox, with or without
  this migration. To validate the rest of the stack independently, the constructor
  body was **temporarily** wrapped in a try/catch (not committed — reverted
  byte-for-byte via `diff -q` confirmation afterward) purely for this local smoke test.

## Known/deferred items (not regressions — carried forward from the original app or structurally unavoidable)

- **MSMQ.Messaging is Windows-only at runtime.** This was true before the migration
  too (`System.Messaging`/MSMQ requires the Windows MSMQ feature). Not fixable by any
  .NET version — MSMQ has no Linux implementation. No action taken; this is a hosting
  environment requirement to document, not a code defect.
- **`~/Content/bootstrap.css`** was referenced by the old bundle but never existed in
  the repo — pre-existing gap, left as-is.
- **Bundling/minification** (`System.Web.Optimization`) has no ASP.NET Core
  equivalent — dropped; views reference the already-minified files directly.
- **`executionTimeout="3600"`** from the old `Web.config` has no direct
  Kestrel/ASP.NET Core action-level equivalent (would require a custom
  `IHttpContext`/timeout middleware or reverse-proxy-level config) — not reproduced.
  Flagged for follow-up if long-running request support is required in production.

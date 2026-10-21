# Progress — 01.06-controller-students

## What changed
- `Controllers/StudentsController.cs`: full migration to `Microsoft.AspNetCore.Mvc`.
  - `using System.Web.Mvc;`/`using System.Net;` removed; `using Microsoft.AspNetCore.Mvc;` added.
  - Added constructor `StudentsController(SchoolContext db, INotificationService notificationService) :
    base(...)` for DI (no explicit constructor existed before — relied on `BaseController`'s
    parameterless pattern with `new`).
  - `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `StatusCode(400)` (3 occurrences:
    `Details`, `Edit` GET, `Delete` GET).
  - `HttpNotFound()` → `NotFound()` (3 occurrences).
  - `[Bind(Include = "LastName,FirstMidName,EnrollmentDate")]` → `[Bind("LastName,FirstMidName,EnrollmentDate")]`
    and `[Bind(Include = "ID,LastName,FirstMidName,EnrollmentDate")]` →
    `[Bind("ID,LastName,FirstMidName,EnrollmentDate")]` (Core's `BindAttribute` constructor takes
    `params string[]` directly, no named `Include` argument).
  - Removed the `protected override void Dispose(bool disposing)` override — it only contained a
    comment (`// Base class will dispose db and notificationService`) and `BaseController` no longer
    overrides `Dispose` (DI container owns scoped `SchoolContext`/singleton `INotificationService`
    lifetime now), so the override is dead code.
  - `Trace.TraceError(...)` (`System.Diagnostics`) — unchanged, fully supported on .NET Core/10.
  - EF Core query/`db.Entry(...).State`/`SaveChanges()` — unchanged, pure EF Core API already in use
    (project was already on EF Core 3.1.32 before this migration).
- Confirmed `PaginatedList<T>` (`PaginatedList.cs`) is framework-agnostic (plain `List<T>` subclass
  over `IQueryable<T>`, no `System.Web` dependency) — no changes needed, compiles as-is.
- Reviewed all 5 `Views/Students/*.cshtml` files: only use `Html.BeginForm`, `Html.AntiForgeryToken`,
  `Html.ValidationSummary`, `Html.LabelFor`, `Html.EditorFor`, `Html.ValidationMessageFor`,
  `Html.DisplayNameFor`, `Html.DisplayFor`, `Html.ActionLink`, `Html.HiddenFor`, `Html.TextBox`,
  `Html.Raw` — all of these HTML helper extension methods are available in ASP.NET Core MVC via
  `Microsoft.AspNetCore.Mvc.ViewFeatures`/`Microsoft.AspNetCore.Mvc.Rendering` (included by
  `AddControllersWithViews()`), per the parent task's decision to keep `@Html.*` helpers as-is. No
  view file changes were needed.

## Files touched
- Modified: `Controllers/StudentsController.cs`

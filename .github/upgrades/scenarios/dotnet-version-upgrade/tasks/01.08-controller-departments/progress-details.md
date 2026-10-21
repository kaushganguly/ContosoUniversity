# Progress — 01.08-controller-departments

## What changed
- `Controllers/DepartmentsController.cs`: full migration to `Microsoft.AspNetCore.Mvc`.
  - `using System.Web.Mvc;`/`System.Net` removed; added `Microsoft.AspNetCore.Mvc` and
    `Microsoft.AspNetCore.Mvc.Rendering` (for `SelectList`).
  - Added constructor `DepartmentsController(SchoolContext db, INotificationService notificationService)
    : base(...)` for DI.
  - `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `StatusCode(400)`; `HttpNotFound()` →
    `NotFound()` (3 call sites each: Details, Edit GET, Delete GET).
  - `[Bind(Include = "...")]` → `[Bind("...")]` (Create and Edit POST actions).
  - Removed the `Dispose(bool disposing)` override that explicitly called `db.Dispose()` — under DI,
    the container owns and disposes the scoped `SchoolContext` at the end of the request; an explicit
    `Dispose()` call here would be redundant/unsafe (double-dispose) now that the context is no longer
    constructed by the controller itself.
  - The entire `DbUpdateConcurrencyException` handling block (reading `ex.Entries.Single()`,
    `entry.GetDatabaseValues()`, `databaseEntry.ToObject()`, per-property comparison against
    `clientValues`, and restoring `department.RowVersion = databaseValues.RowVersion`) is pure EF Core
    API and required **zero changes** — confirmed these APIs are unchanged between the project's prior
    EF Core 3.1.32 and the now-upgraded EF Core 10.0.13 package (both expose the same
    `DbUpdateConcurrencyException.Entries`/`EntityEntry.GetDatabaseValues()`/`PropertyValues.ToObject()`
    surface).
- Reviewed `Views/Departments/Edit.cshtml`: confirmed the `@Html.HiddenFor(model => model.RowVersion)`
  hidden field (for concurrency token round-trip) and all other `@Html.*` helpers used
  (`BeginForm`, `AntiForgeryToken`, `ValidationSummary`, `HiddenFor`, `LabelFor`, `EditorFor`,
  `ValidationMessageFor`, `DropDownList`, `ActionLink`) are all supported unchanged in ASP.NET Core MVC.
  No view file changes were needed for any of the 5 `Views/Departments/*.cshtml` files.

## Files touched
- Modified: `Controllers/DepartmentsController.cs`

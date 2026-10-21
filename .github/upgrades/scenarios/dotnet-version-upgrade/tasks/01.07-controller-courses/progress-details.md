# Progress — 01.07-controller-courses

## What changed
- `Controllers/CoursesController.cs`: full migration to `Microsoft.AspNetCore.Mvc`.
  - `using System.Web.Mvc;`/`System.Net`/`System.Web` removed; added `Microsoft.AspNetCore.Hosting`,
    `Microsoft.AspNetCore.Http`, `Microsoft.AspNetCore.Mvc`, `Microsoft.AspNetCore.Mvc.Rendering`
    (for `SelectList`, which moved namespaces from `System.Web.Mvc` to
    `Microsoft.AspNetCore.Mvc.Rendering` in Core).
  - Added constructor injecting `SchoolContext`, `INotificationService` (via `base(...)`), and
    `IWebHostEnvironment env` (stored as `_env`) — needed to replace `Server.MapPath`.
  - `HttpPostedFileBase teachingMaterialImage` → `IFormFile teachingMaterialImage` parameter type on
    both `Create` and `Edit` POST actions.
  - `teachingMaterialImage.ContentLength` → `teachingMaterialImage.Length` (both size-validation and
    upload-presence checks, 4 occurrences total across Create/Edit).
  - `Server.MapPath("~/Uploads/TeachingMaterials/")` → `Path.Combine(_env.WebRootPath, "Uploads",
    "TeachingMaterials")`.
  - `teachingMaterialImage.SaveAs(filePath)` → `using (var stream = new FileStream(filePath,
    FileMode.Create)) { await teachingMaterialImage.CopyToAsync(stream); }` — both `Create` and `Edit`
    action signatures changed from `ActionResult` to `async Task<ActionResult>` to support the await.
  - Old-file deletion in `Edit` and `DeleteConfirmed` previously used `Server.MapPath(relativePath)`
    on the stored `TeachingMaterialImagePath` (e.g. `~/Uploads/TeachingMaterials/xyz.png`) — replaced
    with `Path.Combine(_env.WebRootPath, path.Replace("~/", "").Replace('/', Path.DirectorySeparatorChar))`
    to resolve the same relative path against `wwwroot` (where `Uploads/` now lives as a runtime-created
    subfolder of `wwwroot`, consistent with ASP.NET Core static file serving via `UseStaticFiles()` from
    01.01/01.04).
  - `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `StatusCode(400)`; `HttpNotFound()` →
    `NotFound()` (3 call sites each, same pattern as 01.06).
  - `[Bind(Include = "...")]` → `[Bind("...")]` (2 occurrences).
  - Removed the dead `Dispose(bool disposing)` override (same rationale as 01.06 — DI owns lifetime now).
  - `System.IO.File.Exists`/`.Delete`, `Directory.Exists`/`.CreateDirectory`, `Path.GetExtension`,
    `Path.Combine` — unchanged, fully supported on .NET 10/Linux.
- Confirmed via grep that all 4 `Views/Courses/*.cshtml` files already declare
  `enctype = "multipart/form-data"` on their `Html.BeginForm` calls (Create.cshtml, Edit.cshtml) — no
  view changes needed for the upload form itself. `@Url.Content(Model.TeachingMaterialImagePath)` /
  `@Url.Content(item.TeachingMaterialImagePath)` usages (Details.cshtml, Edit.cshtml, Index.cshtml) are
  unchanged — `Url.Content` with a `~/`-rooted path resolves correctly under ASP.NET Core's
  `UseStaticFiles()` against `wwwroot`, same semantics as MVC5's `Server.MapPath`-relative URL
  resolution for client-rendered `<img src>` tags.

## Files touched
- Modified: `Controllers/CoursesController.cs`

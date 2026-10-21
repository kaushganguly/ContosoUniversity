# 01.07-controller-courses: Migrate CoursesController + its views to ASP.NET Core (file upload)

## Objective
Migrate Controllers/CoursesController.cs and Views/Courses/* to Microsoft.AspNetCore.Mvc, including the teaching-material image upload feature.

## Scope
- `HttpPostedFileBase teachingMaterialImage` parameter -> `IFormFile teachingMaterialImage`.
- `teachingMaterialImage.ContentLength` -> `teachingMaterialImage.Length`; `teachingMaterialImage.FileName` unchanged; `teachingMaterialImage.SaveAs(filePath)` -> stream copy: `using var stream = new FileStream(filePath, FileMode.Create); await teachingMaterialImage.CopyToAsync(stream);` (action methods become `async Task<ActionResult>`).
- `Server.MapPath("~/Uploads/TeachingMaterials/")` -> inject `IWebHostEnvironment` in the constructor (via BaseController or directly) and use `Path.Combine(_env.WebRootPath, "Uploads", "TeachingMaterials")`.
- `HttpStatusCodeResult`/`HttpNotFound()` -> `StatusCode(400)`/`NotFound()` as in 01.06.
- `[Bind(Include = "...")]` -> `[Bind("...")]`.
- `System.IO.File.Delete`/`Directory.CreateDirectory`/`Directory.Exists` all work unchanged in net10.0.
- Review Views/Courses/*.cshtml for file-upload form (`enctype=multipart/form-data` — verify present; Core needs it explicitly on the form tag, same as MVC5).

## Depends on
01.01, 01.02, 01.03, 01.04, 01.05.

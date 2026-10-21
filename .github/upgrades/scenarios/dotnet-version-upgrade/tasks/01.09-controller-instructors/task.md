# 01.09-controller-instructors: Migrate InstructorsController + its views to ASP.NET Core (TryUpdateModelAsync)

## Objective
Migrate Controllers/InstructorsController.cs and Views/Instructors/* to Microsoft.AspNetCore.Mvc. This is the most complex controller — handles course-assignment many-to-many updates and uses TryUpdateModel.

## Scope
- `HttpStatusCodeResult`/`HttpNotFound()` -> `StatusCode(400)`/`NotFound()`.
- `[Bind(Include = "...")]` -> `[Bind("...")]`.
- `TryUpdateModel(instructorToUpdate, "", new string[] {...})` -> `await TryUpdateModelAsync(instructorToUpdate, "", new string[] {...})`; change the `Edit(int? id, string[] selectedCourses)` POST action to `async Task<ActionResult>` (requires `TryUpdateModelAsync` which is available on `ControllerBase` in ASP.NET Core — confirm via get_member_info/get_type_info if signature differs from the Framework overload used here).
- `PopulateAssignedCourseData`/`UpdateInstructorCourses` private helpers are plain C#/EF Core LINQ — no change expected beyond compiling against upgraded EF Core.
- Review Views/Instructors/*.cshtml (Index has course/enrollment drill-down links, Create/Edit have course-assignment checkboxes) for compile under Core Razor.

## Depends on
01.01, 01.02, 01.03, 01.04, 01.05.

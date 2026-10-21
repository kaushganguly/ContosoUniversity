# 01.06-controller-students: Migrate StudentsController + its views to ASP.NET Core

## Objective
Migrate Controllers/StudentsController.cs and Views/Students/* to Microsoft.AspNetCore.Mvc.

## Scope
- `HttpStatusCodeResult(HttpStatusCode.BadRequest)` -> `StatusCode(400)` (or `BadRequest()`).
- `HttpNotFound()` -> `NotFound()`.
- `[Bind(Include = "...")]` -> `[Bind("...")]` (Core's BindAttribute takes a params string[] directly).
- `PaginatedList<Student>.Create(students, pageNumber, pageSize)` — PaginatedList.cs is framework-agnostic (plain List<T> subclass over IQueryable), verify it compiles as-is under net10.0; no change expected.
- Review Views/Students/*.cshtml for pagination links (`@Html.ActionLink` with sort/paging params) — verify compile.

## Depends on
01.01, 01.02, 01.03, 01.04, 01.05 (shared _ViewImports from 01.05).

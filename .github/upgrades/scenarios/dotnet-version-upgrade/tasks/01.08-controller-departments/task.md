# 01.08-controller-departments: Migrate DepartmentsController + its views to ASP.NET Core (concurrency handling)

## Objective
Migrate Controllers/DepartmentsController.cs and Views/Departments/* to Microsoft.AspNetCore.Mvc, preserving the optimistic-concurrency (RowVersion) edit-conflict handling.

## Scope
- `HttpStatusCodeResult`/`HttpNotFound()` -> `StatusCode(400)`/`NotFound()`.
- `[Bind(Include = "...")]` -> `[Bind("...")]`.
- `DbUpdateConcurrencyException` handling logic (reading `ex.Entries`, `GetDatabaseValues()`) is EF Core API, unchanged — verify compiles against the upgraded EF Core package version from 01.01.
- Review Views/Departments/Edit.cshtml for the RowVersion hidden field and concurrency error display — verify compile under Core Razor.

## Depends on
01.01, 01.02, 01.03, 01.04, 01.05.

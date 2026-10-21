# Progress — 01.05-controller-home

## What changed
- `Controllers/HomeController.cs`: `using System.Web.Mvc;` → `using Microsoft.AspNetCore.Mvc;`.
  Added explicit constructor `HomeController(SchoolContext db, INotificationService notificationService) :
  base(db, notificationService)` — required now that `BaseController` (01.01) takes DI dependencies
  instead of constructing them with `new`. All 5 action methods (`Index`, `About`, `Contact`, `Error`,
  `Unauthorized`) are unchanged — none use `HttpContext.Current`, status-code helpers, or any other
  System.Web.Mvc-only API, confirmed by inspection.
- Created `Views/_ViewImports.cshtml` (first controller migrated, so this shared file is created now):
  `@using ContosoUniversity`, `@using ContosoUniversity.Models`,
  `@using ContosoUniversity.Models.SchoolViewModels`, and
  `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`. Namespaces were confirmed against the actual
  `Models/*.cs` and `Models/SchoolViewModels/*.cs` files (all live in `ContosoUniversity.Models` or
  `ContosoUniversity.Models.SchoolViewModels`; `PaginatedList` lives in the root `ContosoUniversity`
  namespace).
- Reviewed `Views/Home/Index.cshtml`, `About.cshtml`, `Contact.cshtml` for System.Web.Mvc-only API
  usage: only `@Html.DisplayFor`, `@Url.Action`, `@model` — all supported unchanged in ASP.NET Core
  Razor. No changes needed to these view files.

## Files touched
- Modified: `Controllers/HomeController.cs`
- Added: `Views/_ViewImports.cshtml`

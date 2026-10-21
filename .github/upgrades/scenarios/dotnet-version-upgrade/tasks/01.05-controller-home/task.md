# 01.05-controller-home: Migrate HomeController + its views to ASP.NET Core

## Objective
Migrate Controllers/HomeController.cs and Views/Home/* from System.Web.Mvc to Microsoft.AspNetCore.Mvc. Simplest controller, migrate first.

## Scope
- Change `using System.Web.Mvc;` to `using Microsoft.AspNetCore.Mvc;`; base class `Controller` unchanged.
- No HttpContext/status-code APIs used here — verify build after change.
- Review Views/Home/Index.cshtml, About.cshtml, Contact.cshtml for `@Html.ActionLink`/other System.Web.Mvc-only APIs (ActionLink/Html helpers used elsewhere are retained per the parent task's decision; just verify compile under Core Razor).
- Add `_ViewImports.cshtml` under Views/ (shared for the whole app) with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` and necessary `@using` statements (ContosoUniversity.Models, ContosoUniversity.Models.SchoolViewModels) if not already created by an earlier subtask — create it here since Home is first.

## Depends on
01.01, 01.02, 01.03, 01.04 (DI/config/static assets must be in place first per ordering).

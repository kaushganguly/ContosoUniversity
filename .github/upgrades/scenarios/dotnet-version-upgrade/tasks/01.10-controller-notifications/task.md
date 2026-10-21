# 01.10-controller-notifications: Migrate NotificationsController + its view to ASP.NET Core (JSON endpoints)

## Objective
Migrate Controllers/NotificationsController.cs and Views/Notifications/Index.cshtml to Microsoft.AspNetCore.Mvc, wiring it to the new INotificationService from 01.03.

## Scope
- `using System.Web.Mvc;` -> `using Microsoft.AspNetCore.Mvc;`.
- `JsonResult GetNotifications()` -> keep `JsonResult` (exists in Core too) or switch to `IActionResult` returning `Ok(new {...})`; drop `JsonRequestBehavior.AllowGet` argument entirely (Core's `Json()` allows GET by default, no behavior flag parameter exists).
- Constructor now receives `INotificationService` via DI (from BaseController, refactored in 01.01/01.03) instead of `new NotificationService()`.
- `Index()` action unchanged (`return View();`).
- Verify Views/Notifications/Index.cshtml compiles; update MSMQ-description text per 01.03's doc-accuracy note if not already done there.

## Depends on
01.01, 01.02, 01.03, 01.04, 01.05.

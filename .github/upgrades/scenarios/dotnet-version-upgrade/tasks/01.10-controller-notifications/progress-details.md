# Progress — 01.10-controller-notifications

## What changed
- `Controllers/NotificationsController.cs`: full migration to `Microsoft.AspNetCore.Mvc`.
  - `using System.Web.Mvc;` → `using Microsoft.AspNetCore.Mvc;`; `JsonResult` return type kept
    unchanged (type exists identically in `Microsoft.AspNetCore.Mvc`).
  - Dropped the `JsonRequestBehavior.AllowGet` second argument from both `Json(...)` calls in
    `GetNotifications()` — ASP.NET Core's `Json()` helper has no behavior-flag parameter and allows
    GET requests to return JSON by default (no MVC5-era JSON-hijacking restriction).
  - Added constructor `NotificationsController(SchoolContext db, INotificationService
    notificationService) : base(...)` for DI — the controller already used the inherited
    `notificationService` field (from `BaseController`, refactored in 01.01/01.03) unchanged in both
    `GetNotifications()` and `MarkAsRead(int id)`.
  - `Index()` action unchanged (`return View();`).
- Confirmed `wwwroot/js/notifications.js` (relocated in 01.04) calls `fetch('/Notifications/GetNotifications', ...)`
  — an absolute path matching the unchanged default MVC route convention
  (`{controller=Home}/{action=Index}/{id?}`), so no client-side changes were needed.
- Confirmed `Views/Notifications/Index.cshtml`'s MSMQ-description text was already updated to describe
  the in-process channel queue as part of subtask 01.03 (per that subtask's doc-accuracy note) — no
  further changes needed here. Remaining `@Html.ActionLink` calls in this view are standard and
  unaffected.

## Files touched
- Modified: `Controllers/NotificationsController.cs`

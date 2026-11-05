# Wire Compatibility Gate — `migrating-webapi-odata` Applicability Check

## Scope
`NotificationsController.GetNotifications()` / `MarkAsRead(int id)` — the only
JSON-returning endpoints in the application (`System.Web.Mvc.JsonResult`).
All other controllers return Razor `View()`/HTML.

## Applicability Check

- No OData package referenced anywhere in the solution (`Microsoft.AspNet.WebApi.OData`,
  `Microsoft.AspNet.OData` absent from `packages.config`/csproj).
- No Atom formatters, no custom `ODataEntityTypeSerializer`, no API documentation or
  contract tests found in the repo.
- Searched the entire repo for consumers of these two endpoints: the **only** consumer
  is `Scripts/notifications.js` (same repository, same migration scope, polled via
  `fetch('/Notifications/GetNotifications')` and a `mark-read` POST). No external
  service, mobile app, Swagger/OpenAPI contract, or third-party integration references
  these routes.
- No repository instructions or user-provided compatibility hints require preserving
  this specific wire shape for outside consumers.

**Verdict: NOT APPLICABLE** — endpoints are internal-only (same-repo browser client,
migrated together in this same task), not externally consumed, no OData/Atom involved.
The gate's STOP conditions are about protecting consumers *outside* the coordinated
migration; here the only consumer is migrated in lockstep.

## Preserving the existing shape anyway (defense in depth)

Even though the gate does not require it, the current `JsonResult` uses MVC5's default
`JavaScriptSerializer`, which serializes C# properties as **PascalCase** (`Operation`,
`EntityType`, `Message`, `CreatedAt`, `CreatedBy`) — `notifications.js` reads exactly
those PascalCase field names. ASP.NET Core's default `System.Text.Json` serializes as
**camelCase**, which would silently break `notifications.js` if left at defaults.

Decision: configure JSON options in `Program.cs` to keep the original casing
(`options.JsonSerializerOptions.PropertyNamingPolicy = null`) so the existing
`notifications.js` continues to work unmodified, preserving the original wire
contract exactly. Recorded here for traceability; implemented in task 03.

# Progress — 01.04-static-assets-and-bundling

## What changed
- Confirmed real file inventory: `Content/Site.css`, `Content/notifications.css`,
  `Scripts/*` (jQuery 3.4.1, jquery.validate + unobtrusive, bootstrap.js/bootstrap.min.js,
  respond.js/min.js, modernizr-2.6.2.js, notifications.js, plus `.vsdoc`/`.map` dev-only files
  that were intentionally NOT copied forward since they have no runtime purpose).
- Created `wwwroot/css/` and `wwwroot/js/`, copying forward only the files actually referenced by
  bundles/views: `site.css`, `notifications.css`, `jquery-3.4.1.min.js`, `jquery.validate.min.js`,
  `jquery.validate.unobtrusive.min.js`, `bootstrap.min.js`, `respond.min.js`, `modernizr-2.6.2.js`,
  `notifications.js`.
- Deleted the old `Content/` and `Scripts/` folders and `App_Start/BundleConfig.cs` (and the now-empty
  `App_Start/` folder).
- Noted: `App_Start/BundleConfig.cs`'s `~/Content/css` StyleBundle referenced `~/Content/bootstrap.css`,
  which does not exist in the repo (only `Site.css`/`notifications.css` exist) — this was already a
  latent dead reference in the legacy app, not something introduced by this migration. Bootstrap styling
  in this app comes only from Bootstrap's JS component behavior plus the custom `Site.css`; no separate
  bootstrap.css file needed to be carried forward.
- Updated `Views/Shared/_Layout.cshtml`: replaced `@Styles.Render("~/Content/css")` +
  `@Scripts.Render("~/bundles/modernizr")` + `@Scripts.Render("~/bundles/jquery")` +
  `@Scripts.Render("~/bundles/bootstrap")` with direct `<link>`/`<script>` tags pointing at the new
  `wwwroot` paths (`~/css/site.css`, `~/css/notifications.css`, `~/js/modernizr-2.6.2.js`,
  `~/js/jquery-3.4.1.min.js`, `~/js/bootstrap.min.js`, `~/js/respond.min.js`, `~/js/notifications.js`).
- Grepped the full `Views/` tree for remaining `@Scripts.Render`/`@Styles.Render`/`Content/`/`Scripts/`
  usages and found 8 additional occurrences of `@Scripts.Render("~/bundles/jqueryval")` in the
  Create/Edit views of Departments, Students, Courses, Instructors — replaced each with direct
  `<script src="~/js/jquery.validate.min.js">` + `<script src="~/js/jquery.validate.unobtrusive.min.js">`
  tags (preserving unobtrusive client-side validation behavior).
- Confirmed `Program.cs` (from 01.01) already calls `app.UseStaticFiles()`.
- Final grep across `Views/`, `App_Start/`, `Program.cs` confirms zero remaining
  `@Scripts.Render`/`@Styles.Render`/`System.Web.Optimization`/`BundleConfig` references.

## Files touched
- Added: `wwwroot/css/site.css`, `wwwroot/css/notifications.css`, `wwwroot/js/*` (8 files)
- Removed: `Content/` (folder), `Scripts/` (folder), `App_Start/BundleConfig.cs`, `App_Start/` (now empty, removed)
- Modified: `Views/Shared/_Layout.cshtml`, `Views/Departments/Edit.cshtml`, `Views/Departments/Create.cshtml`,
  `Views/Students/Edit.cshtml`, `Views/Students/Create.cshtml`, `Views/Courses/Edit.cshtml`,
  `Views/Courses/Create.cshtml`, `Views/Instructors/Edit.cshtml`, `Views/Instructors/Create.cshtml`

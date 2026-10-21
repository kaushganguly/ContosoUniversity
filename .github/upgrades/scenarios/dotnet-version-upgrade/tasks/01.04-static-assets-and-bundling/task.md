# 01.04-static-assets-and-bundling: Migrate Content/Scripts to wwwroot; remove System.Web.Optimization bundling

## Objective
Move static assets to wwwroot and replace System.Web.Optimization bundle references in views with direct <script>/<link> tags, per the SHOULD web-bundling-and-static-assets breakdown hint.

## Scope
- Create wwwroot/ and move Content/*.css, Scripts/*.js (bootstrap, jquery, jquery.validate*, modernizr, respond.js, notifications.js) under wwwroot/lib or wwwroot/css+wwwroot/js as appropriate (simple flat move is acceptable for this app's size).
- Delete App_Start/BundleConfig.cs.
- Update Views/Shared/_Layout.cshtml: replace `@Styles.Render("~/Content/css")` and `@Scripts.Render(...)` calls with direct `<link>`/`<script>` tags pointing at the new wwwroot paths.
- Ensure Program.cs (from 01.01) calls `app.UseStaticFiles()`.
- Grep the whole Views/ tree for any other `@Scripts.Render`/`@Styles.Render` usage and fix all occurrences.

## Depends on
01.01 (Program.cs exists for UseStaticFiles).

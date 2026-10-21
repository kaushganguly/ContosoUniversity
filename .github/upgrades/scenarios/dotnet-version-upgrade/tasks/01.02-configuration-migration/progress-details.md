# Progress — 01.02-configuration-migration

## What changed
- Created `appsettings.json` with `ConnectionStrings:DefaultConnection` carrying over the exact
  LocalDB connection string previously in `Web.config` (`ContosoUniversityNoAuthEFCore` database,
  Integrated Security, MARS enabled).
- Created `appsettings.Development.json` with EF Core informational logging for dev diagnostics.
- Confirmed `Program.cs` (from 01.01) already wires `builder.Configuration.GetConnectionString("DefaultConnection")`
  into `AddDbContext<SchoolContext>` and calls `DbInitializer.Initialize` once at startup via a DI scope — no
  further changes needed there.
- Deleted `Web.config` and `Views/Web.config` — not used by ASP.NET Core Razor hosting.
- Dropped MVC5/WebPages-only appSettings keys (`webpages:Version`, `webpages:Enabled`,
  `ClientValidationEnabled`, `UnobtrusiveJavaScriptEnabled`) — no ASP.NET Core equivalent needed.
- Confirmed `NotificationQueuePath` appSetting is intentionally dropped (MSMQ path config), since the
  MSMQ replacement in 01.03 uses an in-process channel with no path configuration.
- Confirmed `ConfigurationManager` is referenced in exactly one place in the codebase
  (`Services/NotificationService.cs:17`, reading the now-removed `NotificationQueuePath` setting) — this
  will be removed/replaced as part of 01.03's rewrite of that file, not here.
- Assembly binding redirects: none remain, since they only existed in `Web.config`, which is now deleted.

## Files touched
- Added: `appsettings.json`, `appsettings.Development.json`
- Removed: `Web.config`, `Views/Web.config`

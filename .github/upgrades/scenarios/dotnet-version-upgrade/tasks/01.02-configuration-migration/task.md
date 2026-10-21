# 01.02-configuration-migration: Web.config -> appsettings.json + IConfiguration wiring

## Objective
Migrate Web.config appSettings/connectionStrings to appsettings.json (+ appsettings.Development.json if useful) and wire IConfiguration end to end. Remove ConfigurationManager usage.

## Scope
- Create appsettings.json with ConnectionStrings:DefaultConnection (LocalDB value from Web.config) and any retained appSettings (drop MVC5/WebPages-only keys: webpages:Version, webpages:Enabled, ClientValidationEnabled, UnobtrusiveJavaScriptEnabled; NotificationQueuePath is dropped since MSMQ is being replaced in 01.03).
- Update Program.cs AddDbContext to read builder.Configuration.GetConnectionString("DefaultConnection").
- Call Data/DbInitializer.Initialize via a scoped IServiceScope right after `var app = builder.Build();` and before `app.Run()`.
- Delete Web.config and Views/Web.config (no longer used by ASP.NET Core Razor).
- Remove any remaining `using System.Configuration;` / ConfigurationManager references in the codebase.
- Remove assembly binding redirects (were only in Web.config, now deleted).

## Depends on
01.01 (Program.cs must exist).

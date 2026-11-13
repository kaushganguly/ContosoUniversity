# Upgrade Plan — ContosoUniversity → .NET 10.0

### Selected Strategy
**All-At-Once** — Single project (`ContosoUniversity.csproj`), currently .NET Framework 4.8, non-SDK-style, upgraded in one operation.
**Rationale**: 1 project, clear scope, no dependency graph to manage — framework-migration planning rules fix the strategy to All-at-Once for single-project .NET Framework solutions.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project, no dependency graph |
| Project Approach (Web Projects) | In-place rewrite | ≤10 controllers (7), low `HttpContext.Current` usage (0 occurrences), low complexity assessment |
| Unsupported Packages | Resolve Inline | Only 2 incompatible packages (Antlr, Microsoft.AspNet.Web.Optimization), small enough to research inline |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | In-place approach confirmed, minimal `HttpContext.Current` usage |
| Assembly Binding Redirects | Remove Binding Redirects | Standard VS-boilerplate redirects with no underlying version conflicts; web.config is retired entirely by this migration |
| Nullable Reference Types | Enable Nullable Reference Types | Small codebase (3,392 LOC), single project, low-complexity assessment |

## Project

- `ContosoUniversity.csproj` — ASP.NET MVC 5 web application, .NET Framework 4.8, non-SDK-style, `packages.config`. 7 controllers, EF Core 3.1.32 already in use (not EF6), Microsoft.Extensions.DependencyInjection already in use (no third-party DI container), no third-party logging framework, no Forms/Windows/OWIN authentication detected, uses System.Messaging (MSMQ) for a notification queue.

## Tasks

### 01-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert the legacy non-SDK-style `ContosoUniversity.csproj` (`ToolsVersion="15.0"`, `packages.config`, `<Import Project="...Microsoft.WebApplication.targets">`) to SDK-style `Microsoft.NET.Sdk.Web` format while remaining on `net48` — this is a structural change only, kept separate from the TFM/ASP.NET Core rewrite per .NET Framework migration planning rules (different failure modes: structural vs API-surface). Migrate all 45 `packages.config` references to `<PackageReference>` items as part of this conversion.

Known risks: binding redirects (12 `dependentAssembly` entries in `Web.config`) become unnecessary once SDK-style/PackageReference manage assembly resolution — remove them as part of cleanup rather than hand-maintaining. The project currently still targets `net48` after this task; do not change the TFM here.

Research starting points: current `ContosoUniversity.csproj` structure (`ToolsVersion`, manual `<Compile>`/`<Content>` item lists, `<Import>` of `Microsoft.WebApplication.targets` and `Microsoft.CSharp.targets`), full `packages.config` package list (45 packages, 26 need version upgrades per assessment — but version upgrades themselves happen in task 02, this task only changes the reference mechanism).

**Done when**: `ContosoUniversity.csproj` is SDK-style (`Microsoft.NET.Sdk.Web`), still targets `net48`, `packages.config` is removed with all packages present as `<PackageReference>`, and the project still builds successfully on `net48` before any ASP.NET Core migration work begins.

### 02-aspnet-core-migration: Migrate ContosoUniversity from ASP.NET MVC (System.Web) to ASP.NET Core MVC on net10.0

Perform the full in-place rewrite of `ContosoUniversity.csproj` from .NET Framework 4.8 / System.Web MVC to ASP.NET Core MVC on `net10.0`. This is an in-place (not side-by-side) migration — the assessment shows a small web surface (7 controllers, 3,392 LOC, low complexity), so the entire System.Web → ASP.NET Core rewrite happens within this one task, following the `migrating-aspnet-framework-to-core` skill's In-Place mode step sequence: project retarget, minimal host (`Program.cs`), configuration (`Web.config` → `appsettings.json`), DI container wiring, controllers, middleware/pipeline (`Global.asax` → `Program.cs`/middleware), views/static assets (bundling → `wwwroot` + native `<script>`/`<link>` tags), then cleanup.

Known risks and assessment context:
- **Package upgrades (26 of 45 need updates)**: EF Core 3.1.32 → 10.0.15 (already EF Core, not EF6 — no EDMX/code-first migration needed, but EF Core 3.1 → 10 spans several major versions, check for behavioral/API changes), `Microsoft.Extensions.*` 3.1.32 → 10.0.15, `Microsoft.Data.SqlClient` 2.1.4 → ≥7.1.2 (**security vulnerability — CVE present in 2.1.4, this upgrade is mandatory for the security compliance success criterion**), `Newtonsoft.Json` 13.0.3 → 13.0.4.
- **Incompatible packages (2, Resolve Inline)**: `Antlr` 3.4.1.9004 has no .NET Core-compatible version — replace with `Antlr4` 4.6.6 if actually used in source (verify usage before assuming it's a transitive/unused leftover); `Microsoft.AspNet.Web.Optimization` 1.1.3 is incompatible — bundling/minification (`BundleConfig.cs`, `@Scripts.Render`/`@Styles.Render` in views) must be replaced with direct `<script>`/`<link>` tags against `wwwroot` or a modern bundler, per assessment Feature.0001.
- **Deprecated package**: `Microsoft.Identity.Client` 4.21.1 is flagged deprecated — confirm whether it's actually used (no auth mechanism was detected in `Web.config`/code) and remove if unused, or upgrade if in active use.
- **Global.asax.cs**: `Application_Start` wires `AreaRegistration`, `FilterConfig`, `RouteConfig`, `BundleConfig`, and an EF Core `DbInitializer.Initialize()` call — migrate each to `Program.cs` equivalents per assessment Feature.1000 (areas become automatic, routes become `MapControllerRoute`, filters become MVC options, DB init becomes a startup block using DI-resolved `DbContext`).
- **System.Messaging (MSMQ) — not flagged by the assessment tool but will not compile on net10.0**: `Services/NotificationService.cs` uses `System.Messaging.MessageQueue` directly (Windows-only GAC assembly) to send/receive JSON notifications from `NotificationsController`. This has no assessment signal because the rule engine only tracks NuGet packages/bindings, not framework assembly references — the executor must independently replace `System.Messaging` with the cross-platform-compilable `MSMQ.Messaging` (or `Experimental.System.Messaging`) NuGet package (consult the `migrating-to-msmq-messaging` skill), update `Web.config`'s `NotificationQueuePath` appSetting into `appsettings.json`, and note as a runtime risk that MSMQ itself only functions on Windows with MSMQ installed — this CI/build environment cannot exercise it at runtime, only at compile time.
- **JSON casing risk**: `NotificationsController.GetNotifications()`/`MarkAsRead()` return `JsonResult`/`Json(...)` consumed by this app's own front-end JavaScript (not an external/third-party consumer). Classic MVC `Json()` defaults to PascalCase property names; ASP.NET Core's default `System.Text.Json` serializer defaults to camelCase. Since both the controller and its only consumer (same app's JS) are migrated together in this task, verify/align casing between the new controller output and the JS that reads it — update the JS if needed rather than fighting the serializer.
- **Binding redirects**: 12 `dependentAssembly` entries — remove entirely (the plan's Assembly Binding Redirects option = Remove; `Web.config` and the whole binding-redirect mechanism disappear with SDK-style + modern TFM).
- **Nullable Reference Types**: enable (`<Nullable>enable</Nullable>`) per the confirmed option — small, low-complexity codebase. Address resulting warnings as part of this task (do not suppress).
- **Connection string**: `Web.config` has a single LocalDB connection string (`DefaultConnection`) — migrate to `appsettings.json`, no Azure/managed DB involved per this task's scope.
- **No Forms/Windows/OWIN authentication detected** — no authentication migration satellite is expected to be needed; confirm during baseline capture and skip that phase if truly absent.
- **No existing test project** in the solution — `generateNewUnitTests=false` is the user's explicit preference; do not create one. The "tests pass" success criterion is vacuously satisfied (nothing to run) unless later work adds a test project.

Research starting points: `Global.asax.cs` (`Application_Start` wiring), `App_Start/` (`RouteConfig.cs`, `FilterConfig.cs`, `BundleConfig.cs` if present), `Web.config` (`appSettings`, `connectionStrings`, `system.web`, `runtime/assemblyBinding`), all 7 controllers under `Controllers/` (triage by complexity — `BaseController.cs` first since others likely derive from it), `Views/` for `@Scripts.Render`/`@Styles.Render`/`@helper` usage, `Services/NotificationService.cs` and `Services/LoggingService.cs` (the latter is currently empty), `Models/` and `Data/` for the EF Core `DbContext` and `DbInitializer`.

**Done when**: `ContosoUniversity.csproj` targets `net10.0` and uses `Microsoft.NET.Sdk.Web`; the application is a standard ASP.NET Core MVC app (`Program.cs` minimal hosting, no `System.Web` references remain — confirmed via `dotnet list package`/build output); all 7 controllers, views, routing, DI, configuration, and the notification JSON endpoints work equivalently to the baseline; `Microsoft.Data.SqlClient` is upgraded to a non-vulnerable version and a package vulnerability check (`dotnet list package --vulnerable`) shows no remaining known vulnerabilities; the whole solution builds with 0 errors and 0 warnings; any existing test suite passes (none exists today); static assets load without `@Scripts.Render`/`@Styles.Render` remaining.

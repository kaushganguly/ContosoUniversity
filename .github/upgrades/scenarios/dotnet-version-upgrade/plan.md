# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Selected Strategy
**All-At-Once** — The single project in the solution is upgraded in one atomic operation.
**Rationale**: 1 project total, single-project solution — no dependency graph to manage. Per the
.NET Framework strategy-override rule, a single-project solution always uses All-at-Once.

## Confirmed Upgrade Options (summary)
See `scenario-instructions.md` → `## Upgrade Options` for the full table. Key choices:
- Project Approach (web): **In-place rewrite** (not side-by-side) — small project, single app, no
  continuous-deployment requirement stated.
- System.Web Adapters: **Direct Migration** — no compatibility shim layer; rewrite directly against
  ASP.NET Core APIs.
- Windows Native APIs (MSMQ/`System.Messaging`): **No Compatibility Pack** — replace with a
  cross-platform in-process notification queue (`System.Threading.Channels`), isolated as its own
  subtask per the `system-messaging-replacement` breakdown hint.
- Package Management: CPM not applicable (single project).
- Entity Framework: not applicable — already on EF Core 3.1.32 (bump to a net10.0-compatible EF Core
  version as part of the package upgrade).
- Nullable Reference Types: **Leave Disabled** — out of scope for this task.
- Test Coverage: **Skip** — `generateNewUnitTests=false` per task success criteria.

## Project List
- `ContosoUniversity.csproj` (single project) — ASP.NET MVC 5 / System.Web web application →
  ASP.NET Core MVC on `net10.0`. Old-style csproj + `packages.config` → SDK-style + `PackageReference`.

## Tasks

### Task 01 — Prerequisites, SDK-style conversion, and full framework migration to ASP.NET Core (net10.0)
Single project, single task per the All-at-Once adaptation rule for 1-2 project solutions (merges
prerequisites + SDK-style conversion + TFM/API upgrade into one task).

Scope:
- Verify .NET 10 SDK availability (already confirmed compatible).
- Convert `ContosoUniversity.csproj` from legacy (`ToolsVersion`, `packages.config`) to SDK-style
  (`Microsoft.NET.Sdk.Web`), targeting `net10.0`.
- Migrate `packages.config` → `PackageReference`; drop packages made obsolete by the ASP.NET Core
  move (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
  `Microsoft.AspNet.Web.Optimization`, `Microsoft.Web.Infrastructure`,
  `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Antlr`, `WebGrease`); bump
  `Microsoft.EntityFrameworkCore*` and `Microsoft.Data.SqlClient` to net10.0-compatible versions;
  keep `Newtonsoft.Json` only if still needed after reviewing usage.
- Replace `Global.asax`/`Global.asax.cs` + `App_Start/*` with `Program.cs` minimal hosting model
  (routing, filters, DB initialization, static files, MVC services).
- Migrate all 6 controllers (`Home`, `Courses`, `Departments`, `Instructors`, `Students`,
  `Notifications`, plus shared `BaseController`) from `System.Web.Mvc` to
  `Microsoft.AspNetCore.Mvc` — one controller per subtask per the
  `web-controller-migration-units` breakdown hint (6 controllers > 5 → MUST).
- Migrate all Razor views under `Views/*` to ASP.NET Core Razor view conventions.
- Replace `System.Web.Optimization` bundling (`BundleConfig.cs`) with a `wwwroot`-based static
  asset layout and direct `<script>`/`<link>` references (or lightweight bundling) — isolated
  subtask per `web-bundling-and-static-assets` hint.
- Replace `Services/NotificationService.cs` MSMQ (`System.Messaging`) implementation with a
  cross-platform in-process queue (`System.Threading.Channels`) — isolated subtask per the
  `system-messaging-replacement` hint (MUST).
- Migrate `Web.config` connection string and app settings to `appsettings.json` + `IConfiguration`
  (trivial/auto-migrate case).
- Remove obsolete assembly binding redirects (no longer needed under modern .NET).
- Fix all resulting API-compatibility/build issues across Models/Data/Services.

Done when: project is SDK-style, targets `net10.0`, uses `PackageReference` exclusively, and the
project builds with the new ASP.NET Core MVC hosting model with 0 errors.

### Task 02 — Final validation
- Full solution build (0 errors, 0 warnings in the modified project).
- Run the test suite (none exist currently — vacuously passes; do not author new tests per
  `generateNewUnitTests=false`).
- Document deferred recommendations in the final summary:
  - Central Package Management can be added now that the project is SDK-style and single-TFM
    (not done now — single-project solution, overhead not justified per Package Management option).
  - Nullable reference types were intentionally left disabled; consider enabling as a follow-up.
  - MSMQ was replaced with an in-process channel-based queue; if durable/cross-process delivery is
    required in production, evaluate a real broker (Azure Storage/Service Bus Queue, RabbitMQ).

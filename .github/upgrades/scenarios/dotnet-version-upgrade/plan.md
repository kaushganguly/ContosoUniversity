# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project; no dependency graph to tier |
| Project Approach | In-place rewrite | ≤10 controllers, ~1,900 LOC, low complexity, no CI-green/continuous-deployment constraint |
| Test Coverage | Skip | User set `generateNewUnitTests=false` |

### Selected Strategy
**All-At-Once** — The single project (`ContosoUniversity.csproj`) is converted from
legacy .NET Framework 4.8 / ASP.NET MVC 5 straight to SDK-style `net10.0` /
ASP.NET Core MVC in one pass.
**Rationale**: 1 project, no dependency graph to tier — Bottom-Up/Top-Down add
overhead with no benefit here.

## Projects

| Project | Current | Target | Type |
|---|---|---|---|
| ContosoUniversity.csproj | net48, non-SDK-style, ASP.NET MVC 5 | net10.0, SDK-style (`Microsoft.NET.Sdk.Web`), ASP.NET Core MVC | Web application (in-place rewrite) |

## Tasks

### 001-upgrade-dotnet-to-net10: Upgrade ContosoUniversity to .NET 10.0 (SDK-style + ASP.NET Core MVC)

Convert `ContosoUniversity.csproj` from the legacy non-SDK-style .NET Framework 4.8
ASP.NET MVC 5 project to an SDK-style `Microsoft.NET.Sdk.Web` project targeting
`net10.0`, running on ASP.NET Core MVC. This is a single in-place rewrite covering:
project file conversion, hosting model (`Program.cs` minimal hosting replacing
`Global.asax`/`App_Start`), `Web.config` → `appsettings.json` configuration
migration, controller/view/model-binding API updates (`System.Web.Mvc` →
`Microsoft.AspNetCore.Mvc`), static asset relocation to `wwwroot`, package
modernization (EF Core 3.1.32 → EF Core 10.x, `Microsoft.Data.SqlClient` 2.1.4 →
6.x, removal of legacy ASP.NET packages), and replacing `System.Messaging` (MSMQ)
with the `MSMQ.Messaging` NuGet package (`#skill:migrating-to-msmq-messaging`)
for the notification queue in `Services/NotificationService.cs`. No test projects
exist in the repository and `generateNewUnitTests=false`, so no test-generation
work is included — validation is via a clean solution build.

Relevant skills: `#skill:converting-to-sdk-style`, `#skill:migrating-aspnet-framework-to-core`,
`#skill:migrating-mvc-routing`, `#skill:migrating-mvc-model-binding`,
`#skill:migrating-mvc-validation`, `#skill:migrating-mvc-http-pipeline`,
`#skill:migrating-to-msmq-messaging`, `#skill:building-projects`,
`#skill:modernizing-csharp-version`.

**Done when**: `ContosoUniversity.csproj` is SDK-style targeting `net10.0`;
`packages.config` is removed; the project builds with `dotnet build` with 0
errors and 0 warnings; the app starts via the ASP.NET Core minimal hosting
model (`Program.cs`); all 7 controllers and 25 views compile against
`Microsoft.AspNetCore.Mvc`; `Web.config` settings are represented in
`appsettings.json`; EF Core and `Microsoft.Data.SqlClient` are upgraded to
current supported versions; `System.Messaging` is fully replaced by
`MSMQ.Messaging`.

## Final Validation

- Solution builds cleanly (`dotnet build`) with 0 errors, 0 warnings.
- No remaining references to `System.Web`, `System.Web.Mvc`, `System.Messaging`,
  `ConfigurationManager`, or `packages.config`.
- `securityComplianceCheck`: no outdated/vulnerable package versions remain
  (EF Core 3.1.x and Microsoft.Data.SqlClient 2.1.x removed).

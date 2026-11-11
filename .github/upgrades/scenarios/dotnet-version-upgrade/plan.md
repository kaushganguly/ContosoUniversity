# Upgrade Plan — ContosoUniversity: .NET Framework 4.8 → .NET 10.0

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Single project solution — no dependency graph to manage. |
| Project Approach | In-place rewrite | 1 web project, 7 controllers, Low difficulty assessment — small enough for a direct one-pass rewrite. |
| Unsupported Packages | Resolve Inline | Only 1 package without a known replacement (Microsoft.AspNet.Web.Optimization) — small enough to research inline. |
| System.Web Adapters | Direct Migration to ASP.NET Core APIs | Small project, in-place approach confirmed, low `HttpContext.Current` usage. |
| Windows Native APIs | Windows Compatibility Pack | `System.Messaging` (MSMQ) used in `Services/NotificationService.cs`; app is already Windows/MSMQ-dependent with no stated cross-platform requirement. |
| Assembly Binding Redirects | Remove Binding Redirects | SDK-style conversion auto-manages assembly resolution; 6 mandatory redirect conflicts already exist against outdated manual redirects. |
| Nullable Reference Types | Leave Disabled | No explicit team request to enable; kept out of scope to reduce the size of this migration. |
| Entity Framework | N/A | Already on EF Core 3.1.32 (not EF6) — upgraded to EF Core 10 as part of package modernization, not a separate EF6→Core migration. |
| Test Coverage | Skip | Per task success criteria: `generateNewUnitTests=false`. |

### Selected Strategy
**All-At-Once** — Single project upgraded in one atomic pass.
**Rationale**: 1 project total, .NET Framework detected (net48, non-SDK-style) → All-at-Once per strategy default logic for single-project Framework solutions.

## Project List

- **ContosoUniversity.csproj** — ASP.NET MVC 5 web application (System.Web), non-SDK-style, `packages.config`, targets `net48` → `net10.0`. 45 NuGet packages (24 need upgrade, 2 incompatible/replaceable, 1 with a known security vulnerability — `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1), 56 code files / 3392 LOC, 12 binding-redirect issues (6 mandatory conflicts), uses EF Core 3.1.32, ASP.NET MVC 5/Razor/Web Optimization (bundling), `System.Messaging` (MSMQ) for notifications.

## Tasks

### 01-prerequisites: Verify toolchain and environment readiness

Confirm the .NET 10 SDK is installed and usable for this upgrade, and that no `global.json` pins an incompatible SDK version. ContosoUniversity.csproj is a non-SDK-style ASP.NET MVC 5 web application project (`ToolsVersion="15.0"`, `packages.config`), so this step also confirms the toolchain can evaluate/build it going into the SDK-style conversion task.

**Done when**: `.NET 10 SDK` confirmed installed and compatible; no blocking `global.json` mismatch; environment ready for SDK-style conversion.

### 02-sdk-style-conversion: Convert ContosoUniversity.csproj to SDK-style format

Convert `ContosoUniversity.csproj` from the legacy (`ToolsVersion`-based, non-SDK-style) project format to SDK-style, on its **current** target framework (`net48`) — this is a structural change only, not a TFM bump. This includes migrating `packages.config` to `PackageReference` as part of the conversion. The project currently references 45 packages via `packages.config`, including several that are now provided implicitly by the SDK/framework reference (e.g. `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `Microsoft.Web.Infrastructure`, `System.Buffers`, `System.Memory`) — these should be dropped where the conversion tooling identifies them as redundant. Binding redirects in `Web.config` (12 issues, 6 mandatory conflicts against auto-generated versions) should be removed per the confirmed Assembly Binding Redirects option, since SDK-style projects auto-manage assembly binding.

**Done when**: `ContosoUniversity.csproj` is SDK-style, still targets `net48`, uses `PackageReference` (no `packages.config`), conflicting manual binding redirects removed, and the project still builds on `net48`.

### 03-framework-to-core-migration: Upgrade to net10.0 and migrate ASP.NET MVC 5 to ASP.NET Core MVC

Upgrade `ContosoUniversity.csproj` target framework from `net48` to `net10.0` and migrate the ASP.NET MVC 5 (`System.Web`) web application in-place to ASP.NET Core MVC, per the confirmed **Direct Migration to ASP.NET Core APIs** option (no System.Web Adapters shim layer). This is a full-stack migration covering: project file/host (`Program.cs`/minimal hosting replacing `Global.asax.cs` and `App_Start/*`), configuration (`Web.config` `appSettings`/`connectionStrings` → `appsettings.json` + `IConfiguration`/`IOptions`; note: config is simple, no custom sections or environment transforms), dependency injection (the app already partially uses `Microsoft.Extensions.DependencyInjection` in `Global.asax.cs` for EF Core — extend this to the ASP.NET Core built-in DI container), 7 MVC controllers (`BaseController`, `CoursesController`, `DepartmentsController`, `HomeController`, `InstructorsController`, `NotificationsController`, `StudentsController`), 27 Razor views (including `_Layout.cshtml`, client validation via jQuery/jQuery.Validation/jQuery.Unobtrusive.Validation), routing (`App_Start/RouteConfig.cs`, `AreaRegistration`), filters (`App_Start/FilterConfig.cs`), and bundling (`App_Start/BundleConfig.cs`, `System.Web.Optimization`/`Microsoft.AspNet.Web.Optimization` — flagged by the assessment as not supported in .NET Core; replace with direct `<script>`/`<link>` tags or a modern bundler per Feature.0001 / the confirmed Resolve Inline option).

Also upgrade all NuGet packages for the new TFM: EF Core 3.1.32 → 10.0.15 (all `Microsoft.EntityFrameworkCore.*` packages), `Microsoft.Extensions.*` 3.1.32 → 10.0.15, `Microsoft.Data.SqlClient` 2.1.4 → 7.1.1 (addresses a known security vulnerability flagged by the assessment), `Newtonsoft.Json` 13.0.3 → 13.0.4, `System.Runtime.CompilerServices.Unsafe` → 6.1.2, `Antlr` 3.4.1.9004 → replace with `Antlr4` 4.6.6 (used by Razor view parsing infrastructure — confirm actual runtime usage before replacing), and drop packages superseded by framework references. `Microsoft.Identity.Client` 4.21.1 is flagged deprecated — confirm it is still actually used before deciding whether to upgrade or remove it. Add `Microsoft.Windows.Compatibility` per the confirmed Windows Native APIs option so `System.Messaging` (MSMQ) keeps working in `Services/NotificationService.cs` — this ties the app to Windows; note this explicitly as a residual Windows dependency since .NET itself does not ship MSMQ support.

Load the `migrating-aspnet-framework-to-core` skill (In-Place mode) before starting, plus its just-in-time satellites as phases are reached: `migrating-mvc-configuration` (config migration), `migrating-mvc-http-pipeline` / `migrating-global-asax` (Global.asax → middleware), `migrating-mvc-controllers` (controller conversion), `migrating-mvc-routing` (routing), `migrating-mvc-razor-views` (views/bundling), `migrating-mvc-model-binding` (if custom binders surface), `migrating-mvc-validation` (data annotations / client validation), and `modernizing-csharp-version` if the C# language version increases as part of the TFM bump. Check whether `Microsoft.Identity.Client` or any auth signal (Forms auth, OWIN) is actually wired up — none was found in `Web.config` or `Global.asax.cs` during planning, but confirm during execution before skipping `migrating-mvc-authentication`.

**Done when**: Project targets `net10.0`; all NuGet packages upgraded to .NET 10–compatible versions including the `Microsoft.Data.SqlClient` security fix; ASP.NET MVC 5 fully replaced by ASP.NET Core MVC (minimal hosting, `IConfiguration`/`IOptions`-based config, ASP.NET Core DI, ASP.NET Core routing/controllers/views, bundling replaced); `Microsoft.Windows.Compatibility` added for MSMQ; the whole solution builds with 0 errors and 0 warnings; the application starts and serves its existing routes; any pre-existing automated tests pass (no new test baseline generated per `generateNewUnitTests=false`).

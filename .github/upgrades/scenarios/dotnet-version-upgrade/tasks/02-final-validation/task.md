# 02-final-validation: 02-final-validation

Execute task 02-final-validation.

## Research / scope confirmed against repo

- Solution contains exactly **one** project (`ContosoUniversity.csproj`) — confirmed via
  `grep -c "Project(" ContosoUniversity.sln` → `1`. No test projects exist anywhere in the repo
  (confirmed earlier in 01.11 via `find . -iname "*.Tests.csproj" -o -iname "*Test*.csproj"` → no
  results). Per the task's success criteria, `generateNewUnitTests=false`, so `passUnitTests=true`
  is satisfied vacuously (no tests exist to fail).
- Full clean build (`rm -rf obj bin && dotnet build`) → **0 errors, 0 warnings**. Re-verified here
  as the final gate (building-projects skill: `dotnet build` is the correct tool — plain SDK-style
  net10.0 web project, no `.resx` binary resources, no WPF/WinForms/XAML, no multi-targeting with
  legacy TFMs, no COM/VSIX/T4 — none of the `msbuild.exe` escalation triggers apply).
- `dotnet list package --vulnerable --include-transitive` → "has no vulnerable packages given the
  current sources." Confirms `securityComplianceCheck=true` (the NU1902/NU1903 advisory against the
  transitive `System.Security.Cryptography.Pkcs` 9.0.18 found in 01.11 was resolved by pinning to
  10.0.13).
- Smoke-test outcome (from 01.11): process initializes the full ASP.NET Core hosting/DI/middleware
  pipeline successfully and fails only at the live SQL Server/LocalDB connection attempt in
  `DbInitializer.Initialize()` — an inherited, pre-existing environment constraint (confirmed
  identical in original `Global.asax.cs`), not a migration regression. No SQL Server is available in
  this sandbox to go further than that.

## Deferred recommendations (not in scope for this migration, documented for follow-up)
- **Central Package Management (CPM)**: not adopted — single-project solution, so `Directory.Packages.props`
  would add process overhead without benefit here. Revisit if/when more projects are added.
- **Nullable reference types**: left `disabled` (matches original codebase's implicit non-nullable
  style) to avoid a large, risky mechanical pass of `?`/`!` annotations across every model/view/controller
  as part of this migration. Recommended as a future, isolated hardening task.
- **MSMQ → Channels**: `System.Threading.Channels`-based `ChannelNotificationService` is in-process only
  (not distributed/durable like MSMQ). Acceptable for this app's single-instance deployment model today;
  if scaled out to multiple instances, would need a distributed queue (e.g., Azure Storage Queues,
  Service Bus) instead.
- **LocalDB/SQL Server requirement**: the app requires a reachable SQL Server (LocalDB for dev, full SQL
  Server/Azure SQL for prod) at startup — this was true before and remains true after the migration.
  Recommend making `DbInitializer.Initialize()` resilient (try/catch + retry/backoff) as a follow-up
  hardening task, since now EF Core migrations are the more idiomatic replacement for `EnsureCreated()`
  in a production-grade ASP.NET Core app — out of scope here as it changes runtime behavior beyond pure
  migration parity.

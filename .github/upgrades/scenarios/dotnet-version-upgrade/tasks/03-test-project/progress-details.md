# Progress — 03-test-project

**Status:** Completed (executed manually; `start_task`/`complete_task` tooling unavailable — see scenario-instructions.md "Known Environment Limitation").

## What changed
- Scaffolded a new xUnit test project `ContosoUniversity.Tests` (`net10.0`) via
  `dotnet new xunit`, added a project reference to `ContosoUniversity.csproj`, and added it to
  `ContosoUniversity.sln` (`dotnet sln add`).
- Added `Microsoft.EntityFrameworkCore.InMemory` (10.0.14) so tests can exercise `SchoolContext`
  and the controllers without a live SQL Server/LocalDB connection (LocalDB is Windows-only and
  is not available in this Linux execution environment — confirmed via a manual smoke-run of the
  app, which fails with `PlatformNotSupportedException: LocalDB is not supported on this
  platform` when actually opening a connection; this is a pre-existing environment constraint of
  the original app, not a migration regression, since the legacy app also required Windows +
  LocalDB/SQL Server to run).
- Added `<Compile Remove="ContosoUniversity.Tests\**" />` (and matching `Content`/`None` removes)
  to `ContosoUniversity.csproj` because the test project's `.cs` files live in a subdirectory of
  the main web project's folder and were otherwise being picked up by both projects' default
  SDK globs simultaneously, causing duplicate-type build errors.
- Test coverage added:
  - `Services/NotificationServiceTests.cs` (4 tests) — FIFO send/receive behavior, empty-queue
    null result, message content generation, `MarkAsRead` no-op safety, for the new
    Channel-based `NotificationService`.
  - `Data/DbInitializerTests.cs` (3 tests) — seeding populates all expected entity sets,
    idempotency on repeated `Initialize` calls, relational data (department administrator
    assignment) is wired correctly. Uses `Microsoft.EntityFrameworkCore.InMemory`.
  - `Controllers/StudentsControllerTests.cs` (6 tests) — Index pagination/model shape,
    Details BadRequest/NotFound branches, Create (valid + invalid date → ModelState error path),
    Delete + notification side-effect — covering the DI-refactored `BaseController` wiring and
    the corrected `SingleOrDefault` null-check path.
  - `Controllers/DepartmentsControllerTests.cs` (3 tests) — Index, Create + notification,
    Details NotFound.
- Total: 16 tests, all passing (see task 04 for the full run output).

## Why this task was needed
No test project existed in the original solution (confirmed during assessment — `ContosoUniversity.sln`
had exactly one project). The task's success criteria requires `passUnitTests=true`, so a new
test project was created per the "Skip AI Test Coverage baseline, but still add a basic test
project" decision recorded in scenario-instructions.md.

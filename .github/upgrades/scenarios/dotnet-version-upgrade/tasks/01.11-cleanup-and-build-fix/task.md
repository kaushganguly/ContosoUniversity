# 01.11-cleanup-and-build-fix: Final cleanup, remove legacy files, full bounded build-and-fix pass

## Objective
Complete the migration: remove all remaining legacy artifacts, do a single bounded build-and-fix pass across the whole project (per All-at-Once execution guidelines — one pass, not an open-ended retry loop), and verify against the baseline inventory captured in the parent task.md.

## Scope
- Grep for remaining `System.Web` references anywhere in the project (`grep -rn "System.Web" --include=*.cs .`) — there should be none; fix any stragglers.
- Delete `packages.config` if still present, `Global.asax`, `Global.asax.cs` if not already removed, `App_Start/` folder entirely, `Views/Web.config`, root `Web.config` if not already removed, `Data/SchoolContextFactory.cs` if not already removed.
- Restore NuGet packages (`dotnet restore`).
- Build the full project (`dotnet build`) and fix all remaining compilation errors in a single bounded pass.
- Fix all build warnings in the project (per workflow rule: never ship new warnings, and clean up existing ones encountered in files touched).
- Verify: project builds with 0 errors; `dotnet run` starts and the default route (`/`) responds (smoke check, e.g. via curl against the Kestrel URL) — this is the in-place-mode equivalent of the scaffold 'green field confirmed' gate, performed once at the end since this is a single atomic in-place task rather than side-by-side.
- Confirm no `// STUB:` markers were introduced (none expected — no unsupported-package stubbing was planned).
- Record final `## Wire Compatibility` note (reaffirm NOT APPLICABLE) and a summary of all file moves/deletions in progress-details.md for the parent task.

## Depends on
All prior subtasks (01.01-01.10).

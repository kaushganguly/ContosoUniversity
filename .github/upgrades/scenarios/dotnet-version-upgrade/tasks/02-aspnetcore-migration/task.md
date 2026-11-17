# Task: 02-aspnetcore-migration

See `progress-details.md` in this folder for the full record of what changed.

This task.md was created manually (not via `start_task`) because the `start_task`/
`complete_task` MCP tool chain failed with a persistent backend error for this session:
`"plan.md exists but could not be parsed into tasks... restore its internal LLM client"`.
Confirmed at the end of the session (after completing all actual migration work) that
`scenario.json` in this scenario folder never had any task-tracking state written to it at
all — i.e. the plan was genuinely never ingested by the backend, not a transient issue.
Work was tracked manually in these `tasks/{id}/` folders instead, per `execution.md`'s
guidance not to block indefinitely or reformat `plan.md` in response to this specific error.

## Objective
Upgrade ContosoUniversity from ASP.NET MVC 5 (.NET Framework 4.8) to ASP.NET Core MVC on
.NET 10.0: controllers, views, data access, configuration, static assets, and the MSMQ-based
notification service.

## Outcome
Complete — see `progress-details.md`. Build is clean (0 errors, 0 warnings) at `net10.0`.

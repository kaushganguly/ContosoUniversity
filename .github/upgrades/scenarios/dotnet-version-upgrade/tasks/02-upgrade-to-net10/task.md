# Task 02-upgrade-to-net10

> Note: see `tasks/01-sdk-style-conversion/task.md` for why this file was
> authored directly instead of via `start_task` (Upgrade MCP plan-parser
> backend failure, retried repeatedly with no recovery).

**Upgrade ContosoUniversity to .NET 10.0, including migration from ASP.NET
Framework MVC (System.Web) to ASP.NET Core MVC**

See `plan.md` task `02-upgrade-to-net10` for full scope. Key research starting
points / relevant skills to load before coding:
- `migrating-global-asax` — Global.asax.cs → Program.cs
- `migrating-mvc-routing` — RouteConfig.cs → endpoint routing
- `migrating-mvc-filters` — FilterConfig.cs → ASP.NET Core filters
- `migrating-mvc-model-binding` — controller action parameter binding differences
- `modifying-project-properties` — TargetFramework / project property changes

**Done when**: see plan.md Done-when criteria for `02-upgrade-to-net10`.

# Task 01-prerequisites: Verify toolchain and establish baseline

## Research

- No `global.json` anywhere in the repo — no SDK pin to worry about.
- `.NET 10.0` SDK is installed: `10.0.402` (also 10.0.112/204/303/401 present). Default
  `dotnet --version` resolves to `10.0.402`. Good to go for `net10.0` target.
- Solution has exactly one project: `ContosoUniversity.csproj`. No test projects.

## Baseline (acceptance oracle for task 04)

### Routes (`App_Start/RouteConfig.cs`)
- Ignore: `{resource}.axd/{*pathInfo}`
- Default: `{controller}/{action}/{id}` → `Home/Index` (id optional)

### Controllers / actions
- `HomeController`: Index, About, Contact, Error, Unauthorized
- `StudentsController`: Index (sort/filter/paginate), Details, Create (GET/POST), Edit (GET/POST), Delete (GET/POST)
- `CoursesController`: Index, Details, Create (GET/POST, file upload), Edit (GET/POST, file upload), Delete (GET/POST)
- `DepartmentsController`: Index, Details, Create (GET/POST), Edit (GET/POST, concurrency handling via RowVersion), Delete (GET/POST)
- `InstructorsController`: Index (master/detail via id/courseID query), Details, Create (GET/POST), Edit (GET/POST via TryUpdateModel), Delete (GET/POST)
- `NotificationsController`: GetNotifications (JSON, GET), MarkAsRead (JSON, POST), Index (view)

### Configuration (`Web.config`)
- `connectionStrings/DefaultConnection` = `Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True`
- `appSettings/NotificationQueuePath` = `.\Private$\ContosoUniversityNotifications`
- No custom config sections, no auth config, no HttpModules/HttpHandlers beyond framework defaults.

### Bundles (`App_Start/BundleConfig.cs`)
- `~/bundles/jquery` → jquery-{version}.js
- `~/bundles/jqueryval` → jquery.validate*
- `~/bundles/modernizr` → modernizr-*
- `~/bundles/bootstrap` → bootstrap.js, respond.js
- `~/Content/css` → bootstrap.css, site.css

### Feature inventory (for satellite loading during task 03)
- No auth, no OWIN, no third-party DI, no custom HttpModules/Handlers.
- `System.Messaging` (MSMQ) in `Services/NotificationService.cs` → needs `migrating-to-msmq-messaging`.
- `RouteConfig.cs` conventional routing → needs `migrating-mvc-routing` reference for the `Program.cs` conversion (simple case, single conventional route).
- File upload via `HttpPostedFileBase`/`Server.MapPath` in `CoursesController`.
- `TryUpdateModel(model, prefix, string[] properties)` in `InstructorsController.Edit`.
- `TempData["ErrorMessage"]` — one usage in `StudentsController.DeleteConfirmed`.
- `@Scripts.Render`/`@Styles.Render` in `_Layout.cshtml` + 6 Create/Edit views.

## Outcome

Baseline captured above. No SDK/toolchain blockers. Proceeding to task 02.

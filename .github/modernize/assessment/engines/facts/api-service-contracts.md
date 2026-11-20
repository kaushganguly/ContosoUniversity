# API & Service Communication Contracts

The application exposes MVC routes for university administration and a small JSON notification interface. Requests are handled synchronously in one web application; notification delivery also uses an MSMQ queue.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | IIS Express ports 58801 and 44300 | API Layer | Server-rendered student, course, instructor, department, and notification workflows |

## API Endpoints Inventory

All paths use the conventional `/{controller}/{action}/{id}` route and are not versioned. MVC view actions are grouped for brevity.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| HomeController | GET | `/Home/Index`, `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | None | Razor view |
| HomeController | GET | `/Home/About` | Optional filters are not accepted | Razor view with enrollment-date statistics |
| StudentsController | GET | `/Students/Index` | Query: sort, search, page | Razor view with paginated students |
| StudentsController | GET | `/Students/Details/{id}`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Path: student id | Razor view or HTTP 400/404 |
| StudentsController | GET | `/Students/Create` | None | Razor form |
| StudentsController | POST | `/Students/Create`, `/Students/Edit` | Student form; anti-forgery token | Redirect or validation view |
| StudentsController | POST | `/Students/Delete/{id}` | Path: student id; anti-forgery token | Redirect |
| CoursesController | GET | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Optional path: course id | Razor view |
| CoursesController | POST | `/Courses/Create`, `/Courses/Edit` | Course form and optional image | Redirect or validation view |
| CoursesController | POST | `/Courses/Delete/{id}` | Path: course id; anti-forgery token | Redirect |
| InstructorsController | GET | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Optional instructor and course ids | Razor view |
| InstructorsController | POST | `/Instructors/Create`, `/Instructors/Edit` | Instructor form and selected course ids | Redirect or validation view |
| InstructorsController | POST | `/Instructors/Delete/{id}` | Path: instructor id; anti-forgery token | Redirect |
| DepartmentsController | GET | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Optional path: department id | Razor view |
| DepartmentsController | POST | `/Departments/Create`, `/Departments/Edit` | Department form; edit includes row version | Redirect or validation view |
| DepartmentsController | POST | `/Departments/Delete/{id}` | Path: department id; anti-forgery token | Redirect |
| NotificationsController | GET | `/Notifications/GetNotifications` | None | JSON with up to 10 queued notifications |
| NotificationsController | POST | `/Notifications/MarkAsRead` | Query/form: notification id | JSON success status |
| NotificationsController | GET | `/Notifications/Index` | None | Razor notification dashboard |

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None detected | None detected |

No health check, Swagger/OpenAPI, metrics, or management endpoint was identified.

## DTOs & Contracts

No dedicated request/response DTO layer is present. MVC actions bind domain entities such as `Student`, `Course`, and `Department`; `InstructorIndexData` and `EnrollmentDateGroup` are view models. `NotificationsController` returns anonymous JSON response objects containing a success flag and notification data. No immutable DTO records, OpenAPI specification, protobuf schema, or GraphQL schema were found. MVC JSON results serialize the notification response, while notification queue messages use Newtonsoft.Json.

## Communication Patterns

- Browser-to-application requests use synchronous HTTP and conventional MVC routing. Controllers call EF Core directly through the shared `SchoolContext`; SQL operations use the configured SQL Server provider.
- Entity changes enqueue messages in MSMQ. The notification endpoint consumes messages with a one-second receive timeout and stops after ten; no retry, circuit breaker, or dead-letter policy is implemented in application code.
- Service discovery, API gateway aggregation, and client-side load balancing are not present.
- IIS Express is configured for Windows authentication with anonymous authentication disabled in the development project settings. The application has no global authorization filter and no transport-security policy is defined in `Web.config`; deployment configuration must enforce the intended access and TLS controls.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1 | None | None | None | None | None |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Browser
    participant MVC as "MVC Controller"
    participant EF as "SchoolContext"
    participant DB as "SQL Server"
    participant Queue as "MSMQ Queue"
    Browser->>MVC: Submit student create form
    MVC->>MVC: Validate model and enrollment date
    MVC->>EF: Add student and save
    EF->>DB: Insert student
    DB-->>EF: Save completed
    EF-->>MVC: Persisted student
    MVC->>Queue: Enqueue notification JSON
    MVC-->>Browser: Redirect to student list
    Browser->>MVC: GET pending notifications
    MVC->>Queue: Receive up to ten messages
    Queue-->>MVC: Notification messages or timeout
    MVC-->>Browser: JSON notification list
```

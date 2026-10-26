# API & Service Communication Contracts

The application exposes MVC page actions and two JSON notification actions; it does not define a separately deployed API service or API versioning scheme. Controller actions communicate directly with the EF Core context, while notification messages are sent to and consumed from MSMQ.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | IIS Express development port 58801; HTTPS URL configured as `https://localhost:44300/` | API Layer / web application | Serves school management pages and notification JSON actions |
| MSMQ private queue | Local machine queue; no network port configured by this application | Infrastructure | Carries entity-change notifications |
| SQL Server LocalDB | LocalDB instance; no port configured by the application | Infrastructure | Persists school and notification entities |

## API Endpoints Inventory

The routes below use the default MVC pattern `/{controller}/{action}/{id?}`. These actions are MVC page routes, except for the two JSON actions on `NotificationsController`.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/Home/Index`, `/Home/About`, `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | Optional query parameters on `About` are not defined | Razor view; `About` includes enrollment statistics |
| ContosoUniversity | GET | `/Students/Index`, `/Students/Details/{id}`, `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Route `id`; `Index` query parameters include sorting, filtering, and page | Razor views |
| ContosoUniversity | POST | `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | `Student` form fields, or `id`; anti-forgery token required | Redirect to student list or re-rendered view with validation errors |
| ContosoUniversity | GET | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Route `id` where applicable | Razor views |
| ContosoUniversity | POST | `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | `Course` form fields and optional image upload, or `id`; anti-forgery token required | Redirect to course list or re-rendered view |
| ContosoUniversity | GET | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Route `id`; index can also accept `courseID` | Razor views |
| ContosoUniversity | POST | `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Instructor form fields, selected course IDs, or `id`; anti-forgery token required | Redirect to instructor list or re-rendered view |
| ContosoUniversity | GET | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Route `id` where applicable | Razor views |
| ContosoUniversity | POST | `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | `Department` form fields or `id`; anti-forgery token required | Redirect to department list or re-rendered view |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON object containing `success`, up to 10 consumed notifications, and `count` |
| ContosoUniversity | POST | `/Notifications/MarkAsRead` | `id` form/query parameter | JSON object containing `success`; the current service method does not persist a read status |
| ContosoUniversity | GET | `/Notifications/Index` | None | Razor notification dashboard |

There is no API versioning. MVC validation failures generally re-render the submitted form; invalid or missing route identifiers may return HTTP 400 or 404. No OpenAPI or GraphQL schema was found.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None detected | No custom metrics or health-check endpoints detected |

## DTOs & Contracts

The application uses MVC-bound domain entities (`Student`, `Course`, `Instructor`, and `Department`) as form request models and Razor view models. `AssignedCourseData`, `InstructorIndexData`, `EnrollmentDateGroup`, and `PaginatedList<T>` support view responses. These classes are mutable; no immutable request/response records or separate gateway DTOs were found. `NotificationsController` returns anonymous JSON objects and serializes queue payloads through Newtonsoft.Json. Entity fields and persistence mappings are documented in `data-architecture.md`.

## Communication Patterns

- **Synchronous:** Browser requests are dispatched by MVC and controller code queries or updates `SchoolContext` directly. There are no HTTP clients, API gateways, service discovery clients, or cross-service calls.
- **Asynchronous:** Controller operations enqueue entity-change messages in MSMQ. The notification JSON action reads and removes queued messages (up to 10 per request); no retry, circuit breaker, or durable database-backed delivery is implemented.
- **Failure behavior:** Notification send/receive failures are caught and written to debug output, leaving the underlying record operation unaffected. Queue reads use a one-second timeout. `MarkAsRead` is currently a no-op.
- **Security posture:** No global authorization filter is registered, and the notification controller has no role checks. Anti-forgery tokens protect the MVC form posts that declare `ValidateAntiForgeryToken`; there is no API authentication or explicit TLS enforcement in application code.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core / SQL Server | None | None | None | None | None |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Browser
    participant MVC as "MVC Routing"
    participant Students as "StudentsController"
    participant Context as "SchoolContext"
    participant SQL as "SQL Server"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ"

    Browser->>MVC: POST /Students/Create with student form
    MVC->>Students: Dispatch Create action
    Students->>Students: Validate model and enrollment date
    alt Form is valid
        Students->>Context: Add student and save
        Context->>SQL: Insert student
        SQL-->>Context: Saved student ID
        Context-->>Students: Save completed
        Students->>Notify: Send entity-change notification
        Notify->>Queue: Enqueue serialized notification
        alt Queue send fails
            Notify-->>Students: Failure logged; do not fail student creation
        else Queue send succeeds
            Queue-->>Notify: Message accepted
        end
        Students-->>MVC: Redirect to student list
    else Form is invalid
        Students-->>MVC: Return form with validation errors
    end
    MVC-->>Browser: HTML response
```

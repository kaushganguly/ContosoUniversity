# API & Service Communication Contracts

The application exposes MVC page actions and two JSON notification actions through the default controller/action route. Requests are handled synchronously in one web application; entity-change notifications are handed to a local MSMQ queue.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | Not specified in repository configuration | API Layer | Serves MVC pages, performs university record operations, and exposes notification JSON actions |

## API Endpoints Inventory

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity - Home | GET | `/`, `/Home/About`, `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | No body | Razor views |
| ContosoUniversity - Students | GET | `/Students/Index`, `/Students/Details/{id}`, `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Query and route parameters; search, sort, and page options on Index | Razor views with student or paginated student models |
| ContosoUniversity - Students | POST | `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Bound `Student` form model; anti-forgery token | Redirect to Index or form view with validation errors |
| ContosoUniversity - Courses | GET | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Optional route ID | Razor views with `Course` models |
| ContosoUniversity - Courses | POST | `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Bound `Course`; optional `teachingMaterialImage` upload; anti-forgery token | Redirect to Index or form view with validation errors |
| ContosoUniversity - Departments | GET | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Optional route ID | Razor views with `Department` models |
| ContosoUniversity - Departments | POST | `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Bound `Department`; anti-forgery token | Redirect to Index or form view with validation/concurrency errors |
| ContosoUniversity - Instructors | GET | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Optional instructor and course IDs | Razor views with instructor/course models |
| ContosoUniversity - Instructors | POST | `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Bound instructor model and optional selected course IDs; anti-forgery token | Redirect to Index or form view |
| ContosoUniversity - Notifications | GET | `/Notifications/GetNotifications`, `/Notifications/Index` | No body | JSON notification list or Razor dashboard |
| ContosoUniversity - Notifications | POST | `/Notifications/MarkAsRead` | Query/form `id` | JSON success status |

The MVC default route is `{controller}/{action}/{id}`; no API versioning scheme or separate Web API route is configured. The notification action comments use `/api/notifications` examples, but the code registers only the MVC default route.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None detected | None detected |

No health-check, Swagger, metrics, or management endpoint was identified.

## DTOs & Contracts

No dedicated request/response DTO layer was found. MVC actions bind mutable EF Core entity classes such as `Student`, `Course`, `Department`, and `Instructor`. `GetNotifications` returns `Notification` objects in its JSON payload. These are mutable classes rather than immutable records. MVC `JsonResult` provides JSON responses, while MSMQ messages are serialized to JSON with Newtonsoft.Json. No OpenAPI, protobuf, GraphQL, or API specification file was identified.

## Communication Patterns

Browser requests use synchronous HTTP calls to MVC controllers, which call application logic and `SchoolContext` directly. EF Core performs database operations against the single configured SQL Server LocalDB. `NotificationService` sends entity-change notifications to MSMQ; the notifications controller retrieves queued messages when requested, rather than a separate worker or downstream service consuming them. No retry, timeout policy beyond the queue receive wait, circuit breaker, service discovery, load balancing, or API gateway was identified. There is no multi-service response aggregation. No authentication, authorization filter, or TLS configuration was identified; the global authorization filter is commented out in `FilterConfig`.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1 | None | None | None | No active cache use | None |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Browser
    participant MVC as "MVC Controller"
    participant Context as "School Context"
    participant SQL as "SQL Server LocalDB"
    participant Notify as "Notification Service"
    participant Queue as "MSMQ Queue"

    Browser->>MVC: Submit student create form
    MVC->>MVC: Check model and enrollment date
    alt Input is valid
        MVC->>Context: Add Student and save changes
        Context->>SQL: Insert student record
        SQL-->>Context: Save completed
        Context-->>MVC: Student ID assigned
        MVC->>Notify: Publish student-created notification
        Notify->>Queue: Send serialized notification
        MVC-->>Browser: Redirect to student list
    else Input is invalid
        MVC-->>Browser: Return form with validation errors
    end
```

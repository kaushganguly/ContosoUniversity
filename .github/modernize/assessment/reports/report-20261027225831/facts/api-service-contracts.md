# API & Service Communication Contracts

The application exposes MVC page actions and two notification JSON actions through one web project. Requests use synchronous HTTP and database operations; entity notifications are sent to an MSMQ queue.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | IIS/IIS Express configured externally | API Layer | Serves MVC pages, CRUD actions, and notification JSON responses |

## API Endpoints Inventory

The application uses the default MVC route pattern `{controller}/{action}/{id}`; no explicit API versioning scheme was identified.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/Home/Index`, `/Home/About`, `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | Optional route/query values | HTML view |
| ContosoUniversity | GET | `/Students/Index`, `/Students/Details/{id}`, `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Query/route parameters | HTML view |
| ContosoUniversity | POST | `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Student form data | Redirect or HTML view; anti-forgery validation on writes |
| ContosoUniversity | GET | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Query/route parameters | HTML view |
| ContosoUniversity | POST | `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Course form data and optional teaching-material upload | Redirect or HTML view; anti-forgery validation on writes |
| ContosoUniversity | GET | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Query/route parameters | HTML view |
| ContosoUniversity | POST | `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Instructor form data and selected courses | Redirect or HTML view; anti-forgery validation on writes |
| ContosoUniversity | GET | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Query/route parameters | HTML view |
| ContosoUniversity | POST | `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Department form data | Redirect or HTML view; anti-forgery validation on writes |
| ContosoUniversity | GET | `/Notifications/Index` | None | HTML view |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON envelope with success, notifications, and count |
| ContosoUniversity | POST | `/Notifications/MarkAsRead` | `id` query/form parameter | JSON success envelope |

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None detected | None detected |

## DTOs & Contracts

The API uses MVC form binding with domain model classes, including `Student`, `Course`, `Instructor`, and `Department`; query and route parameters are bound to primitive values. `Notification` is serialized as JSON for the notification response and queue message. No separate immutable DTOs, OpenAPI/Swagger specification, protobuf schema, or GraphQL schema were identified. Newtonsoft.Json is used for notification message serialization.

## Communication Patterns

- Browser-to-application requests use synchronous HTTP; controller actions directly invoke EF Core through `SchoolContext`.
- Entity changes may trigger a notification through `NotificationService`, which serializes a `Notification` and sends it to MSMQ. The notification controller receives messages from the queue for its JSON response; no explicit retry, circuit breaker, or service discovery configuration was found.
- No API gateway or multi-service aggregation is present.
- No controller-level authentication or authorization attributes were found, and Web.config does not define an API TLS or authentication scheme. Deployment-level IIS settings may provide additional controls.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1.32 | None | None | None detected | None detected | None detected |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Client as "Browser"
    participant MVC as "MVC Controller"
    participant Context as "SchoolContext"
    participant DB as "SQL Server LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ"

    Client->>MVC: POST /Students/Create with Student form
    MVC->>Context: Add Student and save changes
    Context->>DB: Execute SQL insert
    DB-->>Context: Save result
    Context-->>MVC: Persisted Student
    MVC-->>Notify: Send entity notification
    Notify->>Queue: Send serialized Notification
    Queue-->>Notify: Enqueue result
    MVC-->>Client: Redirect to Students/Index

    Client->>MVC: GET /Notifications/GetNotifications
    MVC->>Notify: Receive available notifications
    Notify->>Queue: Receive with one-second timeout
    Queue-->>Notify: Notification message or timeout
    Notify-->>MVC: Notification or null
    MVC-->>Client: JSON response
```

# API & Service Communication Contracts

ContosoUniversity exposes conventional MVC HTML actions and two JSON notification actions through one web application. The solution contains no independently deployed API services or versioned API scheme.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | 44300 for local IIS Express development | API Layer | Serves school administration views and JSON notification actions |

## API Endpoints Inventory

All routes use the conventional `/{controller}/{action}/{id}` route. CRUD rows summarize corresponding GET and POST actions.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/Home/Index`, `/Home/About`, `/Home/Contact` | None | Razor view |
| ContosoUniversity | GET | `/Students/Index` | Query: sort, search, page | Student list view |
| ContosoUniversity | GET | `/Students/Details/{id}`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Route id | Student view |
| ContosoUniversity | GET/POST | `/Students/Create` | POST: Student form | View or redirect |
| ContosoUniversity | POST | `/Students/Edit/{id}` | Student form | View or redirect |
| ContosoUniversity | POST | `/Students/Delete/{id}` | Route id | Redirect |
| ContosoUniversity | GET | `/Courses/Index`, `/Courses/Details/{id}` | Route id for details | Course view |
| ContosoUniversity | GET/POST | `/Courses/Create` | Course form and optional image | View or redirect |
| ContosoUniversity | GET/POST | `/Courses/Edit/{id}` | Course form and optional image | View or redirect |
| ContosoUniversity | GET/POST | `/Courses/Delete/{id}` | Route id | View or redirect |
| ContosoUniversity | GET/POST | `/Instructors/Index`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Instructor form; selected course ids | View or redirect |
| ContosoUniversity | GET | `/Instructors/Details/{id}` | Route id | Instructor view |
| ContosoUniversity | GET/POST | `/Departments/Index`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Department form | View or redirect |
| ContosoUniversity | GET | `/Departments/Details/{id}` | Route id | Department view |
| ContosoUniversity | GET | `/Notifications/Index` | None | Notification dashboard view |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON: success, notifications, count |
| ContosoUniversity | POST | `/Notifications/MarkAsRead?id={id}` | Query id | JSON: success |

The POST create, edit, and delete actions use anti-forgery validation. MVC model validation failures return the corresponding form view. No API versioning scheme or OpenAPI document was found.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None identified | None identified |

## DTOs & Contracts

The MVC actions bind and return domain model classes rather than dedicated API DTOs. `Student`, `Course`, `Instructor`, and `Department` are used as form/view models; the notification JSON response contains `Notification` instances and an anonymous response envelope. These mutable classes are not immutable DTOs. Newtonsoft.Json serializes notification messages on the queue. No OpenAPI/Swagger, protobuf, or GraphQL contracts were found.

## Communication Patterns

Browser-to-application calls use synchronous HTTP requests. Controllers call `SchoolContext` and `NotificationService` directly within the same process. Notification publishing and consumption use MSMQ, so notification events are asynchronous; queue delivery errors are caught and logged through `Debug.WriteLine`, with no retry, circuit breaker, or configured timeout policy beyond a one-second queue receive.

There is no service discovery or API gateway. Application startup initializes the database before serving requests. Controller actions use anti-forgery validation on form mutations, but no application-level authentication or authorization attributes are configured. IIS Express development settings enable Windows authentication and disable anonymous access; no general production TLS policy is declared in the repository.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core / SQL Server | None | None | None | None identified | None identified |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant User as "Browser"
    participant MVC as "MVC Controller"
    participant Context as "SchoolContext"
    participant DB as "SQL Server"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ"
    User->>MVC: Submit school record
    MVC->>MVC: Validate anti-forgery token and model
    MVC->>Context: Add or update entity
    Context->>DB: Persist changes
    DB-->>Context: Save result
    Context-->>MVC: Updated entity
    MVC->>Notify: Send entity notification
    Notify-->>Queue: Enqueue serialized notification
    MVC-->>User: Redirect to list or show validation errors
    User->>MVC: Request notification list
    MVC->>Notify: Receive pending messages
    Notify->>Queue: Read message with one-second timeout
    Queue-->>Notify: Notification or no message
    Notify-->>MVC: Up to ten notifications
    MVC-->>User: JSON response
```

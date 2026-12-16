# API & Service Communication Contracts

The application exposes MVC page actions and two JSON notification actions through one conventional route table. Internal communication is by direct controller/service calls, SQL Server access, and MSMQ message delivery; no separately deployed service or API gateway was identified.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | Host-assigned; no application port is configured | API Layer / Web UI | Serves MVC views, CRUD actions, and notification JSON responses |

SQL Server LocalDB and MSMQ are infrastructure dependencies, not independently deployed application services.

## API Endpoints Inventory

The default route is `/{controller}/{action}/{id}` with `Home/Index` as the default. CRUD actions are listed by controller/action family to avoid repeating the same contract for each entity.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| HomeController | GET | `/Home/Index`, `/Home/About`, `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | No body | Razor view |
| StudentsController | GET | `/Students/Index`, `/Students/Details/{id}`, `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Optional route ID; list filters on Index | Razor view; invalid/missing IDs can return a bad-request or not-found result |
| StudentsController | POST | `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Student fields or ID; anti-forgery token | Redirect to Index or form view with validation errors |
| CoursesController | GET | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Optional route ID | Razor view; invalid/missing IDs can return a bad-request or not-found result |
| CoursesController | POST | `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Course fields, optional image upload, or ID; anti-forgery token | Redirect to Index or form view with validation errors |
| InstructorsController | GET | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Optional route ID and selected-course filters | Razor view |
| InstructorsController | POST | `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Instructor fields, selected course IDs, or ID; anti-forgery token | Redirect to Index or form view with validation errors |
| DepartmentsController | GET | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Optional route ID | Razor view |
| DepartmentsController | POST | `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Department fields, row version, or ID; anti-forgery token | Redirect to Index or form view with validation/conflict errors |
| NotificationsController | GET | `/Notifications/GetNotifications` | No body | JSON `{ success, notifications, count }`; errors return a JSON failure object |
| NotificationsController | POST | `/Notifications/MarkAsRead?id={id}` | Integer `id` query parameter | JSON success or failure object |
| NotificationsController | GET | `/Notifications/Index` | No body | Notification dashboard view |

The notifications controller comments mention `/api/notifications`, but the configured conventional route does not add an `/api` prefix. No URL or header-based API versioning was found.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | No health-check, Swagger, or metrics endpoint identified | None identified |

## DTOs & Contracts

The CRUD actions use EF entity classes (`Student`, `Course`, `Instructor`, `Department`, and related models) for model binding and view rendering. `SchoolViewModels` contains view-specific grouping and assignment models; no dedicated immutable API DTOs, OpenAPI document, protobuf schema, or GraphQL schema was found. Notifications are serialized as `Notification` JSON objects; serialization uses Newtonsoft.Json. The controller's JSON actions return anonymous response objects rather than named response DTO classes.

## Communication Patterns

- **Synchronous:** Browser requests invoke MVC controller actions; controllers query or update EF Core `DbSet`s through `SchoolContext`.
- **Asynchronous infrastructure:** CRUD actions enqueue notification messages in MSMQ. Message creation and send are called synchronously; the queue decouples subsequent retrieval from the original CRUD response.
- **Resilience:** No retry, circuit-breaker, bulkhead, or service-discovery policy was found. Notification receive waits up to one second and returns `null` on an MSMQ timeout.
- **Composition:** There is no API gateway or multi-service response aggregation. The notification dashboard drains up to ten queued messages for display.
- **Security posture:** POST forms use anti-forgery validation. IIS Express project settings enable Windows authentication and disable anonymous authentication for that development host; the application does not register a global authorization filter, and no application-level TLS setup is specified. Deployment-level authentication and TLS depend on the hosting configuration.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1 / SQL Server | None | None | None found | None found | None found |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff Browser"
    participant MVC as "MVC Route and Controller"
    participant DB as "SQL Server LocalDB"
    participant Files as "Teaching Material Files"
    participant Notify as "Notification Service"
    participant Queue as "MSMQ Queue"

    Staff->>MVC: POST /Courses/Create with course and optional image
    MVC->>MVC: Validate model and uploaded image
    alt Model or image validation fails
        MVC-->>Staff: Render form with validation errors
    else Valid course
        opt Image supplied
            MVC->>Files: Save generated-name image under upload directory
        end
        MVC->>DB: Insert course and save changes
        DB-->>MVC: Persisted course
        MVC->>Notify: Send course-created notification
        Notify->>Queue: Serialize and enqueue notification JSON
        Queue-->>Notify: Message accepted
        MVC-->>Staff: Redirect to course list
    end
```

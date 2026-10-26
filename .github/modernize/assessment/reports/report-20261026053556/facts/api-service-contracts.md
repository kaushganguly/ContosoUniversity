# API & Service Communication Contracts

ContosoUniversity exposes server-rendered MVC actions and a small JSON notification surface through a single web application. Internal operations use direct controller-to-context calls; notifications are passed asynchronously through MSMQ.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | IIS Express / IIS configured externally | API Layer and Business | University pages, student/course/department/instructor management, and notifications |
| SQL Server LocalDB | LocalDB default instance | Infrastructure | Relational application storage |
| MSMQ | Windows private queue | Infrastructure | Local asynchronous entity-change notification delivery |

## API Endpoints Inventory

The default MVC route is `/{controller}/{action}/{id}`. CRUD actions below use conventional controller routes; no versioned REST API was found.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | /Home/Index | None | Razor view |
| ContosoUniversity | GET | /Students/Index | Query: sortOrder, currentFilter, searchString, page | Paginated student view |
| ContosoUniversity | GET/POST | /Students/Create | Student form (POST) | Student view or redirect |
| ContosoUniversity | GET/POST | /Students/Edit/{id} | Student form and ID | Student view or redirect |
| ContosoUniversity | GET/POST | /Courses/Create | Course form and optional image upload | Course view or redirect |
| ContosoUniversity | GET/POST | /Courses/Edit/{id} | Course form and optional image upload | Course view or redirect |
| ContosoUniversity | GET/POST | /Departments/{action}/{id} | Department form and ID | Razor view or redirect |
| ContosoUniversity | GET/POST | /Instructors/{action}/{id} | Instructor form and ID | Razor view or redirect |
| ContosoUniversity | GET | /Notifications/GetNotifications | None | JSON success, count, notification list |
| ContosoUniversity | POST | /Notifications/MarkAsRead | Query/form: id | JSON success result |

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics (if any) |
|---|---|---|
| ContosoUniversity | None identified | No custom metrics or health endpoints found |

## DTOs & Contracts

MVC actions bind directly to domain entities (`Student`, `Course`, `Department`, and `Instructor`) rather than separate request/response DTOs. `GetNotifications` returns an anonymous JSON envelope containing `Notification` instances; the class is mutable and is serialized to JSON for queue transport. No OpenAPI, protobuf, or GraphQL contract was found. Newtonsoft.Json is used for notification serialization.

## Communication Patterns

Browser-to-application communication is synchronous HTTP via MVC. Controllers call `SchoolContext` directly for persistence, and notification messages are sent through local MSMQ after successful database mutations. Notification failures are caught and do not fail the main operation. No retries, circuit breakers, service discovery, client-side load balancing, or API gateway are configured. IIS Express is configured for Windows authentication, but no role/authorization attributes or transport TLS configuration were identified in application code/configuration.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1 | None | None | None | None detected | None detected |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant User as "Browser User"
    participant MVC as "MVC Application"
    participant Context as "SchoolContext"
    participant DB as "SQL Server LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ Queue"
    User->>MVC: Submit university record change
    MVC->>Context: Validate and save entity
    Context->>DB: Persist change
    DB-->>Context: Save completed
    Context-->>MVC: Updated entity
    MVC->>Notify: Create change notification
    Notify-->>Queue: Send notification message
    alt Queue available
        Queue-->>Notify: Message accepted
    else Queue failure
        Notify-->>MVC: Failure is swallowed; main change remains saved
    end
    MVC-->>User: Redirect or render result
```

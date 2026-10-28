# API & Service Communication Contracts

The application exposes MVC routes for its school-management features and two JSON notification actions. All application endpoints are handled by one deployable web application; no inter-service REST or gRPC API was found.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | Not specified | API Layer and Business | Serves MVC pages and JSON notifications for school administration |

## API Endpoints Inventory

Routes use the default `/{controller}/{action}/{id}` convention; the entries below group related MVC actions.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/Home/{Index,About,Contact,Error,Unauthorized}` | Optional route data | Razor view |
| ContosoUniversity | GET, POST | `/Students/{Index,Details,Create,Edit,Delete}` | Route/query parameters; student form fields | Razor view or redirect |
| ContosoUniversity | GET, POST | `/Courses/{Index,Details,Create,Edit,Delete}` | Route/query parameters; course form and optional image | Razor view or redirect |
| ContosoUniversity | GET, POST | `/Instructors/{Index,Details,Create,Edit,Delete}` | Route/query parameters; instructor form and selected course IDs | Razor view or redirect |
| ContosoUniversity | GET, POST | `/Departments/{Index,Details,Create,Edit,Delete}` | Route/query parameters; department form | Razor view or redirect |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON success flag, notification list, and count |
| ContosoUniversity | POST | `/Notifications/MarkAsRead` | Query/form `id` | JSON success flag |
| ContosoUniversity | GET | `/Notifications/Index` | None | Razor view |

Create, edit, and delete form posts use anti-forgery validation on the student, instructor, course, and department actions where shown in the controllers.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None detected | None detected |

## DTOs & Contracts

There are no dedicated API DTO classes or OpenAPI, GraphQL, or protobuf schemas. MVC actions bind domain entities such as `Student`, `Course`, `Instructor`, and `Department` directly. Notification JSON responses are anonymous objects containing `Notification` records; Newtonsoft.Json serializes notification bodies sent through MSMQ. The classes are mutable C# classes rather than immutable records.

## Communication Patterns

Browser requests and MVC controller actions communicate synchronously over HTTP. Controllers call EF Core directly for SQL operations and call `NotificationService` in-process; that service sends and receives JSON notification strings via MSMQ. Notification reads use a one-second receive timeout. No circuit breaker, retry policy, service discovery, load balancer, API gateway, or distributed aggregation was found. There is no application-level authentication or authorization filter configured, and no application TLS setting was identified; local IIS Express authentication flags are development-server settings.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Actuator | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1.32 | None | None | None | None | None |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Client as "Browser"
    participant MVC as "MVC Controller"
    participant EF as "SchoolContext"
    participant DB as "SQL Server LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ Queue"

    Client->>MVC: Submit a school record change
    MVC->>EF: Add or update entity
    EF->>DB: Save changes
    DB-->>EF: Save result
    EF-->>MVC: Operation completed
    MVC->>Notify: Publish change notification
    Notify->>Queue: Send serialized notification
    Queue-->>Notify: Message accepted
    MVC-->>Client: Redirect or render response
```

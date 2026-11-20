# API & Service Communication Contracts

The application exposes MVC page actions and two notification JSON actions through one web service. Calls are synchronous within the application, with MSMQ used for notification delivery.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity | Not specified; hosted by IIS/IIS Express | API Layer / Web | Serves MVC views, CRUD operations, enrollment summaries, and notification JSON |

## API Endpoints Inventory

The application uses the conventional `/{controller}/{action}/{id}` route. There are no attribute-routed REST controllers; the following groups summarize the page actions.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/` or `/Home/Index` | None | Home view |
| ContosoUniversity | GET | `/Home/About` | None | View with enrollment-date counts |
| ContosoUniversity | GET | `/Home/Contact`, `/Home/Error`, `/Home/Unauthorized` | None | MVC view |
| ContosoUniversity | GET/POST | `/Students/Index`, `/Students/Details/{id}`, `/Students/Create`, `/Students/Edit/{id}`, `/Students/Delete/{id}` | Query/route values; student form on POST | MVC views, redirects, or validation errors |
| ContosoUniversity | GET/POST | `/Courses/Index`, `/Courses/Details/{id}`, `/Courses/Create`, `/Courses/Edit/{id}`, `/Courses/Delete/{id}` | Query/route values; course form and optional image on POST | MVC views, redirects, or validation errors |
| ContosoUniversity | GET/POST | `/Instructors/Index`, `/Instructors/Details/{id}`, `/Instructors/Create`, `/Instructors/Edit/{id}`, `/Instructors/Delete/{id}` | Query/route values; instructor form and selected course IDs on POST | MVC views, redirects, or validation errors |
| ContosoUniversity | GET/POST | `/Departments/Index`, `/Departments/Details/{id}`, `/Departments/Create`, `/Departments/Edit/{id}`, `/Departments/Delete/{id}` | Query/route values; department form on POST | MVC views, redirects, or validation errors |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON with up to 10 queued notifications |
| ContosoUniversity | POST | `/Notifications/MarkAsRead?id={id}` | Notification ID | JSON success status |

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | No health-check, Swagger, or metrics endpoints detected | None detected |

## DTOs & Contracts

Most MVC actions bind directly to domain entity classes, including `Student`, `Course`, `Instructor`, and `Department`. `AssignedCourseData`, `InstructorIndexData`, and `EnrollmentDateGroup` are view models; no immutable request/response records or gateway aggregation DTOs were found. Notification endpoints return anonymous JSON objects containing `success`, `notifications`, and `count`. Json.NET serializes notification messages, and MVC `JsonResult` serializes endpoint responses. No OpenAPI, protobuf, or GraphQL contracts were detected.

## Communication Patterns

Browser requests enter MVC controllers and call the EF Core context synchronously. CRUD operations publish notification messages to the configured MSMQ queue; the notification controller reads messages synchronously with a one-second receive timeout. Notification send/receive failures are caught and written to debug output; no retries, circuit breaker, service discovery, gateway, or client-side load balancing were found.

No authentication or authorization filter is configured globally; the global authorization filter is commented out in `FilterConfig`. HTTPS/TLS configuration was not identified in the project configuration. POST forms use anti-forgery validation in the student, course, instructor, and department controllers. Queue transport is local MSMQ.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1.32 | None | None | None detected | None detected | None detected |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff Browser"
    participant MVC as "CoursesController"
    participant EF as "SchoolContext"
    participant DB as "SQL Server LocalDB"
    participant NS as "NotificationService"
    participant MQ as "MSMQ Queue"

    Staff->>MVC: Submit course form and optional image
    MVC->>MVC: Validate model, extension, and file size
    MVC->>EF: Add course
    EF->>DB: Save changes
    DB-->>EF: Save completed
    EF-->>MVC: Course ID
    MVC->>NS: Send course-created notification
    NS->>MQ: Enqueue serialized notification
    alt Queue send succeeds
        MQ-->>NS: Message accepted
    else Queue send fails
        NS-->>NS: Catch error and write debug message
    end
    MVC-->>Staff: Redirect to course list
```

# API & Service Communication Contracts

The application exposes MVC action routes, including JSON actions for notifications, through one web service. Controllers communicate with the EF Core context synchronously and use MSMQ for notification messages.

## Service Catalog

| Service | Port | Category | Purpose |
|---|---|---|---|
| ContosoUniversity web application | HTTPS 44300 in the IIS Express development profile | API Layer | Serves MVC pages and JSON notification actions |
| MSMQ private queue | Windows-local queue; no TCP port configured here | Infrastructure | Buffers entity-change notifications |
| SQL Server LocalDB | Local instance; no TCP port configured here | Infrastructure | Persists academic records |

## API Endpoints Inventory

Routes use the default `/{controller}/{action}/{id}` route. The following rows group related MVC actions; GET and POST variants are separate actions where indicated.

| Service | Method | Path | Request Type | Response Type |
|---|---|---|---|---|
| ContosoUniversity | GET | `/Home/{Index,About,Contact,Error,Unauthorized}` | None | Razor view |
| ContosoUniversity | GET | `/Students/Index` | Query: sort, search, page | Razor view with paginated students |
| ContosoUniversity | GET | `/Students/Details/{id}` | Path: id | Razor view |
| ContosoUniversity | GET / POST | `/Students/{Create,Edit/{id},Delete/{id}}` | Form-bound Student / path id | Razor view or redirect |
| ContosoUniversity | GET | `/Courses/Index` | None | Razor view |
| ContosoUniversity | GET / POST | `/Courses/{Create,Edit/{id},Delete/{id}}` | Form-bound Course; optional image upload | Razor view or redirect |
| ContosoUniversity | GET | `/Courses/Details/{id}` | Path: id | Razor view |
| ContosoUniversity | GET | `/Instructors/Index` | Query: instructor id and course id | Razor view with instructor, course, and enrollment data |
| ContosoUniversity | GET / POST | `/Instructors/{Create,Edit/{id},Delete/{id}}` | Form-bound Instructor and selected course IDs | Razor view or redirect |
| ContosoUniversity | GET | `/Instructors/Details/{id}` | Path: id | Razor view |
| ContosoUniversity | GET / POST | `/Departments/{Index,Details/{id},Create,Edit/{id},Delete/{id}}` | Path id or form-bound Department | Razor view or redirect |
| ContosoUniversity | GET | `/Notifications/GetNotifications` | None | JSON with up to 10 Notification records |
| ContosoUniversity | POST | `/Notifications/MarkAsRead/{id}` | Query/route id | JSON success result |
| ContosoUniversity | GET | `/Notifications/Index` | None | Razor view |

There is no API versioning scheme or separate REST API project.

## Management & Observability Endpoints

| Service | Endpoint | Custom Metrics |
|---|---|---|
| ContosoUniversity | None identified | None identified |

## DTOs & Contracts

The application binds domain model classes directly to MVC forms. `Student`, `Course`, `Instructor`, and `Department` are request and page model types; the MVC actions return Razor views or redirects rather than dedicated immutable response DTOs. `InstructorIndexData`, `AssignedCourseData`, `EnrollmentDateGroup`, and `ErrorViewModel` support presentation composition. Notification JSON uses `Notification` as its response contract and Newtonsoft.Json for queue serialization. No OpenAPI, protobuf, or GraphQL contract files were found.

## Communication Patterns

- Browser-to-application requests are synchronous HTTP requests dispatched through the conventional MVC route.
- Controllers make direct synchronous calls to `SchoolContext`; no inter-service REST or gRPC clients were found.
- `NotificationService` serializes entity-change notices and sends them to a local MSMQ queue. The notifications action drains at most 10 messages per request; queue reads time out after one second. Send/receive errors are caught and do not propagate to the primary operation.
- There is no service discovery, gateway aggregation, circuit breaker, or explicit retry policy.
- No authentication, authorization filter, or application-enforced TLS configuration was identified. IIS Express has a local HTTPS URL in its development profile, but that is not an application-level transport policy.

## Service Technology Matrix

| Service | Web | Data Access | Discovery | Gateway | Health | Cache | Metrics |
|---|---|---|---|---|---|---|---|
| ContosoUniversity | ASP.NET MVC 5 | EF Core 3.1 | None | None | None identified | None identified | None identified |
| MSMQ private queue | Windows MSMQ | Queue messages | None | None | None identified | Not applicable | None identified |
| SQL Server LocalDB | SQL Server LocalDB | Relational database | None | None | None identified | Not applicable | None identified |

## Service Communication Sequence

```mermaid
sequenceDiagram
    participant Browser as "Web Browser"
    participant MVC as "MVC Controller"
    participant Context as "SchoolContext"
    participant DB as "SQL Server LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ Queue"

    Browser->>MVC: Submit course create or edit form
    MVC->>MVC: Validate model and uploaded image
    MVC->>Context: Add or update Course
    Context->>DB: Save changes
    DB-->>Context: Persisted record
    Context-->>MVC: Save completed
    MVC->>Notify: Send entity-change notification
    Notify->>Queue: Serialize and enqueue message
    alt Queue send succeeds
        Queue-->>Notify: Message accepted
    else Queue send fails
        Notify-->>MVC: Error is contained
    end
    MVC-->>Browser: Redirect to course list
```

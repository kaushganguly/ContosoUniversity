# Core Business Workflows

ContosoUniversity supports academic administration, including student and instructor records, courses, departments, enrollment records, and course assignments. Entity changes can also produce notification messages for the notification dashboard.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Person | School administration | Shared identity model for school participants | Base model for Student and Instructor |
| Student | Student administration | Represents a learner in the university | Participates in courses through Enrollment |
| Instructor | Faculty administration | Represents teaching staff | Has office details and course assignments |
| Department | Academic organization | Groups courses and identifies an administrator | Offers courses; may have an Instructor administrator |
| Course | Curriculum | Represents a class offered by a department | Has enrollments and instructor assignments |
| Enrollment | Academic records | Associates a student with a course and optional grade | Connects Student and Course |
| CourseAssignment | Faculty scheduling | Assigns an instructor to a course | Connects Instructor and Course |
| OfficeAssignment | Faculty administration | Records an instructor office | One-to-one relationship with Instructor |
| Notification | Notification handling | Describes an entity create, update, or delete event | References the changed entity by type and identifier |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity web application | School administration | Person, Student, Instructor, Department, Course, Enrollment, CourseAssignment, OfficeAssignment | SQL Server LocalDB and MSMQ |
| NotificationService | Notification handling | Notification payloads | Local MSMQ private queue |

The application is a single deployable service. Domains share one EF Core context and database; notifications are delivered through a local queue rather than a separate notification service.

## Primary Workflows

### Workflow 1: Create or Update a Course

1. An operator opens the course form and submits course data, optionally with a teaching-material image.
2. `CoursesController` validates the model and checks the uploaded filename extension and size.
3. The controller saves the course changes through `SchoolContext`; uploaded images are saved under the application upload directory with a generated name.
4. After the database operation succeeds, the controller sends a create/update notification through `NotificationService`.
5. MSMQ errors are caught so notification delivery does not undo the saved course.

### Workflow 2: Assign an Instructor to a Course

1. An operator submits an instructor form with selected course identifiers.
2. `InstructorsController` builds course-assignment records and validates the bound instructor model.
3. The controller updates instructor-course associations and saves them through `SchoolContext`.
4. A notification is queued after a successful change.

### Workflow 3: Review Notifications

1. A user opens the notification page or requests the JSON notification action.
2. `NotificationsController` reads from the queue, stopping after 10 messages or when a one-second receive timeout indicates that the queue is empty.
3. The action returns the messages as JSON; the mark-as-read action is currently a no-op placeholder.

## Cross-Service Data Flows

There is no multi-service data aggregation. The MVC application is the source of truth for school records. It sends a notification payload to MSMQ after a database change; the notification action reads queued payloads and returns them to the browser. If queue send/receive fails, the notification service catches the failure, leaving the primary academic database operation independent of queue availability.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Operator
    participant Courses as "CoursesController"
    participant Context as "SchoolContext"
    participant DB as "School Database"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ"

    Operator->>Courses: Submit course details
    Courses->>Courses: Validate course and optional image
    alt Validation succeeds
        Courses->>Context: Add or update course
        Context->>DB: Persist course changes
        DB-->>Context: Save completed
        Context-->>Courses: Course saved
        Courses->>Notify: Queue change notification
        alt Queue available
            Notify->>Queue: Send notification message
            Queue-->>Notify: Accepted
        else Queue unavailable
            Notify-->>Courses: Contain send failure
        end
        Courses-->>Operator: Redirect to course list
    else Validation fails
        Courses-->>Operator: Return form with validation errors
    end
```

## Business Rules & Decision Logic

- `Course` title length is limited to 3–50 characters; credits must be in the range 0–5.
- Department names are limited to 3–50 characters. Department budget and start date are required by the model.
- Person names are required and limited to 50 characters. Student enrollment dates and instructor hire dates are checked against the SQL Server `datetime` range.
- Course image uploads are limited to the `.jpg`, `.jpeg`, `.png`, `.gif`, and `.bmp` filename extensions and to 5 MB.
- Course create, update, delete, student changes, instructor changes, and department changes generate notification attempts after persistence.
- Department updates use a row-version token to detect concurrent changes; conflict details are returned to the edit form.
- Controller actions use antiforgery validation on POST operations. No application authentication or authorization rule is configured; the global authorization filter is commented out.
- Database transactions are managed by EF Core's `SaveChanges`; no distributed transaction or saga is present.

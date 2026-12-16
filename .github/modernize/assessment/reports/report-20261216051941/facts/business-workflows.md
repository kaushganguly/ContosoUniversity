# Core Business Workflows

ContosoUniversity supports administration of students, instructors, courses, departments, and enrollments. The principal user workflows are record maintenance, course assignment, and the notification side effects associated with successful changes.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | ContosoUniversity / Student Administration | Represents a university student | Inherits shared person identity; participates in enrollments |
| Instructor | ContosoUniversity / Staff Administration | Represents a university instructor | Inherits shared person identity; teaches courses and may have an office |
| Course | ContosoUniversity / Course Catalog | Represents a course offering | Belongs to a department; has enrollments and instructor assignments |
| Department | ContosoUniversity / Department Administration | Organizes courses and departmental administration | Offers courses and may have an instructor administrator |
| Enrollment | ContosoUniversity / Academic Records | Associates a student with a course and optional grade | Connects Student and Course |
| CourseAssignment | ContosoUniversity / Course Catalog | Represents an instructor's teaching assignment | Joins Instructor and Course |
| OfficeAssignment | ContosoUniversity / Staff Administration | Associates an office location with an instructor | One-to-one relationship with Instructor |
| Notification | ContosoUniversity / Notifications | Describes an entity operation that can be presented to staff | Refers to the affected entity by type and identifier |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | University Administration | All entities listed above | SQL Server LocalDB, MSMQ, local course-image files |

The application is a single deployment and one `SchoolContext` owns the relational data. There are no separate bounded-context services or cross-service APIs; notification messages identify affected records but are not an event-sourced source of truth.

## Primary Workflows

### Workflow 1: Maintain a University Record

1. A staff user opens a CRUD page for a student, instructor, course, or department.
2. The MVC controller loads the requested record from `SchoolContext`; the corresponding Razor view presents it.
3. On POST, the controller binds permitted fields and checks `ModelState`. Student date inputs have additional parsing/range checks; department edits also handle row-version conflicts.
4. On a valid create, update, or delete, the controller saves the record and sends a notification describing the operation.
5. The user is redirected to the relevant list or receives the form with validation/conflict information.

### Workflow 2: Create or Update a Course with an Image

1. Staff submits course fields and optionally a teaching-material image.
2. The controller checks the image extension against the allowed image extensions and enforces a 5 MB application-level size limit.
3. A generated filename is used to store the image beneath `Uploads/TeachingMaterials`; the generated relative path is recorded on the course.
4. EF Core saves the course changes. On a successful operation, the controller enqueues a course notification.
5. If validation or file storage fails, the form is returned with an error; replacing an image also attempts to remove the previous stored file.

## Cross-Service Data Flows

There are no cross-service data-composition flows. Controllers use the shared EF Core context for relational reads and writes. Notification delivery is an intra-application side effect sent to MSMQ; the notification screen reads queued messages, up to ten per request. A queue timeout returns no message, and `MarkAsRead` currently does not persist a read-state change.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff User"
    participant Web as "MVC Course Controller"
    participant Files as "Teaching Material Files"
    participant Context as "School Context"
    participant Database as "SQL Server LocalDB"
    participant Notifications as "Notification Service"
    participant Queue as "MSMQ Queue"

    Staff->>Web: Submit course details and optional image
    Web->>Web: Validate model and image extension and size
    alt Validation fails
        Web-->>Staff: Return form with validation errors
    else Validation succeeds
        opt Image provided
            Web->>Files: Save generated-name image
            Files-->>Web: Return relative image path
        end
        Web->>Context: Add or update course
        Context->>Database: Save changes
        Database-->>Context: Confirm persistence
        Context-->>Web: Operation completed
        Web->>Notifications: Create course operation notification
        Notifications->>Queue: Enqueue notification message
        Queue-->>Notifications: Message accepted
        Web-->>Staff: Redirect to course list
    end
```

## Business Rules & Decision Logic

- Model validation gates most create and update operations. Student enrollment dates are parsed and range-checked; course credits are constrained to the model's allowed range.
- Course image uploads accept a configured extension allowlist and enforce a 5 MB limit; filenames are generated by the application rather than reused from the client.
- Department edits use a row-version value to detect concurrent updates and return a conflict response when the stored version has changed.
- Instructor create/edit operations reconcile selected course assignments; course assignment records associate instructors with courses.
- Enrollment grades are represented by the `Grade` enumeration and may be absent.
- Successful CRUD changes attempt to send a notification. Notification send failures are caught so the primary record operation can still complete.
- Database initialization creates the schema when needed and seeds the sample dataset only when the student table is empty.

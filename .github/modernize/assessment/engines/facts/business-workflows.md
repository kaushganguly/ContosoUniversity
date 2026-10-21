# Core Business Workflows

ContosoUniversity supports university administration: maintaining students, instructors, courses, departments, offices, and enrollments. Record changes are persisted in the school database and generate asynchronous notification messages.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Person | ContosoUniversity / People | Shared identity for students and instructors | Base entity for Student and Instructor |
| Student | Student Management | Represents a learner and enrollment activity | Enrolls in courses through Enrollment |
| Instructor | Instructor Management | Represents teaching staff | Teaches courses; may administer a department and have an office |
| Course | Course Management | Academic offering assigned to a department | Has students through Enrollment and instructors through CourseAssignment |
| Department | Department Management | Academic organizational unit | Offers courses and may have an instructor administrator |
| Enrollment | Enrollment Management | Student participation and grade for a course | Links Student and Course |
| CourseAssignment | Teaching Assignment | Links instructors with courses | Many-to-many association between Instructor and Course |
| OfficeAssignment | Instructor Management | Instructor office location | Optional one-to-one relationship with Instructor |
| Notification | Notifications | Queued record-change message | Refers to an entity by type and identifier |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | University Administration | Person, Student, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | SQL Server LocalDB and MSMQ |

All contexts are implemented within one application and share the same database. There is no cross-service data exchange; notification messages carry entity type, identifier, operation, and display information.

## Primary Workflows

### Workflow 1: Maintain a School Record

1. An administrator opens a create, edit, or delete form for a student, course, instructor, or department.
2. MVC validates the anti-forgery token and model annotations; invalid input returns the form with validation errors.
3. The relevant controller uses `SchoolContext` to write the record and commits with `SaveChanges`.
4. The controller asks `NotificationService` to publish a create, update, or delete message.
5. The user is redirected to the resource list. Notification failures are caught so they do not fail the primary write.

### Workflow 2: Assign an Instructor to Courses

1. The user creates or edits an instructor and selects courses.
2. `InstructorsController` validates the submitted model and course selection.
3. The controller reconciles selected course IDs with existing `CourseAssignment` records, then saves the instructor and assignments.
4. A notification is enqueued for the instructor change.

### Workflow 3: Upload Teaching Material for a Course

1. The user creates or edits a course and submits an optional teaching-material image.
2. `CoursesController` allows a fixed list of image filename extensions and limits file size to 5 MB.
3. The application generates a GUID-based filename and saves the file under `Uploads/TeachingMaterials`.
4. The course record stores the relative image path and a change notification is enqueued.

## Cross-Service Data Flows

There are no independently deployed services and no gateway aggregation. School data remains in the shared SQL database. Record changes publish MSMQ messages; the notification endpoint drains up to ten queued messages and returns them to the client. If the queue operation fails, the application logs to the debug output and the primary record mutation is not rolled back.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "School staff"
    participant Controller as "MVC controller"
    participant Context as "SchoolContext"
    participant Database as "School database"
    participant Notification as "NotificationService"
    participant Queue as "MSMQ"
    Staff->>Controller: Submit validated school record
    Controller->>Controller: Check anti-forgery token and model rules
    alt Input is valid
        Controller->>Context: Add, update, or remove entity
        Context->>Database: SaveChanges
        Database-->>Context: Persisted record
        Context-->>Controller: Save completed
        Controller->>Notification: Publish entity operation
        Notification-->>Queue: Enqueue notification
        Controller-->>Staff: Redirect to resource list
    else Input is invalid
        Controller-->>Staff: Return form with validation errors
    end
    opt Notification queue unavailable
        Notification-->>Controller: Log failure without interrupting record operation
    end
```

## Business Rules & Decision Logic

- Student and instructor names are required and limited to 50 characters. Course title is 3–50 characters; credits are limited to 0–5. Department names are 3–50 characters.
- Student enrollment and instructor hire dates use date validation; Department has a row-version concurrency token.
- Course material uploads are optional, limited to image filename extensions and 5 MB. Generated file names use a GUID.
- Instructor-course assignments are reconciled against the submitted selection; course enrollment pairs are seeded only when not already present.
- `DbInitializer` creates the schema and seeds baseline university records only when the database contains no students.
- Entity CRUD notifications are best effort. Notification errors are logged and do not roll back the database mutation.
- Form create, edit, and delete actions use anti-forgery validation. No application-level role authorization rule was found; authentication settings are described in `configuration-inventory.md`.

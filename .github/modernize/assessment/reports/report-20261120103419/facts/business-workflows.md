# Core Business Workflows

ContosoUniversity supports core academic administration: maintaining students, courses, instructors, departments, enrollments, and course assignments. Changes to selected records also generate asynchronous notifications for the dashboard.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | Student Management | A learner registered with the university | Person identity; enrolls in courses through Enrollment |
| Instructor | Teaching and Staff | A member of teaching staff | Person identity; may have an office, teach courses, and administer departments |
| Course | Curriculum | A course offered by a department | Has enrollments and instructor assignments |
| Department | Academic Organization | An academic unit with a budget and administrator | Offers courses; may be administered by an instructor |
| Enrollment | Student Registration | Connects a student to a course and may record a grade | Links Student and Course |
| CourseAssignment | Teaching Assignment | Connects instructors to the courses they teach | Links Instructor and Course |
| OfficeAssignment | Staff Directory | Optional instructor office information | One-to-one with Instructor |
| Notification | Change Notifications | Describes an entity create, update, or delete event | Created from changes to students, courses, instructors, and departments |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student Management, Curriculum, Teaching and Staff, Academic Organization | All listed entities | SQL Server LocalDB and MSMQ |

All domain contexts are implemented within the same application and share the same database. There are no remote domain services or cross-service ownership boundaries.

## Primary Workflows

### Workflow 1: Enroll a Student

1. A user submits the student creation form.
2. `StudentsController` binds the requested name and enrollment date and checks model validity, including the supported SQL Server date range.
3. The application adds the Student and commits it through EF Core.
4. After the database save succeeds, the controller sends a student-created notification to MSMQ and redirects to the student list.

### Workflow 2: Maintain a Course and Teaching Material

1. A user creates or edits a course and may submit a teaching-material image.
2. The controller checks the image extension and enforces a 5 MB upload limit before saving under `Uploads/TeachingMaterials`.
3. EF Core persists the course change; the application sends a notification after a successful create or update.
4. Course deletion removes an associated stored image when present, then deletes the course and sends a notification.

### Workflow 3: Assign Instructors to Courses

1. A user selects courses for an instructor.
2. `InstructorsController` compares the submitted course selection with current assignments.
3. The controller adds missing links and removes unselected links, then commits the change.
4. A successful instructor create, update, or delete sends a queue notification.

### Workflow 4: Resolve a Concurrent Department Edit

1. A user submits department changes with the row-version value.
2. EF Core saves the change or raises a concurrency exception.
3. On conflict, the controller fetches current database values and displays changed fields so the user can reconcile and retry.

## Cross-Service Data Flows

There are no cross-service data flows. SQL Server LocalDB is the source of truth for domain records. After a successful entity update, the application writes a JSON payload to MSMQ; the notification endpoint consumes queued messages for display. Database and queue operations are not coordinated by a distributed transaction, so a queue send failure does not roll back a committed database change.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff
    participant Controller as "Students Controller"
    participant Context as "School Context"
    participant Database as "SQL Server"
    participant Queue as "MSMQ Queue"
    participant Dashboard as "Notification Dashboard"
    Staff->>Controller: Submit student details
    Controller->>Controller: Validate required values and date range
    alt Input is valid
        Controller->>Context: Add student and save
        Context->>Database: Insert student record
        Database-->>Context: Save completed
        Context-->>Controller: Student persisted
        Controller->>Queue: Send student-created notification
        Controller-->>Staff: Redirect to student list
        Dashboard->>Controller: Request pending notifications
        Controller->>Queue: Receive available messages
        Queue-->>Controller: Notification messages
        Controller-->>Dashboard: Return notification JSON
    else Input is invalid
        Controller-->>Staff: Redisplay form with validation errors
    end
```

## Business Rules & Decision Logic

- Student names are required and limited to 50 characters; enrollment dates must be valid SQL Server dates.
- Course title length is constrained to 3–50 characters, credits are in the range 0–5, and optional course images are limited to selected image extensions and 5 MB.
- Instructor-course links are maintained based on the submitted selection; departments use a row version to detect concurrent updates.
- Student, course, instructor, and department notifications are sent after successful saves. Notification failures are caught and do not undo the main operation.
- No distributed transaction or compensating action spans the database and MSMQ. Some CRUD actions apply anti-forgery validation to form posts.

# Core Business Workflows

ContosoUniversity supports administration of students, courses, departments, instructors, teaching assignments, and enrollment summaries. The application stores these records centrally and emits MSMQ notifications for selected create, update, and delete operations.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | School Administration | A person enrolled in the university | Enrolls in courses through Enrollment |
| Instructor | School Administration | A person who teaches and administers departments | Teaches courses and may have an office assignment |
| Course | Curriculum Management | A course offered by a department | Has enrollments and instructor assignments |
| Department | Academic Organization | An organizational unit that offers courses | Has courses and may have an instructor administrator |
| Enrollment | Student Records | A student's registration in a course and optional grade | Connects Student and Course |
| CourseAssignment | Teaching Assignments | An instructor's assignment to teach a course | Connects Instructor and Course |
| OfficeAssignment | Faculty Administration | An instructor's office location | Optional one-to-one relationship with Instructor |
| Notification | Notifications | A message about a school entity operation | Refers to the entity type and ID as message data |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | School Administration and Curriculum Management | Student, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment | SQL Server LocalDB and MSMQ |
| NotificationService | Notifications | Notification message contract | Local MSMQ private queue |

All domain data is owned by the same application; no cross-service source-of-truth boundary exists.

## Primary Workflows

### Workflow 1: Course Creation and Notification

Staff submits the course form with an optional teaching-material image. The controller checks model validation, restricts image extensions and size, stores a generated filename under the upload directory, persists the course, and then asks `NotificationService` to publish a create notification. Queue errors are caught and do not roll back the saved course.

### Workflow 2: Student Registration

Staff submits student details. The controller validates the model and checks that the enrollment date is within SQL Server's supported date range, saves the student, and publishes a create notification. The student list supports name search, sorting, and pagination; student details include course enrollments.

### Workflow 3: Instructor Course Assignment

Staff selects course IDs when creating or editing an instructor. The controller updates `CourseAssignment` links and persists the resulting instructor/course association. An update notification is sent after the edit succeeds.

### Workflow 4: Department Administration

Staff creates or edits a department and may select an instructor administrator. Updates use the `RowVersion` concurrency token; a concurrency conflict is displayed with current database values rather than silently overwriting the changed row.

## Cross-Service Data Flows

No service-to-service data composition was detected. Controllers load and update related data through the shared EF Core context. The MSMQ queue carries notification messages to the notification endpoint; the queue is not used as a source of school-domain records.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff User"
    participant CourseController as "CoursesController"
    participant Context as "SchoolContext"
    participant Database as "SQL Server LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ Queue"

    Staff->>CourseController: Submit course and optional teaching image
    CourseController->>CourseController: Validate course and image rules
    alt Course data is valid
        CourseController->>Context: Add course
        Context->>Database: Save course
        Database-->>Context: Course saved
        Context-->>CourseController: Generated course identifier
        CourseController->>Notify: Publish course-created notification
        Notify->>Queue: Enqueue notification
        alt Queue accepts message
            Queue-->>Notify: Message accepted
        else Queue unavailable
            Notify-->>Notify: Record debug message and continue
        end
        CourseController-->>Staff: Redirect to course list
    else Course data is invalid
        CourseController-->>Staff: Return form with validation errors
    end
```

## Business Rules & Decision Logic

- Course image uploads are limited to `.jpg`, `.jpeg`, `.png`, `.gif`, and `.bmp`, with a 5 MB application-level size limit.
- Student enrollment dates are validated against SQL Server's supported date range.
- An instructor's course assignments are synchronized from the selected course IDs; removing a selection removes the corresponding assignment.
- A department edit uses optimistic concurrency through `RowVersion`; conflicts surface current values for review.
- Student, course, instructor, and department CRUD operations send notifications after persistence. Notification errors are handled separately and do not cancel the underlying operation.
- No role-based authorization is enforced by the global MVC filter; the authorization filter remains commented out.

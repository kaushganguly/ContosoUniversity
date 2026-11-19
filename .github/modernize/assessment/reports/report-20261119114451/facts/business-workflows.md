# Core Business Workflows

ContosoUniversity supports administration of students, instructors, courses, departments, and enrollment records. Changes are persisted to the university database, and create/update/delete actions publish notifications for the dashboard.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | ContosoUniversity / Student Management | A person enrolled at the university | Student enrollments connect students with courses |
| Instructor | ContosoUniversity / Staff Management | A member of teaching staff | Instructors teach courses and may administer departments or have an office |
| Course | ContosoUniversity / Course Management | A course offered by a department | Courses belong to departments and connect to students and instructors |
| Department | ContosoUniversity / Academic Organization | An academic unit with a budget and optional administrator | Departments offer courses and may be administered by an instructor |
| Enrollment | ContosoUniversity / Student Management | A student's participation and grade in a course | Joins one student to one course |
| CourseAssignment | ContosoUniversity / Staff Management | An instructor's assignment to teach a course | Joins instructors and courses |
| OfficeAssignment | ContosoUniversity / Staff Management | An instructor's office location | One-to-one relationship with an instructor |
| Notification | ContosoUniversity / Notifications | A user-facing record of an entity create, update, or delete event | Describes the affected entity and operation |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student Management | Student, Enrollment | SQL Server LocalDB; MSMQ for change notifications |
| ContosoUniversity | Staff Management | Instructor, OfficeAssignment, CourseAssignment | SQL Server LocalDB; MSMQ for change notifications |
| ContosoUniversity | Course and Department Management | Course, Department | SQL Server LocalDB; local file storage for course images; MSMQ for change notifications |
| ContosoUniversity | Notifications | Notification | MSMQ private queue |

These are application contexts, not independently deployed services. The same application and database own all listed data; no cross-service source-of-truth boundary is present.

## Primary Workflows

### Workflow 1: Register a Student

1. A user submits the student form.
2. `StudentsController.Create` validates model annotations and checks that the enrollment date is within SQL Server's supported range.
3. If valid, the controller adds the student and saves the change through `SchoolContext`.
4. The controller publishes a student-created notification to MSMQ and redirects to the student list.
5. If validation or persistence fails, the form is returned with an error; a database exception does not publish a success notification.

### Workflow 2: Assign an Instructor to Courses

1. A user submits an instructor create or edit form with selected course IDs.
2. `InstructorsController` creates or updates the instructor and associates selected courses through `CourseAssignment`.
3. Removed course selections are deleted and new selections are added before the context saves.
4. On success, the controller publishes an instructor create/update notification.

### Workflow 3: Create a Course with Teaching Material

1. A user submits a course form and may attach a teaching-material image.
2. `CoursesController` validates the file extension against the image allowlist and enforces a 5 MB size limit.
3. The application stores an accepted upload with a generated name beneath `Uploads/TeachingMaterials`, then saves the course in the database.
4. A successful course creation publishes a notification. A rejected upload returns the form with validation feedback.

## Cross-Service Data Flows

No separate application services or API aggregation are configured. MVC controllers read and update the shared database through `SchoolContext`. After a successful create, update, or delete, controllers send an entity-change notification to MSMQ; the notification controller retrieves up to ten queued messages for its JSON response. If queue sending fails, the service logs a debug message and the database operation remains committed, so notifications can be lost independently of the business record change.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff
    participant Controller as "Students Controller"
    participant Context as "School Context"
    participant Database as "SQL Server LocalDB"
    participant Notify as "Notification Service"
    participant Queue as "MSMQ Queue"

    Staff->>Controller: Submit student details
    Controller->>Controller: Validate required fields and enrollment date
    alt Student data is valid
        Controller->>Context: Add student
        Context->>Database: Save student record
        Database-->>Context: Save succeeds
        Context-->>Controller: New student identifier
        Controller->>Notify: Announce student creation
        Notify->>Queue: Enqueue notification
        Controller-->>Staff: Return to student list
    else Validation fails
        Controller-->>Staff: Show form validation errors
    end
```

## Business Rules & Decision Logic

- **Student validation:** Required first and last names are limited to 50 characters. Enrollment dates are required and checked against the supported SQL Server `datetime` range.
- **Course validation:** Course titles have a 3-to-50-character range, credits are constrained to 0 through 5, and optional image uploads must use an allowed image extension and be no larger than 5 MB.
- **Instructor and department constraints:** Instructor hire dates are required and range-checked. Department updates use a row-version token and handle concurrency conflicts by reloading database values.
- **Relationship integrity:** Course assignments associate instructors with courses through the join entity; office assignments are one-to-one; student enrollments join students and courses.
- **Transactions and side effects:** EF Core saves each database operation. MSMQ notification publication occurs after the database save, with no distributed transaction or compensating action.
- **Authorization and audit:** No global authorization filter or role-based checks are active. Entity changes generate notifications, while the application does not identify a separate authorization or audit subsystem.

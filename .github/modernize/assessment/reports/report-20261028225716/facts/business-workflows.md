# Core Business Workflows

ContosoUniversity supports the administration of students, instructors, courses, departments, and enrollment data. Record changes can also produce operational notifications for the application's notification dashboard.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | Student Management | A person enrolled at the university | Student enrollments link to courses |
| Instructor | Faculty Management | A person who teaches and may administer a department | Instructors teach courses and may have an office assignment |
| Course | Course Management | A course offered by a department | Courses have enrollments and instructor assignments |
| Enrollment | Enrollment Management | A student's registration in a course, with an optional grade | Connects one student to one course |
| Department | Academic Organization | An academic department with an optional instructor administrator | Departments offer courses |
| CourseAssignment | Faculty Assignments | Assignment of an instructor to a course | Connects instructors and courses |
| OfficeAssignment | Faculty Assignments | An instructor's office location | One-to-one with an instructor |
| Notification | Notifications | A record describing a create, update, or delete event | Refers to the changed entity by type and identifier |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student and academic administration | Student, Instructor, Course, Enrollment, Department, CourseAssignment, OfficeAssignment, Notification | SQL Server LocalDB and MSMQ |

The application is a single deployable service. Domain records are stored in the shared EF Core context; there are no cross-service ownership or service-to-service data exchanges.

## Primary Workflows

### Workflow 1: Maintain a student record

1. A user opens the student list or submits a create, edit, or delete form.
2. `StudentsController` validates the posted model and performs the operation through `SchoolContext`.
3. A successful create, update, or delete saves the change and publishes a notification.
4. The list supports sorting, search, pagination, and enrollment statistics.

### Workflow 2: Maintain courses and teaching materials

1. A user submits course details and may attach a teaching-material image.
2. `CoursesController` checks the supplied filename extension and upload size, then stores accepted uploads in the application upload directory.
3. The course is added or updated through `SchoolContext`; a successful change produces an MSMQ notification.
4. Course deletion removes an associated stored image before deleting the course record.

### Workflow 3: Assign instructors to courses

1. An administrator selects courses while creating or editing an instructor.
2. `InstructorsController` maps selected course identifiers to `CourseAssignment` records.
3. The context saves the instructor and assignment changes, then sends a notification after a successful operation.

## Cross-Service Data Flows

No cross-service data aggregation is implemented. Controllers read and write a shared database through `SchoolContext`; `NotificationService` sends change messages to MSMQ. The notification dashboard drains up to ten queued messages per request, and there is no downstream service fallback.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant User as "Administrator"
    participant MVC as "CoursesController"
    participant Context as "SchoolContext"
    participant Database as "LocalDB"
    participant Notify as "NotificationService"
    participant Queue as "MSMQ Queue"

    User->>MVC: Submit course details and optional image
    MVC->>MVC: Check model validity and upload extension and size
    alt Input accepted
        MVC->>Context: Add or update course
        Context->>Database: Save course record
        Database-->>Context: Save completed
        Context-->>MVC: Operation succeeded
        MVC->>Notify: Publish course change
        Notify->>Queue: Send notification message
        Queue-->>Notify: Message accepted
        MVC-->>User: Redirect to course list
    else Input rejected
        MVC-->>User: Re-render form with validation errors
    end
```

## Business Rules & Decision Logic

- Student and instructor names are required and limited to 50 characters; enrollment and hire dates are constrained by model validation.
- Course titles are length-limited, credits are in the range 0 to 5, and departments have a required bounded name and budget.
- Course teaching-material uploads are limited to a 5 MB size and selected image filename extensions.
- Instructor-course assignments are represented by `CourseAssignment`; department administrators and instructor offices are optional relationships.
- Successful student, course, instructor, and department create/update/delete actions send a notification; notification queue failures are handled without cancelling the main operation.
- Department edits handle EF concurrency conflicts using the row-version value and display conflicting database values.
- Database initialization creates the schema and seeds initial school records if the student table is empty.

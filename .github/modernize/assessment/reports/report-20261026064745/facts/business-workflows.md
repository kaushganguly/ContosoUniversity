# Core Business Workflows

ContosoUniversity supports academic administration for a university, including management of students, instructors, courses, departments, and enrollments. Staff-facing operations are performed through MVC pages, with entity-change notifications sent to an administrative queue.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | ContosoUniversity / Student Management | Represents a person enrolled at the university | Extends Person; has course Enrollment records |
| Instructor | ContosoUniversity / Instruction | Represents teaching staff | Extends Person; assigned to Courses; may have an OfficeAssignment; may administer Departments |
| Course | ContosoUniversity / Curriculum | Represents an offered course | Belongs to a Department; has Enrollments and Instructor assignments |
| Department | ContosoUniversity / Academic Organization | Groups courses and has an optional instructor administrator | Offers Courses and references an Instructor administrator |
| Enrollment | ContosoUniversity / Student Management | Associates a Student with a Course and records an optional grade | Joins Student and Course |
| CourseAssignment | ContosoUniversity / Instruction | Associates Instructors with Courses | Joins Instructor and Course |
| OfficeAssignment | ContosoUniversity / Instruction | Represents an instructor office location | Optional one-to-one relationship with Instructor |
| Notification | ContosoUniversity / Administration | Describes an entity create, update, or delete event | Refers to an entity by type and identifier; delivered through MSMQ |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student Management, Instruction, Curriculum, Academic Organization, Administration | Student, Person, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | SQL Server LocalDB and MSMQ |

All contexts are in one application and share one database. Domain data is not exchanged across separately deployed services.

## Primary Workflows

### Workflow 1: Student management and notification

1. A staff user opens the student form and submits student details.
2. `StudentsController` validates the model and ensures the enrollment date is within the supported SQL Server date range.
3. On a valid create or update, the controller saves the student through `SchoolContext`; delete removes the student record.
4. After a successful data change, the controller requests a notification containing the entity type, identifier, operation, and display text.
5. `NotificationService` sends a serialized message to MSMQ. A queue failure is logged and does not reverse the completed student change.

Student list requests support search, last-name/date sorting, and pagination in groups of 10. Student detail views include related enrollment and course information.

### Workflow 2: Course management and teaching materials

1. A staff user selects a department and optionally uploads an image when creating or editing a course.
2. The controller validates the model, accepts only `.jpg`, `.jpeg`, `.png`, `.gif`, and `.bmp` extensions, and enforces a 5 MB image limit.
3. An accepted image is saved under `Uploads/TeachingMaterials` using a generated filename, and its relative path is stored with the course.
4. The course record is saved and an entity-change notification is queued.
5. When deleting a course, the controller attempts to remove its associated image but logs file deletion errors without preventing the course deletion.

### Workflow 3: Instructor assignments and department administration

1. An instructor create or edit operation can include a set of selected course IDs.
2. The controller creates or reconciles the `CourseAssignment` links with the selected courses.
3. A blank office location removes the instructor's office assignment.
4. On instructor deletion, the controller clears a department administrator reference to that instructor before saving.
5. Successful instructor changes generate a notification.

### Workflow 4: Notification dashboard

1. The dashboard requests notifications from `NotificationsController`.
2. The service receives queued messages with a one-second timeout and returns at most 10 notifications per request.
3. Queue receive consumes the messages; `MarkAsRead` currently does not update a database record or message state.

## Cross-Service Data Flows

No cross-service data composition exists. Controllers access school data through a shared EF Core context. Entity changes are sent one way from the web application to MSMQ; the dashboard consumes queue messages directly. If sending fails, the main data operation remains successful but no notification is available. There is no retry or dead-letter behavior in application code.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff User"
    participant Controller as "StudentsController"
    participant Context as "SchoolContext"
    participant Database as "School Database"
    participant Notification as "NotificationService"
    participant Queue as "MSMQ"

    Staff->>Controller: Submit new student
    Controller->>Controller: Validate student and enrollment date
    alt Valid student information
        Controller->>Context: Add student and save
        Context->>Database: Persist student
        Database-->>Context: Student saved
        Context-->>Controller: Return student identifier
        Controller->>Notification: Describe student creation
        Notification->>Queue: Enqueue notification
        alt Queue available
            Queue-->>Notification: Accept message
            Notification-->>Controller: Continue without blocking
        else Queue unavailable
            Notification-->>Notification: Log failure; do not undo student
            Notification-->>Controller: Continue without notification
        end
        Controller-->>Staff: Redirect to student list
    else Invalid student information
        Controller-->>Staff: Return form with validation errors
    end
```

## Business Rules & Decision Logic

- Person first and last names are required and limited to 50 characters.
- Student enrollment dates and instructor hire dates are required and constrained to the SQL Server `datetime` range; student controller actions also reject the default date.
- Course titles are 3–50 characters and credits are limited to 0–5.
- Course teaching-material images are restricted by extension and a 5 MB application limit.
- A department may have an optional instructor administrator; deleting an instructor clears that department reference.
- Instructors can be assigned to multiple courses through `CourseAssignment`; editing assignments adds selected courses and removes deselected courses.
- Department updates use a row-version concurrency token and display current database values when a concurrent edit is detected.
- Entity-change messages are side effects; notification errors do not roll back successful entity changes. No transaction spanning the database and MSMQ is implemented.
- MVC form posts that modify data include anti-forgery validation. No global authorization rule is enabled in the MVC filter configuration.

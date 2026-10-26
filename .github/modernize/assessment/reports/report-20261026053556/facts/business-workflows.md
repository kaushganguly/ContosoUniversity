# Core Business Workflows

ContosoUniversity supports academic administration by maintaining student records, course catalogs, instructor assignments, departments, and enrollment records. Important create/update/delete operations also emit notifications for administrators.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Person | University People | Shared identity record for students and instructors | Specialized as Student or Instructor |
| Student | Student Management | Learner whose enrollment and course progress are tracked | Has enrollments |
| Instructor | Faculty Management | Faculty member who teaches courses and may administer a department | Teaches courses; may have an office; may administer departments |
| Course | Curriculum Management | Course offered by an academic department | Belongs to a department; has instructors and student enrollments |
| Enrollment | Student Management | Associates a student with a course and optional grade | Links Student and Course |
| Department | Academic Organization | Academic unit with budget, start date, and administrator | Offers courses; may be administered by an Instructor |
| CourseAssignment | Faculty Management | Instructor-to-course teaching assignment | Links Instructor and Course |
| OfficeAssignment | Faculty Management | Office location assigned to an instructor | One-to-one with Instructor |
| Notification | Administration | Record/message describing an entity lifecycle change | Refers to entity type and identifier |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student, Curriculum, Faculty, and Department administration | All listed entities | SQL Server LocalDB and MSMQ; data is shared inside the single application |

## Primary Workflows

### Workflow 1: Register a student

1. Staff submits the student form; the controller checks model validation and enrollment-date range.
2. If valid, the controller inserts the Student into the database and saves the change.
3. The controller sends a Student-created notification through the base controller and notification service.
4. The user is redirected to the student list. Notification failure is logged to debug output and does not roll back the student record.

### Workflow 2: Maintain a course and teaching material

1. Staff submits course details and, optionally, a teaching-material image.
2. The controller checks course model validity and the upload extension and 5 MB size limit.
3. The course is saved; if supplied, the image is stored under the application upload directory.
4. A course-created or updated notification is sent. Database updates and file operations are not wrapped in a cross-resource transaction.

### Workflow 3: View and acknowledge notifications

1. An administrator opens the notifications view, which requests pending notifications.
2. The notification controller receives messages from MSMQ until none remain or ten have been collected.
3. Acknowledgement calls the mark-read action. The current service method is a stub and does not persist read state.

## Cross-Service Data Flows

There are no separately deployed business services or cross-service aggregation flows. Controllers share one database context and the NotificationService sends event-like messages to the local MSMQ queue. Notifications are sent after the principal database save; queue failures are swallowed, so record state may persist without a corresponding notification.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "University Staff"
    participant MVC as "Student Controller"
    participant DB as "SchoolContext and Database"
    participant Service as "NotificationService"
    participant Queue as "MSMQ Queue"
    Staff->>MVC: Submit student record
    MVC->>MVC: Validate required fields and enrollment date
    alt Input is valid
        MVC->>DB: Add student and save
        DB-->>MVC: Student ID assigned
        MVC->>Service: Send Student created event
        Service-->>Queue: Enqueue notification
        alt Queue accepts notification
            Queue-->>Service: Accepted
        else Queue unavailable
            Service-->>MVC: Error is logged and suppressed
        end
        MVC-->>Staff: Redirect to student list
    else Validation fails
        MVC-->>Staff: Re-display student form with validation errors
    end
```

## Business Rules & Decision Logic

- Student names and enrollment dates are required; the controller rejects default dates and dates outside SQL Server's supported `datetime` range.
- Course title length and credit range are constrained by model annotations; image uploads are limited to common image extensions and 5 MB.
- Department and course/instructor/student relationships are persisted using EF Core mappings; Student and Instructor share a Person table discriminator.
- CourseAssignment uses a composite key, and OfficeAssignment is one-to-one with Instructor.
- Student updates and deletes catch persistence errors and report user-safe messages; notification events are best-effort.
- No business role/ownership authorization logic or multi-service transaction/saga was identified.

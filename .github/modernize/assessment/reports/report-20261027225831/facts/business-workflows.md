# Core Business Workflows

ContosoUniversity supports school administration: staff maintain students, courses, instructors, and departments, and track student course enrollments. Changes to managed records can produce notifications for the notification dashboard.

## Domain Entities

| Entity | Service / Bounded Context | Description | Key Relationships |
|---|---|---|---|
| Student | ContosoUniversity / Student Management | A person enrolled at the university | Has course enrollments |
| Instructor | ContosoUniversity / Faculty Management | A faculty member who teaches courses and may administer a department | Teaches courses and may have an office assignment |
| Course | ContosoUniversity / Course Management | A course offered by a department | Belongs to a department, has enrollments, and is assigned to instructors |
| Department | ContosoUniversity / Academic Organization | An academic unit that manages courses and may have an instructor administrator | Contains courses and may reference an instructor administrator |
| Enrollment | ContosoUniversity / Student Management | A student's registration in a course, optionally with a grade | Connects a student and a course |
| CourseAssignment | ContosoUniversity / Faculty Management | An instructor's assignment to teach a course | Connects an instructor and a course |
| OfficeAssignment | ContosoUniversity / Faculty Management | An instructor's office location | Associated one-to-one with an instructor |
| Notification | ContosoUniversity / Notifications | A record of a create, update, or delete event | Describes an affected entity; notifications are also sent through MSMQ |

## Service-to-Domain Mapping

| Service | Domain Context | Owned Entities | External Dependencies |
|---|---|---|---|
| ContosoUniversity | Student, course, faculty, department, and notification management | All listed domain entities | SQL Server LocalDB and MSMQ |

All domain contexts are implemented within the same application and share the same data context. There are no independent service boundaries or cross-service data exchanges.

## Primary Workflows

### Workflow 1: Register a Student

1. A staff member submits the student form.
2. The application validates the submitted model, including enrollment date requirements.
3. If valid, the student is saved to the school database.
4. The application creates a notification describing the new student and sends it to the notification queue.
5. The user is redirected to the student list. If the save fails, the form is returned with an error.

### Workflow 2: Assign Faculty to Courses

1. A staff member selects an instructor and one or more courses.
2. The application saves the instructor and related course assignments.
3. Updated assignment information is used by instructor and course views.

### Workflow 3: Initialize the School Dataset

1. Application startup ensures the database exists.
2. If students already exist, initialization stops without reseeding.
3. Otherwise, the application seeds sample students, instructors, departments, courses, offices, course assignments, and enrollments.

## Cross-Service Data Flows

No cross-service composition or aggregation is implemented. Controllers coordinate application actions against one shared data context; notification events are sent through MSMQ, but there are no other application services to call and no cross-service fallback behavior.

## Business Workflow Sequence

```mermaid
sequenceDiagram
    participant Staff as "Staff Member"
    participant Controller as "Student Management"
    participant Rules as "Student Rules"
    participant Database as "School Database"
    participant Notification as "Notification Service"
    participant Queue as "Message Queue"

    Staff->>Controller: Submit new student
    Controller->>Rules: Validate student data
    alt Student data is valid
        Rules-->>Controller: Validation passed
        Controller->>Database: Save student
        Database-->>Controller: Student saved
        Controller->>Notification: Describe student creation
        Notification->>Queue: Send notification message
        Queue-->>Notification: Message accepted
        Controller-->>Staff: Redirect to student list
    else Student data is invalid
        Rules-->>Controller: Validation errors
        Controller-->>Staff: Return form with errors
    end
```

## Business Rules & Decision Logic

- Student enrollment dates and instructor hire dates are constrained to valid SQL Server date ranges; model validation also requires key names and date fields.
- Course titles and credits and department names have declared length/range validation rules.
- Course assignments connect instructors to courses; enrollment records connect students to courses and may carry an optional grade.
- Application startup seeds the sample dataset only when the student set is empty.
- Student, instructor, course, and department operations use database persistence; entity changes can trigger best-effort notifications.
- No explicit transaction workflow, compensating action, audit trail, or role-based business authorization was identified in the traced workflows.

# Data Architecture & Persistence Layer

ContosoUniversity persists its school-management records in SQL Server LocalDB through EF Core. Its model includes students, instructors, courses, departments, enrollment and assignment relationships, plus a notification entity.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default | Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection` in Web.config; integrated security | None detected; startup calls `EnsureCreated` |

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Enrollment, Department, OfficeAssignment, CourseAssignment, Notification | EF Core 3.1.32 | None detected | A single `SchoolContext` maps the application entities; notification delivery also uses MSMQ |

## Entity Model

```mermaid
erDiagram
    Department ||--o{ Course : "offers"
    Course ||--o{ Enrollment : "has"
    Student ||--o{ Enrollment : "takes"
    Instructor ||--o{ CourseAssignment : "teaches"
    Course ||--o{ CourseAssignment : "assigned"
    Instructor ||--o| OfficeAssignment : "has office"
    Instructor o|--o{ Department : "administers"

    Student {
        int ID PK "TPH Person record"
        date EnrollmentDate
    }
    Instructor {
        int ID PK "TPH Person record"
        date HireDate
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        int InstructorID FK
        bytes RowVersion
    }
    Course {
        int CourseID PK
        string Title
        int DepartmentID FK
    }
    Enrollment {
        int EnrollmentID PK
        int CourseID FK
        int StudentID FK
        string Grade
    }
    CourseAssignment {
        int CourseID PK "composite key; FK to Course"
        int InstructorID PK "composite key; FK to Instructor"
    }
    OfficeAssignment {
        int InstructorID PK "also references Instructor"
        string Location
    }
    Notification {
        int Id PK
        string EntityType
        string EntityId
        string Operation
        datetime CreatedAt
    }
```

`Person` is mapped using table-per-hierarchy inheritance with `Student` and `Instructor` discriminator values. The `CourseAssignment` join uses a composite key; `OfficeAssignment` shares its instructor key.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None | None | Controllers query and update `SchoolContext` DbSets directly; no repository interfaces or custom query classes were found |

## Caching Strategy

No application caching provider, cache configuration, or cache-aside/read-through strategy was found.

## Data Ownership Boundaries

All domain entities are managed in one LocalDB database through `SchoolContext`; no service-specific database boundary or cross-service database access exists. MSMQ is used for notification delivery, while there are no REST-based data exchanges or CQRS read/write stores.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person (including Student and Instructor) | First and last names | PII | No field-level masking or application-specific encryption-at-rest configuration found |
| Notification | CreatedBy | Potential identifier | No field-level masking or application-specific encryption-at-rest configuration found |
| Course, Enrollment, Department, OfficeAssignment, CourseAssignment | No additional sensitive fields identified | None identified | Not applicable |

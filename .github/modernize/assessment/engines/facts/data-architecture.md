# Data Architecture & Persistence Layer

The data layer contains university people, courses, departments, enrollment records, and notifications persisted through EF Core in one SQL Server LocalDB database. The model uses a `SchoolContext` with explicit relationships and table-per-hierarchy inheritance for people.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default | Microsoft.Data.SqlClient 2.1.4 | LocalDB instance; integrated Windows authentication | No migration tool configured; application startup initializes and seeds the database |

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, CourseAssignment, Department, Enrollment, OfficeAssignment, Notification | EF Core 3.1.32 | None identified | One application and one database; Student and Instructor are Person discriminator values |

## Entity Model

```mermaid
erDiagram
    Department ||--o{ Course : "offers"
    Department }o--o| Instructor : "administers"
    Course ||--o{ Enrollment : "has"
    Student ||--o{ Enrollment : "takes"
    Course ||--o{ CourseAssignment : "assigned through"
    Instructor ||--o{ CourseAssignment : "teaches through"
    Instructor ||--o| OfficeAssignment : "has"

    Person {
        int Id PK
        string LastName
        string FirstMidName
        string Discriminator
    }
    Student {
        int Id PK "Person subtype"
        datetime EnrollmentDate
    }
    Instructor {
        int Id PK "Person subtype"
        datetime HireDate
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        datetime StartDate
        int InstructorID FK
        bytes RowVersion
    }
    Course {
        int CourseID PK
        string Title
        int Credits
        int DepartmentID FK
        string TeachingMaterialImagePath
    }
    Enrollment {
        int EnrollmentID PK
        int CourseID FK
        int StudentID FK
        string Grade
    }
    CourseAssignment {
        int CourseID PK "FK to Course"
        int InstructorID PK "FK to Instructor"
    }
    OfficeAssignment {
        int InstructorID PK "also FK to Instructor"
        string Location
    }
    Notification {
        int Id PK
        string EntityType
        string EntityId
        string Operation
        datetime CreatedAt
        string CreatedBy
        bool IsRead
    }
```

`Student` and `Instructor` are logical subtypes sharing the `Person` table through a discriminator; they are shown separately in the diagram to make their domain relationships legible. The model uses a composite key for `CourseAssignment` and a shared-primary-key one-to-one relationship for `OfficeAssignment`. `Notification` is mapped by `SchoolContext`; notification delivery also uses MSMQ.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None; controllers use `SchoolContext` directly | `StudentsController.Index` LINQ filter/order/page; `InstructorsController.Index` loads instructors, courses, and enrollments | Search and sort students; build instructor detail views |
| ContosoUniversity | `SchoolContext` (`Data/SchoolContext.cs`) | `DbSet` queries, `Find`, `Add`, `Remove`, `SaveChanges` | Standard EF Core access; no custom repository interface or raw SQL query method was identified |

## Caching Strategy

No active cache usage, cache provider configuration, cache regions, or cache TTL was identified in the application code. Microsoft.Extensions.Caching packages are declared but are not configured or used by the application.

## Data Ownership Boundaries

All university records are owned by the ContosoUniversity application and stored in one SQL Server LocalDB database. There are no separate service databases or cross-service database access patterns. MVC controllers issue EF Core queries directly, and `NotificationService` publishes entity-change messages to MSMQ rather than invoking another application service. The application does not implement CQRS or a separate read model.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names, enrollment date, hire date | PII and education-related records | No field-level masking or application-level encryption identified; database-at-rest encryption is not configured in the project |
| Department / Course / Enrollment | Course enrollment and grade associations | Education-related records | No field-level masking or application-level encryption identified |
| Notification | Entity identifiers, change descriptions, creator label | Internal operational data | No masking or encryption identified |

No payment-card or health-record fields were identified in the entity model.

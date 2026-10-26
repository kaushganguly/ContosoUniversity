# Data Architecture & Persistence Layer

The data layer contains the school domain model and a notification entity, persisted through EF Core 3.1.32 to a single SQL Server LocalDB database. No repository abstraction or application caching layer is present.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default runtime; no environment-specific database profile found | EF Core SQL Server provider 3.1.32 / Microsoft.Data.SqlClient 2.1.4 | LocalDB `MSSQLLocalDB`, database `ContosoUniversityNoAuthEFCore`, integrated security | No migrations detected; `EnsureCreated` is used |

`DbInitializer` creates the database if needed and seeds sample students, instructors, departments, courses, office assignments, course assignments, and enrollments when no students exist. Schema changes are not applied through a versioned migration process. See `configuration-inventory.md` for raw configuration values.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | EF Core 3.1.32 | None | All entities share one database; notifications are currently sent through MSMQ rather than saved by `NotificationService` |

## Entity Model

```mermaid
erDiagram
    Person ||--o| Student : "specialized as"
    Person ||--o| Instructor : "specialized as"
    Student ||--o{ Enrollment : "has"
    Course ||--o{ Enrollment : "includes"
    Instructor ||--o| OfficeAssignment : "has"
    Course ||--o{ CourseAssignment : "assigned through"
    Instructor ||--o{ CourseAssignment : "assigned through"
    Instructor o|--o{ Department : "administers"
    Department ||--o{ Course : "offers"

    Person {
        int ID PK
        string LastName
        string FirstMidName
        string Discriminator
    }
    Student {
        int ID PK "inherited from Person"
        datetime EnrollmentDate
    }
    Instructor {
        int ID PK "inherited from Person"
        datetime HireDate
    }
    Course {
        int CourseID PK
        string Title
        int Credits
        int DepartmentID FK
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        int InstructorID FK
        bytes RowVersion
    }
    Enrollment {
        int EnrollmentID PK
        int CourseID FK
        int StudentID FK
        string Grade
    }
    CourseAssignment {
        int CourseID PK "also FK to Course"
        int InstructorID PK "also FK to Instructor"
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
        bool IsRead
    }
```

`Person`, `Student`, and `Instructor` use table-per-hierarchy inheritance in the `Person` table with a discriminator. `CourseAssignment` has a composite key; `OfficeAssignment` shares the instructor key. `Notification` is modeled in the context, but the notification service currently transports serialized messages through MSMQ and does not write those messages to the database.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | No repository classes or interfaces detected | Controllers query `SchoolContext` `DbSet` properties with LINQ; `DbInitializer.Initialize` performs seed queries and inserts | Data access is coupled directly to MVC controllers and the startup initializer |

## Caching Strategy

No application, query-result, or distributed cache implementation was detected. EF Core's in-memory change tracking is scoped to each `SchoolContext`; it is not a shared application cache.

## Data Ownership Boundaries

All school domains are stored in a shared SQL Server LocalDB database owned by the single web application. Controllers read and write domain entities directly through the shared context; there are no separate service databases, cross-service APIs, CQRS read stores, or repository boundaries. MSMQ is an additional notification transport and does not currently provide a persisted notification record lifecycle.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names; student enrollment and instructor employment dates | PII | Integrated database authentication is configured; no field-level masking or encryption configuration found |
| Department | Administrator relationship and budget | None / Internal business data | No field-level controls found |
| Course / Enrollment | Course enrollment and grade | Education records; potentially sensitive student information | No field-level masking or application-level encryption found |
| Notification | Entity identifiers, operation, message, creator, timestamp | Potentially PII depending on entity; message metadata | Queue access is configured by application code; no field-level masking found |


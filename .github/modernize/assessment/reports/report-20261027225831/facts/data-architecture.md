# Data Architecture & Persistence Layer

The application has a single SQL Server LocalDB data store accessed through EF Core 3.1.32. The EF model includes school records, a shared Person hierarchy, and notification records.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Single configured environment | EF Core SQL Server provider 3.1.32 and Microsoft.Data.SqlClient 2.1.4 | Integrated security; configured in Web.config | No migration tool detected; startup calls `EnsureCreated` and seeds data |

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | EF Core 3.1.32 | None detected | One application and database context own all data |

## Entity Model

```mermaid
erDiagram
    Person ||--o| Student : "subtype"
    Person ||--o| Instructor : "subtype"
    Department ||--o{ Course : "contains"
    Instructor ||--o| Department : "administers"
    Instructor ||--o| OfficeAssignment : "has office"
    Course ||--o{ Enrollment : "has enrollments"
    Student ||--o{ Enrollment : "has enrollments"
    Instructor ||--o{ CourseAssignment : "teaches"
    Course ||--o{ CourseAssignment : "assigned instructors"

    Person {
        int ID PK
        string LastName
        string FirstMidName
    }
    Student {
        int ID PK "also shares key with Person"
        datetime EnrollmentDate
    }
    Instructor {
        int ID PK "also shares key with Person"
        datetime HireDate
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        int InstructorID FK
    }
    Course {
        int CourseID PK
        string Title
        int Credits
        int DepartmentID FK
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
        string CreatedBy
        boolean IsRead
    }
```

The entity classes are in `Models/`; `Data/SchoolContext.cs` defines the context and relationship mappings. Person inheritance uses table-per-hierarchy; CourseAssignment uses a composite key and OfficeAssignment has a shared instructor key. Notifications are also sent through MSMQ as serialized messages.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None detected; controllers use `SchoolContext` DbSets directly | LINQ queries in controllers, `SaveChanges` | Read and update school records without a repository abstraction |

## Caching Strategy

No application-level or query-result cache was detected.

## Data Ownership Boundaries

All entities are owned by one application and persisted through the same SQL Server LocalDB database and EF Core context. There are no separate service databases, cross-service reads, or CQRS boundaries. `NotificationService` uses MSMQ for transport, while EF Core also defines a `Notifications` DbSet; no persisted outbox pattern was identified.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person | FirstMidName, LastName | PII | No field-level encryption or masking was identified; database access controls depend on deployment configuration |
| Student | Inherited name fields and EnrollmentDate | PII | No field-level encryption or masking was identified; database access controls depend on deployment configuration |
| Instructor | Inherited name fields and HireDate | PII | No field-level encryption or masking was identified; database access controls depend on deployment configuration |
| Department, Course, Enrollment, CourseAssignment, OfficeAssignment | School administration and academic information | None | No field-level encryption or masking was identified |
| Notification | CreatedBy and message content may include user or entity information | PII may be present | No field-level encryption or masking was identified |

No PHI or PCI fields were identified in the entity model.

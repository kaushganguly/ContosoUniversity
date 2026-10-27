# Data Architecture & Persistence Layer

The application has nine EF Core entity types and uses a single SQL Server LocalDB database through `SchoolContext`. Entity Framework Core 3.1.32 provides the ORM and the application uses code-based initialization and seed data.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Single Web.config configuration | Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection`; integrated Windows security | No migration tool identified; `DbInitializer` creates and seeds the database |

`Global.asax` initializes the database at application startup. `DbInitializer` creates the database if needed and seeds example academic records; README documentation states that model changes may recreate the sample database. No separate dev/production database profiles were found.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | EF Core 3.1 | None identified | One shared database and one `SchoolContext` |
| MSMQ notification channel | Serialized notification messages | MSMQ formatter and Newtonsoft.Json | Not applicable | Queue is used for transient message delivery; a `Notification` DbSet is also mapped by the context |

## Entity Model

```mermaid
erDiagram
    Department ||--o{ Course : "offers"
    Person o|--o{ Department : "administers"
    Course ||--o{ Enrollment : "has"
    Person ||--o{ Enrollment : "student enrollments"
    Course ||--o{ CourseAssignment : "assigned to instructors"
    Person ||--o{ CourseAssignment : "teaches"
    Person ||--o| OfficeAssignment : "has office"

    Person {
        int ID PK
        string LastName
        string FirstName
        string Discriminator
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
        int Credits
        int DepartmentID FK
    }
    Enrollment {
        int EnrollmentID PK
        int CourseID FK
        int StudentID FK
        int Grade
    }
    CourseAssignment {
        int CourseID PK "also FK to Course"
        int InstructorID PK "also FK to Person"
    }
    OfficeAssignment {
        int InstructorID PK "also FK to Person"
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

`Person` is mapped using table-per-hierarchy inheritance; `Student` and `Instructor` are represented by discriminator values in the shared Person table. The mapped entity classes are `Person`, `Student`, `Instructor`, `Department`, `Course`, `Enrollment`, `CourseAssignment`, `OfficeAssignment`, and `Notification`. No transaction-scope annotations or separate repository interfaces were identified.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | `SchoolContext` (`Data/SchoolContext.cs`) | `OnModelCreating` | Configures TPH inheritance, course assignment composite key, and instructor-office relationship |
| ContosoUniversity | `DbInitializer` (`Data/DbInitializer.cs`) | `Initialize(SchoolContext)` | Creates and seeds example school records |

Controllers issue LINQ queries directly against `DbSet` properties; no custom repository interfaces or methods were found.

## Caching Strategy

No application-level cache provider or explicit caching policy was identified. The application uses database queries on request paths without a repository or cache-aside layer.

## Data Ownership Boundaries

The web application uses a single shared LocalDB database; the data is not isolated by service or schema. Controllers access the shared `SchoolContext` directly. MSMQ is used for notification delivery, while the `Notification` type is also included in the EF model. No CQRS separation or cross-service database access exists in this single-application repository.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names; student enrollment and instructor hire dates | PII | No field-level masking or application-configured encryption-at-rest was identified |
| Department | Department budget | Internal business data | No field-level masking or application-configured encryption-at-rest was identified |
| Notification | Creator and entity identifiers in message content | Potentially identifying operational data | No field-level masking identified |

No health or payment-card fields were identified in the entity model.

# Data Architecture & Persistence Layer

ContosoUniversity uses Entity Framework Core 3.1.32 with one SQL Server LocalDB database. Its school domain includes shared-person, course, department, enrollment, assignment, office, and notification entities.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default local configuration | Microsoft.EntityFrameworkCore.SqlServer 3.1.32 / Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection` from `Web.config`; Windows integrated security | No migrations found; schema creation uses EF Core `EnsureCreated` |

`DbInitializer` seeds records when the student table is empty. No separate database profiles or external migration scripts were found.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Enrollment, Department, OfficeAssignment, CourseAssignment, Notification | EF Core 3.1.32 | None identified | One shared database; `Student` and `Instructor` are Person TPH types |

## Entity Model

```mermaid
erDiagram
    Person ||--o{ Enrollment : "student enrolls"
    Course ||--o{ Enrollment : "course has enrollments"
    Department ||--o{ Course : "offers"
    Instructor ||--o{ CourseAssignment : "teaches through"
    Course ||--o{ CourseAssignment : "assigned through"
    Instructor ||--o| OfficeAssignment : "has office"
    Instructor o|--o{ Department : "administers"
    Person {
        int ID PK
        string LastName
        string FirstMidName
    }
    Student {
        int ID PK "shared Person key"
        datetime EnrollmentDate
    }
    Instructor {
        int ID PK "shared Person key"
        datetime HireDate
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
    Department {
        int DepartmentID PK
        string Name
        int InstructorID FK "optional administrator"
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
        datetime CreatedAt
    }
```

The `Person` hierarchy is mapped using table-per-hierarchy with Student and Instructor discriminator values. CourseAssignment uses a composite key, while OfficeAssignment uses InstructorID as a shared primary/foreign key. The model configures relationships in `SchoolContext.OnModelCreating`; no explicit transaction scope or repository abstraction was found.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None declared | Controller LINQ queries through `SchoolContext` DbSets | Queries and updates are issued directly from controllers; no repository interface or custom repository methods were found |

## Caching Strategy

No application cache provider, cache annotations, cache regions, or explicit cache configuration was identified.

## Data Ownership Boundaries

All domain data is stored in the same SQL Server LocalDB database and accessed by the single ContosoUniversity application through `SchoolContext`. There are no service-specific databases, cross-service API reads, or CQRS boundaries. The application writes to MSMQ for notifications, but the queue is a transport and not the authoritative store for school records.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names; student and employment dates | PII and education records | No field-level encryption, masking, or application-level access controls identified |
| Department / Course / Enrollment | Academic enrollment and grade information | Education records | No masking or field-level controls identified |
| Notification | Entity identifiers and actor name | PII may be present | No encryption or masking identified |

No health or payment-card data was identified in the entity model. The database connection uses Windows integrated security, but no application-level encryption-at-rest configuration was found.

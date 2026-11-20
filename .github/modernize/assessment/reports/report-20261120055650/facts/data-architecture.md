# Data Architecture & Persistence Layer

The data layer uses one SQL Server LocalDB database accessed through EF Core 3.1.32. The model covers school administration, enrollment, and notifications, with seven principal entity types and table-per-hierarchy inheritance for people.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default | Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection` in `Web.config`; integrated security | None detected; startup uses EF Core `EnsureCreated` |

The application seeds initial records programmatically through `DbInitializer` when the application starts.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, CourseAssignment, Department, Enrollment, OfficeAssignment, Notification | EF Core 3.1.32 | None detected | One application and shared database; Person uses table-per-hierarchy inheritance for Student and Instructor |

## Entity Model

```mermaid
erDiagram
    Department ||--o{ Course : "offers"
    Course ||--o{ Enrollment : "has enrollments"
    Person ||--o{ Enrollment : "student enrolls"
    Course ||--o{ CourseAssignment : "assigned to instructor"
    Person ||--o{ CourseAssignment : "teaches course"
    Person ||--o| OfficeAssignment : "has office"
    Person o|--o{ Department : "administers"

    Person {
        int ID PK
        string LastName
        string FirstMidName
        string Discriminator
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        datetime2 StartDate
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
        datetime2 CreatedAt
        boolean IsRead
    }
```

`Person` is mapped with a discriminator for `Student` and `Instructor`. `CourseAssignment` has a composite key and links courses to instructors; `OfficeAssignment` shares its instructor key. The entity source files are under `Models/`, and mappings are configured in `Data/SchoolContext.cs`.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None; controllers use `SchoolContext` directly | LINQ queries in controllers | Lists, filters, sorts, includes related data, and updates entities through EF Core |
| ContosoUniversity | `DbInitializer` (`Data/DbInitializer.cs`) | `Initialize(SchoolContext)` | Ensures database creation and seeds sample entities |

No dedicated repository interfaces or custom SQL methods were detected.

## Caching Strategy

No application-level cache provider or cache usage was detected. The project declares `Microsoft.Extensions.Caching.Memory`, but no code uses it.

## Data Ownership Boundaries

All domain entities are stored in the same SQL Server LocalDB database and are owned by the single ContosoUniversity application. There are no service boundaries, cross-service database reads, CQRS projections, or external data stores. Controllers directly access the `SchoolContext`, so read and write operations share the same data model.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person (including Student and Instructor) | LastName, FirstMidName | PII | No field-level encryption or masking was identified |
| Department | None identified | None | Not applicable |
| Course | None identified | None | Not applicable |
| Enrollment | StudentID and Grade | Education record / personal data | No field-level encryption or masking was identified |
| Notification | CreatedBy and message text may identify a user | Potential PII | No field-level encryption or masking was identified |

No payment-card data or health information was identified.

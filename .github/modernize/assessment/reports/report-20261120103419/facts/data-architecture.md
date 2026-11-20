# Data Architecture & Persistence Layer

The application has a single EF Core persistence context for university administration data in SQL Server LocalDB. The model includes student and instructor records, courses, departments, enrollment and assignment relationships, and a notification entity.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default | Microsoft.EntityFrameworkCore.SqlServer 3.1.32 / Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection` in `Web.config`; Windows integrated security | None identified; `EnsureCreated` initializes schema |

`DbInitializer` seeds the initial sample records when no students exist. There are no migration scripts or profile-specific database configurations.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification | EF Core 3.1.32 | None | One `SchoolContext` owns all entity sets; MSMQ is used separately for notification delivery |

## Entity Model

```mermaid
erDiagram
    Person ||--o| Student : "specializes as"
    Person ||--o| Instructor : "specializes as"
    Department ||--o{ Course : "offers"
    Instructor ||--o{ Department : "administers"
    Instructor ||--o| OfficeAssignment : "has office"
    Student ||--o{ Enrollment : "takes"
    Course ||--o{ Enrollment : "contains"
    Instructor ||--o{ CourseAssignment : "teaches"
    Course ||--o{ CourseAssignment : "is assigned"
    Person {
        int ID PK
        string LastName
        string FirstMidName
    }
    Student {
        int ID PK "shared Person key; TPH discriminator"
        datetime EnrollmentDate
    }
    Instructor {
        int ID PK "shared Person key; TPH discriminator"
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
        int StudentID FK
        int CourseID FK
        string Grade
    }
    CourseAssignment {
        int InstructorID PK "composite key; FK to Instructor"
        int CourseID PK "composite key; FK to Course"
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

`Person`, `Student`, and `Instructor` use table-per-hierarchy inheritance in the `Person` table. `CourseAssignment` has an explicit composite key; `OfficeAssignment` shares its instructor key.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None; `SchoolContext` is the EF Core data manager | `DbSet` queries, `Find`, `Add`, `Remove`, `SaveChanges`, LINQ `Include`/`Where`/`OrderBy` | Controllers directly query and update the EF context; no dedicated repository interfaces or custom SQL were found |

## Caching Strategy

No application cache, distributed cache, or ORM second-level cache was identified.

## Data Ownership Boundaries

The web application uses a single shared LocalDB database and one EF Core context; there are no independently owned databases or cross-service database calls. Controllers directly access the context, and MSMQ carries notification messages outside database persistence. No CQRS or cross-service aggregation pattern was found.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names; student and instructor records | PII | Windows integrated database authentication; no field-level encryption or masking configured |
| Department / Course / Enrollment | Enrollment and grade information | Education records / potentially sensitive student information | No application-level encryption or masking configured |
| Notification | Entity identifiers, messages, and creator name | May contain PII | No field-level encryption or masking configured |

No payment-card data was detected. Encryption-at-rest is not configured in the application files.

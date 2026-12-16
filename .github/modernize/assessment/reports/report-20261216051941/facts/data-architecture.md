# Data Architecture & Persistence Layer

The application stores university administration records in one SQL Server LocalDB database through EF Core. MSMQ is also used to transport notifications, while course images are stored as files and their paths are retained with course records.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default development configuration | EF Core SQL Server provider 3.1.32 and Microsoft.Data.SqlClient 2.1.4 | `DefaultConnection` in `Web.config`; LocalDB with integrated security | None identified; startup uses `EnsureCreated()` |

`DbInitializer` seeds sample data when the student table is empty. Schema creation and seeding are initiated during application startup.

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, CourseAssignment, Department, Enrollment, OfficeAssignment, Notification | EF Core 3.1.32 | None identified | One application context owns the relational model; `Person` uses table-per-hierarchy inheritance for Student and Instructor |

## Entity Model

```mermaid
erDiagram
    Person ||--o{ Enrollment : "enrolls"
    Course ||--o{ Enrollment : "contains"
    Department ||--o{ Course : "offers"
    Person ||--o{ CourseAssignment : "teaches"
    Course ||--o{ CourseAssignment : "assigned"
    Person ||--o| OfficeAssignment : "has office"
    Person ||--o{ Department : "administers"

    Person {
        int ID PK
        string FirstName
        string LastName
        string Discriminator
        date EnrollmentDate "student subtype"
        date HireDate "instructor subtype"
    }
    Course {
        int CourseID PK
        string Title
        int Credits
        int DepartmentID FK
        string TeachingMaterialImagePath
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        date StartDate
        int InstructorID FK
        bytes RowVersion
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
        int NotificationID PK
        string EntityType
        string EntityID
        string Operation
        string Message
        date CreatedAt
        string CreatedBy
        bool IsRead
    }
```

`Person`, `Student`, and `Instructor` share the `Person` table through a discriminator. `CourseAssignment` uses a composite key and links courses to instructors; `OfficeAssignment` has a one-to-one instructor relationship. Entity source files are under `Models/`; mappings and `DbSet` declarations are in `Data/SchoolContext.cs`.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | No repository classes or interfaces identified | Controllers use `SchoolContext` `DbSet` queries, `Find`, LINQ filters, `Include`, `Add`, and `SaveChanges` | CRUD persistence is implemented directly in MVC controllers |
| ContosoUniversity | `DbInitializer` (`Data/DbInitializer.cs`) | `Initialize(SchoolContext)` | Creates the schema and inserts initial sample records |

## Caching Strategy

No application-level cache provider or cache policy was found. The packages include `Microsoft.Extensions.Caching.Memory`, but the inspected application code does not configure or use it.

## Data Ownership Boundaries

All relational entities are held in a single database owned by the ContosoUniversity application. There are no separate service databases or cross-service database calls. Controllers directly access the shared `SchoolContext`; notifications are sent through MSMQ, and course-image files reside in the application's upload directory. No CQRS or explicit transaction coordination pattern was identified.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | Names, enrollment date, hire date | PII | SQL Server integrated security is configured for the local connection; no field-level encryption or masking was identified |
| Enrollment | Student association and grade | Education record / potentially sensitive | No field-level access control or masking identified |
| Department / OfficeAssignment | Budget and office location | Internal | No field-level access control or masking identified |
| Notification | Message, creator name, entity identifiers | Potentially personal or internal | Stored in a database set and transported through MSMQ; no field-level encryption or masking identified |

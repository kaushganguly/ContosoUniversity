# Data Architecture & Persistence Layer

The application persists university records and notification state in one SQL Server LocalDB database using EF Core 3.1.32. The model contains nine principal entity classes stored in seven tables; Student and Instructor share a table-per-hierarchy Person table.

## Database Configuration

| Service/Module | DB Type | Profile | Driver | Connection | Migration Tool |
|---|---|---|---|---|---|
| ContosoUniversity | SQL Server LocalDB | Default | Microsoft.EntityFrameworkCore.SqlServer 3.1.32 / Microsoft.Data.SqlClient 2.1.4 | LocalDB `(LocalDb)\MSSQLLocalDB`, database `ContosoUniversityNoAuthEFCore`; integrated security | None detected; startup uses `EnsureCreated` and programmatic seed data |

## Data Ownership per Service

| Service | Tables Owned | ORM Framework | Caching | Notes |
|---|---|---|---|---|
| ContosoUniversity | Person, Course, Enrollment, Department, OfficeAssignment, CourseAssignment, Notification | EF Core 3.1.32 | None detected | Single application/database ownership boundary |

## Entity Model

```mermaid
erDiagram
    Student ||--o{ Enrollment : "student records"
    Course ||--o{ Enrollment : "course registrations"
    Department ||--o{ Course : "offers"
    Instructor ||--o{ CourseAssignment : "teaches"
    Course ||--o{ CourseAssignment : "assigned instructors"
    Instructor ||--o| OfficeAssignment : "has office"
    Instructor ||--o{ Department : "administers"
    Person {
        int ID PK
        string FirstName
        string LastName
        string Discriminator
    }
    Student {
        int ID PK "Person subtype"
        datetime EnrollmentDate
    }
    Instructor {
        int ID PK "Person subtype"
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
        int Grade
    }
    Department {
        int DepartmentID PK
        string Name
        decimal Budget
        int InstructorID FK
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

`Student` and `Instructor` are `Person` discriminator values in the same table; the relationship diagram depicts their shared identity as the base Person entity. Notification queue messages are separate from the persistent `Notification` DbSet/table.

## Key Repository Methods

| Service | Repository | Notable Methods | Purpose |
|---|---|---|---|
| ContosoUniversity | None defined | Controllers query DbSets through `SchoolContext` | No repository interfaces or custom repository methods detected |

## Caching Strategy

No application-level cache provider, cache annotations, distributed cache, or explicit query cache was identified. EF Core contexts are created per controller and disposed with the controller.

## Data Ownership Boundaries

The application uses one shared LocalDB database with all entity sets owned by the ContosoUniversity application. Controllers access the context directly; no inter-service data exchange, CQRS split, or database-per-service pattern is present. The MSMQ notification channel duplicates change-event messages but does not form a separate data-owning service.

### Data Classification & Sensitivity

| Entity | Sensitive Fields | Classification (PII/PHI/PCI/None) | Controls in Place |
|---|---|---|---|
| Person / Student / Instructor | First and last names; student enrollment dates; instructor hire dates | PII | No field-level encryption or masking identified |
| Department | Administrator relationship | PII link | No field-level encryption or masking identified |
| Notification | Actor name and entity references | PII (potential) | No field-level encryption or masking identified |
| Course, Enrollment | Student-course association and grades | Education record | No at-rest encryption or field-level access controls identified in application configuration |
| Other entities | None identified | None | Not applicable |




# Architecture Diagram

ContosoUniversity is a single-process university administration web application. A browser interacts with MVC controllers that use Entity Framework Core for SQL persistence and a notification service backed by MSMQ.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Browser"]
    end
    subgraph Web["Application Layer - ASP.NET MVC 5"]
        Routes["MVC Routes and Filters"]
        Controllers["MVC Controllers and Razor Views"]
        Services["Notification and Logging Services"]
        Models["Domain Models and View Models"]
    end
    subgraph Data["Persistence Layer"]
        EF["Entity Framework Core 3.1.32"]
        Context["SchoolContext"]
        SQL[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        MSMQ["Microsoft Message Queuing"]
    end
    Browser -->|"HTTP requests"| Routes
    Routes -->|"dispatch"| Controllers
    Controllers -->|"use business and notification logic"| Services
    Controllers -->|"query and update"| Context
    Context -->|"ORM operations"| EF
    EF -->|"SQL statements"| SQL
    Services -->|"send and receive notifications"| MSMQ
    Controllers -->|"render"| Models
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | Server-rendered pages and JSON notification actions |
| Runtime | .NET Framework | 4.8 | Windows-hosted application runtime |
| Persistence | Entity Framework Core | 3.1.32 | ORM and relational persistence |
| Database | SQL Server LocalDB | MSSQLLocalDB | University records and notifications |
| Messaging | MSMQ | Windows Message Queuing | Asynchronous entity-change notifications |
| UI | Razor, jQuery, Bootstrap | Razor 3.2.9; jQuery 3.7.1; Bootstrap 5.3.3 | Views and client-side interaction |

### Data Storage & External Services

SQL Server LocalDB is the primary persistent store and is accessed through `SchoolContext`. MSMQ carries notification messages; the application creates a private local queue when needed. No external web APIs, distributed cache, or separate application services were identified.

### Key Architectural Decisions

- MVC controllers directly use a shared EF Core `SchoolContext` abstraction rather than repository interfaces.
- Entity change notifications are sent through MSMQ after database operations; notification failures do not fail the main operation.
- The application initializes and seeds its database during application startup.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Home["HomeController"]
        Students["StudentsController"]
        Courses["CoursesController"]
        Departments["DepartmentsController"]
        Instructors["InstructorsController"]
        Notifications["NotificationsController"]
        Base["BaseController"]
        Views["Razor Views"]
    end
    subgraph Business["Application Services"]
        Notify["NotificationService"]
        Logging["LoggingService"]
    end
    subgraph Persistence["Data Access"]
        Factory["SchoolContextFactory"]
        Context["SchoolContext"]
        Initializer["DbInitializer"]
    end
    subgraph Infrastructure["Infrastructure"]
        DB[("SQL Server LocalDB")]
        Queue["MSMQ Queue"]
    end
    Home --> Base
    Students --> Base
    Courses --> Base
    Departments --> Base
    Instructors --> Base
    Notifications --> Base
    Base -->|"creates and disposes"| Factory
    Base -->|"notifies"| Notify
    Base -->|"renders"| Views
    Factory -->|"configures"| Context
    Context -->|"reads and writes"| DB
    Notify -->|"sends and receives"| Queue
    Initializer -->|"seeds through"| Context
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC controller | Home, about, and contact pages |
| StudentsController | Presentation | MVC controller | Student search, pagination, enrollment and CRUD workflows |
| CoursesController | Presentation | MVC controller | Course CRUD and teaching-material image uploads |
| DepartmentsController | Presentation | MVC controller | Department and administrator management |
| InstructorsController | Presentation | MVC controller | Instructor, course assignment, and enrollment views |
| NotificationsController | Presentation | MVC controller | Reads queued notifications and acknowledges read requests |
| BaseController | Presentation | MVC base controller | Creates/disposes context and notification service; emits change notifications |
| SchoolContext | Data access | EF Core DbContext | Declares entity sets, mappings, and relationships |
| SchoolContextFactory | Data access | Factory | Creates SQL Server configured contexts |
| DbInitializer | Data access | Startup initializer | Creates schema and seeds initial university data |
| NotificationService | Infrastructure | Messaging service | Sends and receives serialized notification messages using MSMQ |
| LoggingService | Infrastructure | Service | Application logging helper |

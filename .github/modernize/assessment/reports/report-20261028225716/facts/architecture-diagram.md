# Architecture Diagram

ContosoUniversity is a single ASP.NET MVC web application for managing university records. Its server-rendered UI connects to SQL Server through EF Core and uses a local MSMQ queue for change notifications.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph Application["Application Layer"]
        MVC["ASP.NET MVC 5 Controllers and Razor Views"]
        Services["Notification Service"]
        EF["EF Core 3.1.32 SchoolContext"]
    end
    subgraph Data["Data Layer"]
        SQL[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        Queue[("MSMQ Private Queue")]
    end

    Browser -->|"HTTP requests and HTML"| MVC
    MVC -->|"database operations"| EF
    EF -->|"SQL queries"| SQL
    MVC -->|"change notifications"| Services
    Services -->|"send and receive messages"| Queue
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | Server-rendered web application and routing |
| Views | Razor | 3.2.9 | Render HTML pages |
| Data access | Entity Framework Core | 3.1.32 | ORM and SQL Server access |
| Database | SQL Server LocalDB | LocalDB | Persist school data |
| Messaging | Microsoft Message Queuing | Windows component | Queue application change notifications |
| JSON | Newtonsoft.Json | 13.0.3 | Serialize notification messages |

### Data Storage & External Services

The application uses a LocalDB SQL Server database configured through `DefaultConnection`. It also sends and receives notification messages using a local MSMQ private queue; no remote APIs, cache, or other external service integrations were identified.

### Key Architectural Decisions

- Controllers use a shared `SchoolContext` abstraction backed by EF Core; entities are accessed directly through `DbSet` properties.
- `Person` subclasses use table-per-hierarchy mapping in the `Person` table.
- Change notifications are sent through MSMQ after create, update, and delete operations.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Students["StudentsController"]
        Courses["CoursesController"]
        Instructors["InstructorsController"]
        Departments["DepartmentsController"]
        Notifications["NotificationsController"]
    end
    subgraph Business["Application Services"]
        NotificationService["NotificationService"]
    end
    subgraph Persistence["Data Access"]
        Context["SchoolContext"]
        Database[("SQL Server LocalDB")]
    end
    subgraph Infrastructure["Infrastructure"]
        MSMQ[("MSMQ Private Queue")]
    end

    Students -->|"queries and updates"| Context
    Courses -->|"queries and updates"| Context
    Instructors -->|"queries and updates"| Context
    Departments -->|"queries and updates"| Context
    Courses -->|"publishes change"| NotificationService
    Instructors -->|"publishes change"| NotificationService
    Departments -->|"publishes change"| NotificationService
    Students -->|"publishes change"| NotificationService
    Notifications -->|"reads messages"| NotificationService
    Context -->|"persists entities"| Database
    NotificationService -->|"sends and receives"| MSMQ
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| StudentsController | Presentation | MVC controller | Student records, enrollment views, and statistics |
| CoursesController | Presentation | MVC controller | Course records and teaching-material image uploads |
| InstructorsController | Presentation | MVC controller | Instructor records and course assignments |
| DepartmentsController | Presentation | MVC controller | Department records and administrator assignments |
| NotificationsController | Presentation | MVC controller | Notification dashboard and JSON responses |
| NotificationService | Application Services | Service | Serializes and exchanges notification messages |
| SchoolContext | Data Access | EF Core DbContext | Maps and queries application entities |
| DbInitializer | Data Access | Initializer | Creates and seeds the database on startup |

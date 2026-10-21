# Architecture Diagram

ContosoUniversity is a single ASP.NET MVC application for managing university course and student information. Its controllers serve HTML and JSON responses, persist data through Entity Framework Core, and publish notifications through MSMQ.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph App["Application Layer - ASP.NET MVC 5"]
        MVC["MVC Controllers and Razor Views"]
        Logic["School management workflows"]
        Notify["Notification service"]
    end
    subgraph Data["Data Layer"]
        EF["Entity Framework Core 3.1"]
        DB[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        Queue[("Microsoft Message Queuing")]
    end
    Browser -->|"HTTP requests"| MVC
    MVC -->|"dispatches"| Logic
    Logic -->|"queries and updates"| EF
    EF -->|"SQL operations"| DB
    Logic -->|"publishes events"| Notify
    Notify -->|"queued notification messages"| Queue
    MVC -->|"reads pending notifications"| Queue
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | MVC routing, controllers, and Razor views |
| Runtime | .NET Framework | 4.8 | Application runtime |
| Data access | Entity Framework Core | 3.1.32 | ORM and SQL Server data access |
| Database | SQL Server LocalDB | Configured locally | University data persistence |
| Messaging | Microsoft Message Queuing | Windows component | Asynchronous notification transport |

### Data Storage & External Services

The application connects to SQL Server LocalDB through the `DefaultConnection` string in `Web.config`. It uses a local MSMQ private queue for notifications; no remote APIs, cache, or separate deployable service is declared.

### Key Architectural Decisions

- A single MVC application contains presentation, school workflows, and data access.
- `SchoolContext` is the central EF Core context; `SchoolContextFactory` creates context instances for controllers.
- Notification messages are sent asynchronously through MSMQ and read by the notification controller.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Home["HomeController"]
        Students["StudentsController"]
        Courses["CoursesController"]
        Instructors["InstructorsController"]
        Departments["DepartmentsController"]
        Notifications["NotificationsController"]
        Views["Razor Views"]
    end
    subgraph Business["Application Services"]
        Base["BaseController"]
        NotificationService["NotificationService"]
    end
    subgraph Persistence["Data Access"]
        Factory["SchoolContextFactory"]
        Context["SchoolContext"]
        Initializer["DbInitializer"]
    end
    subgraph Infrastructure["Infrastructure"]
        SQL[("SQL Server LocalDB")]
        MSMQ[("MSMQ Queue")]
    end
    Home --> Views
    Students --> Base
    Courses --> Base
    Instructors --> Base
    Departments --> Base
    Notifications --> Base
    Students -->|"uses"| Context
    Courses -->|"uses"| Context
    Instructors -->|"uses"| Context
    Departments -->|"uses"| Context
    Base --> Factory
    Factory --> Context
    Context --> SQL
    Base --> NotificationService
    NotificationService -->|"sends and receives"| MSMQ
    Notifications --> Views
    Initializer --> Context
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC controller | Serves home, about, contact, and error pages |
| StudentsController | Presentation | MVC controller | Student listing and CRUD workflows |
| CoursesController | Presentation | MVC controller | Course CRUD and teaching-material image handling |
| InstructorsController | Presentation | MVC controller | Instructor, office, and course-assignment management |
| DepartmentsController | Presentation | MVC controller | Department CRUD and administrator assignment |
| NotificationsController | Presentation | MVC controller | Notification dashboard and JSON actions |
| BaseController | Application | Controller base | Creates/disposes context and sends entity notifications |
| NotificationService | Application | Service | Writes and reads MSMQ messages |
| SchoolContextFactory | Data access | Factory | Builds SQL Server context options |
| SchoolContext | Data access | EF Core DbContext | Maps entities and relationships |
| DbInitializer | Data access | Initializer | Creates schema and seeds initial school records |

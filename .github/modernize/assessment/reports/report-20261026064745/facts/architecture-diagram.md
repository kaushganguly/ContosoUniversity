# Architecture Diagram

ContosoUniversity is a single IIS-hosted web application with server-rendered MVC pages and a small JSON notification surface. It combines a SQL Server data store with an MSMQ notification queue.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph App["Application Layer"]
        MVC["ASP.NET MVC 5 and Razor"]
        Controllers["Home, Students, Courses, Instructors, Departments, Notifications"]
        Notify["NotificationService"]
        EF["Entity Framework Core 3.1"]
    end
    subgraph Data["Data Layer"]
        SQL[("SQL Server LocalDB")]
    end
    subgraph External["External Services"]
        MSMQ[("Windows MSMQ")]
    end

    Browser -->|"HTTP requests and HTML responses"| MVC
    MVC -->|"routes actions"| Controllers
    Controllers -->|"queries and updates"| EF
    EF -->|"SQL operations"| SQL
    Controllers -->|"send or receive notifications"| Notify
    Notify -->|"queued messages"| MSMQ
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---:|---|
| Presentation | ASP.NET MVC | 5.2.9 | Routes browser requests to controller actions and renders Razor views |
| Business logic | MVC controllers and `NotificationService` | Application code | Implements school management operations and notification handling |
| Data access | Entity Framework Core with SQL Server provider | 3.1.32 | Maps school entities and performs database operations |
| Persistence | SQL Server LocalDB | Installed runtime | Stores school records |
| Messaging | Windows Message Queuing | Windows component | Transfers notification messages |
| Serialization | Newtonsoft.Json | 13.0.3 | Serializes notification payloads |

### Data Storage & External Services

The application stores students, instructors, courses, departments, enrollments, assignments, and notifications in the SQL Server database configured by `DefaultConnection`. It also uses a local private MSMQ queue for notification delivery; notification writes are sent to the queue, while the current read-status operation does not persist changes.

### Key Architectural Decisions

- A single MVC application owns the presentation, request handling, and data access; controllers use `SchoolContext` directly.
- Entity Framework Core is configured at startup and each controller receives a context from `SchoolContextFactory`.
- Notifications are sent as side effects through MSMQ and failures are intentionally prevented from aborting the main record operation.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Browser["Browser"]
        MVC["MVC routing and Razor views"]
        Home["HomeController"]
        CRUD["Students, Courses, Instructors, Departments controllers"]
        Notifications["NotificationsController"]
    end
    subgraph Business["Business Logic"]
        Base["BaseController"]
        Notify["NotificationService"]
    end
    subgraph DataAccess["Data Access"]
        Factory["SchoolContextFactory"]
        Context["SchoolContext"]
        Models["School entities"]
    end
    subgraph Infrastructure["Infrastructure"]
        SQL[("SQL Server LocalDB")]
        Queue[("MSMQ private queue")]
        Startup["Global.asax initialization"]
    end

    Browser -->|"HTTP"| MVC
    MVC -->|"dispatches"| Home
    MVC -->|"dispatches"| CRUD
    MVC -->|"dispatches"| Notifications
    Home -->|"inherits context lifecycle"| Base
    CRUD -->|"inherits context lifecycle"| Base
    Notifications -->|"inherits context lifecycle"| Base
    Base -->|"creates"| Factory
    Factory -->|"configures"| Context
    Context -->|"maps"| Models
    Context -->|"reads and writes"| SQL
    CRUD -->|"requests entity notifications"| Base
    Notifications -->|"reads queued messages"| Notify
    Base -->|"sends entity events"| Notify
    Notify -->|"send and receive"| Queue
    Startup -->|"registers routes and initializes data"| Context
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| `HomeController` | Presentation | MVC controller | Displays home, about, contact, error, and unauthorized pages |
| `StudentsController` | Presentation | MVC controller | Lists and manages students and enrollment dates |
| `CoursesController` | Presentation | MVC controller | Manages courses, departments, and teaching-material images |
| `InstructorsController` | Presentation | MVC controller | Manages instructors, office assignments, and course assignments |
| `DepartmentsController` | Presentation | MVC controller | Manages departments and administrator relationships |
| `NotificationsController` | Presentation | MVC controller / JSON actions | Displays and reads notification messages |
| `BaseController` | Business Logic | MVC base controller | Creates the context and notification service; centralizes notification dispatch and disposal |
| `NotificationService` | Business Logic | Service | Serializes entity-change notifications and interacts with MSMQ |
| `SchoolContextFactory` | Data Access | Context factory | Builds SQL Server EF Core options from `DefaultConnection` |
| `SchoolContext` | Data Access | EF Core `DbContext` | Exposes entity sets and configures mappings and relationships |
| `DbInitializer` | Infrastructure | Startup initializer | Ensures database creation and seeds sample school data |
| `MvcApplication` | Infrastructure | ASP.NET application | Registers MVC components and initializes database at application start |

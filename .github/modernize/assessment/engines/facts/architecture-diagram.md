# Architecture Diagram

ContosoUniversity is a single web application with server-rendered pages and JSON notification actions. Requests use the MVC layer, which accesses the school data context directly and sends notification messages through MSMQ.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph App["Application Layer - ASP.NET MVC 5"]
        Routing["MVC Routing and Filters"]
        Controllers["MVC Controllers"]
        Views["Razor Views"]
        Notify["Notification Service"]
    end
    subgraph Data["Data Layer"]
        Context["Entity Framework Core 3.1 DbContext"]
        Database[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        Queue[("MSMQ Private Queue")]
    end

    Browser -->|"HTTP requests"| Routing
    Routing -->|"dispatches"| Controllers
    Controllers -->|"renders"| Views
    Views -->|"HTML responses"| Browser
    Controllers -->|"queries and updates"| Context
    Context -->|"SQL operations"| Database
    Controllers -->|"enqueue and receive notices"| Notify
    Notify -->|"message body"| Queue
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---:|---|
| Presentation | ASP.NET MVC | 5.2.9 | Routes requests to controllers and renders Razor views |
| Runtime | .NET Framework | 4.8 | Hosts the web application |
| Data access | Entity Framework Core | 3.1.32 | Maps school entities and persists data |
| Database | SQL Server LocalDB | Installed runtime | Local relational storage |
| Messaging | Microsoft Message Queuing | Windows feature | Buffers notification messages |
| Client assets | Bootstrap, jQuery | 5.3.3, 3.7.1 | Styling and browser-side behavior |

### Data Storage & External Services

The application stores academic records in SQL Server LocalDB using the `DefaultConnection` connection string. A local MSMQ private queue is used for asynchronous entity notifications; there are no external APIs or cache services declared in the repository.

### Key Architectural Decisions

- Controllers use `SchoolContext` directly rather than a separate repository layer.
- Entity notifications are sent through MSMQ so queue failures do not interrupt the primary database operation.
- `Person` uses Entity Framework Core table-per-hierarchy inheritance for student and instructor records.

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
        Razor["Razor Views"]
    end
    subgraph Logic["Application Services"]
        Base["BaseController"]
        NotifyService["NotificationService"]
    end
    subgraph Persistence["Data Access"]
        Factory["SchoolContextFactory"]
        SchoolContext["SchoolContext"]
        Init["DbInitializer"]
    end
    subgraph Infrastructure["Infrastructure"]
        LocalDb[("SQL Server LocalDB")]
        MSMQ[("MSMQ Queue")]
    end

    Home -->|"inherits shared setup"| Base
    Students -->|"inherits shared setup"| Base
    Courses -->|"inherits shared setup"| Base
    Instructors -->|"inherits shared setup"| Base
    Departments -->|"inherits shared setup"| Base
    Notifications -->|"inherits shared setup"| Base
    Base -->|"creates"| Factory
    Factory -->|"configures"| SchoolContext
    Base -->|"sends notices"| NotifyService
    Students -->|"reads and writes"| SchoolContext
    Courses -->|"reads and writes"| SchoolContext
    Instructors -->|"reads and writes"| SchoolContext
    Departments -->|"reads and writes"| SchoolContext
    Notifications -->|"reads queue"| NotifyService
    SchoolContext -->|"persists"| LocalDb
    NotifyService -->|"sends and receives"| MSMQ
    Students -->|"returns views"| Razor
    Courses -->|"returns views"| Razor
    Instructors -->|"returns views"| Razor
    Departments -->|"returns views"| Razor
    Init -->|"seeds"| SchoolContext
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC Controller | Serves home and informational pages |
| StudentsController | Presentation | MVC Controller | Lists and manages student records |
| CoursesController | Presentation | MVC Controller | Manages courses and teaching-material images |
| InstructorsController | Presentation | MVC Controller | Manages instructors, offices, and course assignments |
| DepartmentsController | Presentation | MVC Controller | Manages departments and administrator assignments |
| NotificationsController | Presentation | MVC Controller | Returns notification JSON and marks notifications read |
| BaseController | Application Services | MVC Base Controller | Creates and disposes per-request data and notification services |
| NotificationService | Application Services | Service | Serializes and exchanges notification messages with MSMQ |
| SchoolContext | Data Access | EF Core DbContext | Defines entity sets and model relationships |
| SchoolContextFactory | Data Access | Factory | Builds a context using configured SQL Server connection |
| DbInitializer | Data Access | Initializer | Creates and seeds the sample database |

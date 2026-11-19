# Architecture Diagram

ContosoUniversity is a server-rendered university administration website with a small JSON notification interface. A single MVC application handles presentation, business operations, database access, file uploads, and notification queue communication.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph Application["ASP.NET MVC Application"]
        Routing["MVC Routing"]
        Controllers["MVC Controllers and Razor Views"]
        NotificationService["Notification Service"]
    end
    subgraph Data["Data and File Storage"]
        Context["EF Core School Context"]
        Database[("SQL Server LocalDB")]
        TeachingFiles[("Teaching Material Files")]
    end
    subgraph Integration["Local Integration"]
        Queue[("MSMQ Private Queue")]
    end

    Browser -->|"HTTP requests"| Routing
    Routing -->|"controller actions"| Controllers
    Controllers -->|"queries and updates"| Context
    Context -->|"SQL operations"| Database
    Controllers -->|"save uploaded images"| TeachingFiles
    Controllers -->|"publish entity notifications"| NotificationService
    NotificationService -->|"send and receive messages"| Queue
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | Routes requests to controller actions and renders Razor views |
| Runtime | .NET Framework | 4.8 | Hosts the web application |
| Data access | Entity Framework Core | 3.1.32 | Maps application entities and queries SQL Server |
| Database | SQL Server LocalDB | Installed instance | Persists university data |
| Messaging | Microsoft Message Queue | Windows-provided | Carries entity-change notifications |
| File storage | Application file system | Not versioned | Stores uploaded teaching-material images |

### Data Storage & External Services

The application uses a single SQL Server LocalDB database through EF Core and writes uploaded course images beneath the application’s `Uploads/TeachingMaterials` directory. A local MSMQ private queue is used for entity notifications. No separately deployed API or external cloud service was identified.

### Key Architectural Decisions

- The application is a single MVC deployment; controllers directly compose business operations and EF Core queries.
- EF Core uses a `SchoolContext` factory rather than a registered dependency-injection container.
- Entity changes are announced through MSMQ, while the web application also manages course image files locally.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        DomainControllers["Students, Courses, Departments, Instructors Controllers"]
        NotificationController["Notifications Controller"]
        RazorViews["Razor Views"]
    end
    subgraph Business["Business Logic"]
        ControllerLogic["Controller Workflow Logic"]
        NotificationSvc["Notification Service"]
    end
    subgraph DataAccess["Data Access"]
        ContextFactory["School Context Factory"]
        SchoolContext["School Context"]
        DbInitializer["Database Initializer"]
    end
    subgraph Infrastructure["Infrastructure"]
        RoutingConfig["MVC Route and Filter Configuration"]
        MessageQueue["MSMQ"]
        SqlLocalDb[("SQL Server LocalDB")]
    end

    DomainControllers -->|"renders"| RazorViews
    DomainControllers -->|"executes"| ControllerLogic
    NotificationController -->|"reads queued messages"| NotificationSvc
    ControllerLogic -->|"publishes entity changes"| NotificationSvc
    ControllerLogic -->|"creates context"| ContextFactory
    ContextFactory -->|"configures"| SchoolContext
    SchoolContext -->|"reads and writes"| SqlLocalDb
    DbInitializer -->|"seeds"| SchoolContext
    NotificationSvc -->|"sends and receives"| MessageQueue
    RoutingConfig -.->|"routes requests"| DomainControllers
    RoutingConfig -.->|"routes requests"| NotificationController
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| StudentsController | Presentation | MVC Controller | Lists, creates, edits, and deletes students |
| CoursesController | Presentation | MVC Controller | Manages courses and teaching-material image uploads |
| DepartmentsController | Presentation | MVC Controller | Manages departments and administrator assignments |
| InstructorsController | Presentation | MVC Controller | Manages instructor profiles, offices, and course assignments |
| NotificationsController | Presentation | MVC Controller | Returns queued notifications as JSON |
| SchoolContextFactory | Data Access | Factory | Builds EF Core contexts from the configured connection string |
| SchoolContext | Data Access | EF Core DbContext | Defines entity sets and model relationships |
| DbInitializer | Data Access | Initializer | Creates and seeds the application database |
| NotificationService | Business Logic | Service | Serializes and exchanges entity notifications through MSMQ |
| RouteConfig | Infrastructure | MVC Configuration | Registers the default controller/action route |

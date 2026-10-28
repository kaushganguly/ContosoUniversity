# Architecture Diagram

ContosoUniversity is a server-rendered ASP.NET MVC 5 application targeting .NET Framework 4.8. MVC controllers coordinate EF Core data access and MSMQ notifications.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph App["Application Layer - ASP.NET MVC 5"]
        Routes["MVC Routing and Filters"]
        Controllers["MVC Controllers and Razor Views"]
        Notifications["Notification Service"]
    end
    subgraph Data["Data Layer"]
        EF["Entity Framework Core 3.1.32"]
        DB[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        MSMQ["Microsoft Message Queuing"]
    end

    Browser -->|"HTTP requests"| Routes
    Routes -->|"dispatches"| Controllers
    Controllers -->|"queries and updates"| EF
    EF -->|"SQL operations"| DB
    Controllers -->|"publishes and reads notifications"| Notifications
    Notifications -->|"sends and receives messages"| MSMQ
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | Server-rendered web interface and request handling |
| Application | .NET Framework | 4.8 | Application runtime |
| Data access | Entity Framework Core | 3.1.32 | Object-relational mapping and SQL Server access |
| Database | SQL Server LocalDB | Configured in Web.config | Relational persistence |
| Messaging | Microsoft Message Queuing | Windows component | Notification message transport |

### Data Storage & External Services

The application stores school data in SQL Server LocalDB using EF Core and uses Microsoft Message Queuing for notifications. The MSMQ queue path is configured in Web.config; no external APIs or cache services were identified.

### Key Architectural Decisions

- Uses a single ASP.NET MVC web application with controllers coordinating data operations.
- Uses EF Core Code First with SQL Server and initializes sample data during application startup.
- Sends notifications through MSMQ separately from database persistence.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        Home["HomeController"]
        Student["StudentsController"]
        Course["CoursesController"]
        Instructor["InstructorsController"]
        Department["DepartmentsController"]
        Notification["NotificationsController"]
        Views["Razor Views"]
    end
    subgraph Business["Application Coordination"]
        Base["BaseController"]
        NotifyService["NotificationService"]
    end
    subgraph DataAccess["Data Access"]
        Factory["SchoolContextFactory"]
        Context["SchoolContext"]
        Models["School Models"]
    end
    subgraph Infrastructure["Infrastructure"]
        Queue["MSMQ"]
        Database[("SQL Server LocalDB")]
        Startup["Application Startup"]
    end

    Home -->|"returns"| Views
    Student -->|"inherits and uses"| Base
    Course -->|"inherits and uses"| Base
    Instructor -->|"inherits and uses"| Base
    Department -->|"inherits and uses"| Base
    Notification -->|"inherits and uses"| Base
    Base -->|"creates"| Factory
    Factory -->|"configures"| Context
    Startup -->|"initializes"| Context
    Context -->|"maps"| Models
    Base -->|"publishes events"| NotifyService
    Notification -->|"reads and marks"| NotifyService
    NotifyService -->|"sends and receives"| Queue
    Context -->|"persists"| Database
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC Controller | Serves home and informational pages |
| StudentsController | Presentation | MVC Controller | Manages student records and enrollment views |
| CoursesController | Presentation | MVC Controller | Manages courses and teaching material |
| InstructorsController | Presentation | MVC Controller | Manages instructor records and assignments |
| DepartmentsController | Presentation | MVC Controller | Manages department records |
| NotificationsController | Presentation | MVC Controller | Provides notification views and JSON actions |
| BaseController | Application Coordination | Controller base class | Creates the database context and dispatches notifications |
| NotificationService | Application Coordination | Service | Sends and receives serialized notification messages |
| SchoolContextFactory | Data Access | Context factory | Builds the EF Core context using configured SQL Server settings |
| SchoolContext | Data Access | EF Core DbContext | Defines entity sets and database mappings |
| School Models | Data Access | Entity models | Represent students, courses, instructors, departments, and notifications |
| Application Startup | Infrastructure | ASP.NET application startup | Registers MVC configuration and initializes the database |
| MSMQ | Infrastructure | Message queue | Transports notification messages |
| SQL Server LocalDB | Infrastructure | Relational database | Persists school application data |

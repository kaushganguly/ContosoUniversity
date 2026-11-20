# Architecture Diagram

ContosoUniversity is a single web application with MVC presentation, application logic in its controllers and services, and one relational persistence store. It also sends notification messages through a local MSMQ private queue.

## Application Architecture

```mermaid
flowchart TD
    Browser["Web Browser"]

    subgraph Web["Presentation Layer"]
        MVC["ASP.NET MVC 5 Controllers and Razor Views"]
    end
    subgraph App["Application Layer"]
        Logic["Course, student, instructor, and department operations"]
        Notify["NotificationService"]
    end
    subgraph Data["Data Layer"]
        EF["Entity Framework Core 3.1.32"]
        DB[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging"]
        Queue[("MSMQ private notification queue")]
    end

    Browser -->|"HTTP requests"| MVC
    MVC -->|"invokes actions"| Logic
    Logic -->|"queries and saves"| EF
    EF -->|"SQL operations"| DB
    Logic -->|"publishes and receives notifications"| Notify
    Notify -->|"message operations"| Queue
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Presentation | ASP.NET MVC | 5.2.9 | Routes browser requests to controller actions and renders Razor views |
| Runtime | .NET Framework | 4.8 | Hosts the web application |
| Persistence | Entity Framework Core | 3.1.32 | Maps application entities to SQL Server |
| Database | SQL Server LocalDB | Local instance | Persists school and notification records |
| Messaging | Microsoft Message Queuing | Windows component | Carries notification messages |

### Data Storage & External Services

The application uses a single SQL Server LocalDB database for school data and a private MSMQ queue for notifications. There are no detected external APIs, caches, or independently deployed backend services.

### Key Architectural Decisions

- Controllers use a shared base controller that creates a `SchoolContext` and `NotificationService` per controller instance.
- Entity Framework Core is used directly from controllers rather than through repository interfaces.
- Notification publishing is a side effect of CRUD operations; queue failures are caught so they do not prevent the primary database operation from completing.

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
    subgraph Application["Application Logic"]
        Base["BaseController"]
        Notify["NotificationService"]
    end
    subgraph DataAccess["Data Access"]
        Factory["SchoolContextFactory"]
        Context["SchoolContext"]
        SQL[("SQL Server LocalDB")]
    end
    subgraph Infrastructure["Infrastructure"]
        Queue[("MSMQ private queue")]
        Filters["MVC error filter and anti-forgery validation"]
    end

    Home -->|"inherits"| Base
    Students -->|"inherits"| Base
    Courses -->|"inherits"| Base
    Instructors -->|"inherits"| Base
    Departments -->|"inherits"| Base
    Notifications -->|"inherits"| Base
    Base -->|"creates"| Factory
    Factory -->|"configures"| Context
    Home -->|"reads"| Context
    Students -->|"queries and updates"| Context
    Courses -->|"queries and updates"| Context
    Instructors -->|"queries and updates"| Context
    Departments -->|"queries and updates"| Context
    Context -->|"persists entities"| SQL
    Base -->|"owns"| Notify
    Courses -->|"requests notifications"| Notify
    Students -->|"requests notifications"| Notify
    Instructors -->|"requests notifications"| Notify
    Departments -->|"requests notifications"| Notify
    Notifications -->|"reads queue messages"| Notify
    Notify -->|"sends and receives"| Queue
    Home -->|"renders"| Views
    Students -->|"renders"| Views
    Courses -->|"renders"| Views
    Instructors -->|"renders"| Views
    Departments -->|"renders"| Views
    Filters -.->|"applies"| Home
    Filters -.->|"applies"| Students
    Filters -.->|"applies"| Courses
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC controller | Displays home, contact, and enrollment summary views |
| StudentsController | Presentation | MVC controller | Searches, pages, and manages student records |
| CoursesController | Presentation | MVC controller | Manages courses and teaching-material images |
| InstructorsController | Presentation | MVC controller | Manages instructors, office assignments, and course assignments |
| DepartmentsController | Presentation | MVC controller | Manages departments and administrator assignments |
| NotificationsController | Presentation | MVC controller | Exposes notification JSON actions and dashboard |
| BaseController | Application | MVC base controller | Creates and disposes the data context and notification service |
| NotificationService | Application | Service | Serializes and sends or receives MSMQ notifications |
| SchoolContextFactory | Data Access | Factory | Builds EF Core SQL Server options from configuration |
| SchoolContext | Data Access | DbContext | Defines entity sets, table mapping, inheritance, and relationships |
| DbInitializer | Infrastructure | Initializer | Creates the database and seeds sample school data at startup |

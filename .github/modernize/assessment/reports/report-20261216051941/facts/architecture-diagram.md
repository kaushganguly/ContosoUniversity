# Architecture Diagram

ContosoUniversity is a server-rendered university administration application. The diagrams show its MVC request path, data persistence, course-image storage, and notification queue integration.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph Web["Web Application"]
        Routes["ASP.NET MVC 5 Routes"]
        Controllers["MVC Controllers and Razor Views"]
        Services["Notification Service"]
    end
    subgraph Data["Data Layer"]
        Factory["School Context Factory"]
        Context["Entity Framework Core 3.1.32"]
        Database[("SQL Server LocalDB")]
    end
    subgraph Infrastructure["Infrastructure"]
        Queue[("MSMQ Private Queue")]
        Uploads[("Teaching Material Image Files")]
    end

    Browser -->|"HTTP requests and rendered pages"| Routes
    Routes -->|"dispatches controller actions"| Controllers
    Controllers -->|"creates a context"| Factory
    Factory -->|"configures SQL Server provider"| Context
    Context -->|"queries and saves entities"| Database
    Controllers -->|"sends CRUD notifications"| Services
    Services -->|"serializes and sends messages"| Queue
    Controllers -->|"stores course images"| Uploads
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---:|---|
| Presentation | ASP.NET MVC | 5.2.9 | Server-rendered pages and conventional controller routes |
| Runtime | .NET Framework | 4.8 | Web application runtime |
| Data access | Entity Framework Core | 3.1.32 | ORM and SQL Server access |
| Database | SQL Server LocalDB | Installed with the development environment | Relational persistence |
| Messaging | Microsoft Message Queuing | Windows component | Queued notifications |
| Serialization | Newtonsoft.Json | 13.0.3 | Notification message serialization |
| Browser UI | Razor, Bootstrap, jQuery | Razor 3.2.9; Bootstrap 5.3.3; jQuery 3.7.1 | HTML rendering and client-side presentation |

### Data Storage & External Services

The application persists university entities in SQL Server LocalDB through EF Core. Course images are stored as files beneath the web application's `Uploads/TeachingMaterials` directory. CRUD notifications are sent to a configured MSMQ private queue; no external API, cache, or separate application service was identified.

### Key Architectural Decisions

- Uses a single ASP.NET MVC application with controller actions and Razor views.
- Controllers access EF Core `DbSet` properties directly through a context created per controller instance; no repository layer was found.
- Notifications are an auxiliary queue-based side effect of CRUD operations and are not part of a separate deployable service.

## Component Relationships

```mermaid
flowchart LR
    subgraph Presentation["Presentation"]
        StudentController["Students Controller"]
        CourseController["Courses Controller"]
        DepartmentController["Departments Controller"]
        InstructorController["Instructors Controller"]
        NotificationController["Notifications Controller"]
        RazorViews["Razor Views"]
    end
    subgraph Business["Application Services"]
        BaseController["Base Controller"]
        NotificationService["Notification Service"]
    end
    subgraph Persistence["Data Access"]
        ContextFactory["School Context Factory"]
        SchoolContext["School Context"]
        LocalDB[("SQL Server LocalDB")]
    end
    subgraph Infrastructure["Infrastructure"]
        MSMQ[("MSMQ Private Queue")]
        ImageFiles[("Teaching Material Files")]
    end

    StudentController -->|"inherits context and notifications"| BaseController
    CourseController -->|"inherits context and notifications"| BaseController
    DepartmentController -->|"inherits context and notifications"| BaseController
    InstructorController -->|"inherits context and notifications"| BaseController
    NotificationController -->|"reads queued messages"| NotificationService
    BaseController -->|"creates"| ContextFactory
    ContextFactory -->|"configures"| SchoolContext
    SchoolContext -->|"EF Core queries"| LocalDB
    BaseController -->|"sends CRUD events"| NotificationService
    NotificationService -->|"sends JSON messages"| MSMQ
    CourseController -->|"saves and deletes images"| ImageFiles
    RazorViews -.->|"rendered by"| StudentController
    RazorViews -.->|"rendered by"| CourseController
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| StudentsController | Presentation | MVC Controller | Lists, creates, edits, and deletes student records |
| CoursesController | Presentation | MVC Controller | Manages courses and associated teaching-material images |
| DepartmentsController | Presentation | MVC Controller | Manages departments and administrator assignments |
| InstructorsController | Presentation | MVC Controller | Manages instructors, offices, and course assignments |
| NotificationsController | Presentation | MVC Controller | Returns queued notifications and handles the mark-read request |
| BaseController | Application | MVC base controller | Creates and disposes the context and notification service |
| SchoolContextFactory | Data access | Factory | Builds EF Core SQL Server context options |
| SchoolContext | Data access | EF Core DbContext | Defines entity sets, tables, and selected relationships |
| NotificationService | Infrastructure | Service | Serializes and sends notifications through MSMQ |
| Razor Views | Presentation | View templates | Render MVC pages and forms |

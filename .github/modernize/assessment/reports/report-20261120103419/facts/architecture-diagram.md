# Architecture Diagram

ContosoUniversity is a server-rendered university administration application. Its UI, business operations, data access, and notification handling run in one web application process.

## Application Architecture

```mermaid
flowchart TD
    subgraph Client["Client Layer"]
        Browser["Web Browser"]
    end
    subgraph App["Application Layer - ASP.NET MVC 5"]
        Web["MVC Controllers and Razor Views"]
        Logic["Controller business operations"]
        Notify["Notification Service"]
    end
    subgraph Data["Data Layer"]
        EF["Entity Framework Core 3.1"]
        DB[("SQL Server LocalDB")]
    end
    subgraph Messaging["Messaging Infrastructure"]
        Queue[("MSMQ Private Queue")]
    end
    Browser -->|"HTTP requests"| Web
    Web -->|"view and action handling"| Logic
    Logic -->|"LINQ and persistence"| EF
    EF -->|"SQL operations"| DB
    Logic -->|"enqueue notifications"| Notify
    Notify -->|"MSMQ messages"| Queue
    Web -->|"poll and receive notifications"| Notify
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---:|---|
| Presentation | ASP.NET MVC | 5.2.9 | Routes, controllers, and server-rendered Razor views |
| Runtime | .NET Framework | 4.8 | Hosts the web application |
| Data access | Entity Framework Core | 3.1.32 | ORM and SQL Server access |
| Database | SQL Server LocalDB | MSSQLLocalDB | Relational application data |
| Messaging | MSMQ | Windows component | Queues entity change notifications |
| Serialization | Newtonsoft.Json | 13.0.3 | Serializes notification payloads |

### Data Storage & External Services

The application stores its university data in a SQL Server LocalDB database and sends notification messages through a local MSMQ private queue. No remote APIs, caches, or independently deployed backend services were identified.

### Key Architectural Decisions

- The application is a single ASP.NET MVC web project with business operations implemented primarily in controllers.
- EF Core uses a shared `SchoolContext` for the domain entities and SQL Server.
- Entity change notifications are sent through MSMQ after the database operation; notification polling is handled by the web application.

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
    subgraph Business["Business Logic"]
        NotificationService["NotificationService"]
    end
    subgraph DataAccess["Data Access"]
        Context["SchoolContext"]
        Database[("SQL Server LocalDB")]
    end
    subgraph Infrastructure["Infrastructure"]
        Queue[("MSMQ Private Queue")]
        Filter["Global error filter"]
    end
    Home -->|"queries enrollment statistics"| Context
    Students -->|"student CRUD"| Context
    Courses -->|"course CRUD and uploads"| Context
    Instructors -->|"instructor and assignment CRUD"| Context
    Departments -->|"department CRUD"| Context
    Notifications -->|"polls queue messages"| NotificationService
    Students -->|"change event"| NotificationService
    Courses -->|"change event"| NotificationService
    Instructors -->|"change event"| NotificationService
    Departments -->|"change event"| NotificationService
    Context -->|"queries and saves"| Database
    NotificationService -->|"sends and receives"| Queue
    Home -->|"returns views"| Views
    Students -->|"returns views"| Views
    Courses -->|"returns views"| Views
    Instructors -->|"returns views"| Views
    Departments -->|"returns views"| Views
    Filter -.->|"handles MVC errors"| Home
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| HomeController | Presentation | MVC Controller | Landing, contact, and enrollment statistics views |
| StudentsController | Presentation | MVC Controller | Student search, details, and CRUD |
| CoursesController | Presentation | MVC Controller | Course CRUD and teaching-material image uploads |
| InstructorsController | Presentation | MVC Controller | Instructor, office, and course-assignment management |
| DepartmentsController | Presentation | MVC Controller | Department management and concurrency handling |
| NotificationsController | Presentation | MVC Controller | Returns pending notifications and notification dashboard |
| NotificationService | Business Logic | Service | Creates, sends, and receives MSMQ notification messages |
| SchoolContext | Data Access | EF Core DbContext | Defines entity sets and model mappings |
| Global error filter | Infrastructure | MVC Filter | Handles unhandled MVC exceptions |

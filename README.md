# Contoso University - ASP.NET Core MVC on .NET 10

This project is an ASP.NET Core MVC application targeting .NET 10 (LTS). It was migrated from
ASP.NET MVC 5 on .NET Framework 4.8.

## Project Overview

### Framework
- ASP.NET Core MVC (.NET 10)

### Database Access: Entity Framework
- Entity Framework Core 10

### Project Structure
```
ContosoUniversity/
├── Controllers/            # MVC Controllers
├── Data/                   # Entity Framework context and initializer
├── Models/                 # Data models and view models
├── Views/                  # Razor views
├── wwwroot/                # Static assets (css, js, uploads)
├── Program.cs              # Application startup / hosting configuration
└── appsettings.json        # Configuration file
```

## Database Configuration

The application uses SQL Server LocalDB with the following connection string in `appsettings.json`:
```json
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True"
  }
```

## Running the Application

1. **Prerequisites**:
   - .NET 10 SDK
   - SQL Server LocalDB (Windows) or another SQL Server instance (update the connection string
     in `appsettings.json` for non-Windows environments, since LocalDB is Windows-only)

2. **Setup**:
   - Restore packages: `dotnet restore`
   - Build the solution: `dotnet build`
   - Run: `dotnet run`

## Features

- **Student Management**: CRUD operations for students with pagination and search
- **Course Management**: Manage courses and their assignments to departments
- **Instructor Management**: Handle instructor assignments and office locations
- **Department Management**: Manage departments and their administrators
- **Statistics**: View enrollment statistics by date

## Database Initialization

The application uses Entity Framework Core Code First with a database initializer that:
- Creates the database if it doesn't exist
- Seeds sample data including students, instructors, courses, and departments
- Handles model changes by recreating the database

## Notification System

> MSMQ (`System.Messaging`) is Windows-only and has no .NET (Core/5+) equivalent, so
> `Services/NotificationService.cs` now uses an in-memory, in-process queue stub instead of a
> real MSMQ queue. See the comments in that file and `NOTIFICATION_SYSTEM_README.md` for details
> and for recommended production alternatives (e.g. Azure Service Bus).

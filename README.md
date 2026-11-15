# Contoso University - ASP.NET Core (.NET 10)

This project is an ASP.NET Core MVC application targeting .NET 10 (upgraded from ASP.NET MVC 5 / .NET Framework 4.8).

## Project Overview

### Framework
- ASP.NET Core MVC (.NET 10)

### Database Access: Entity Framework
- Entity Framework Core 10.0

### Project Structure
```
ContosoUniversity/
├── Controllers/            # MVC Controllers
├── Data/                   # Entity Framework context and initializer
├── Models/                 # Data models and view models
├── Services/               # Application services (MSMQ notifications)
├── Views/                  # Razor views
├── wwwroot/                # Static files (css, js, Uploads)
├── Program.cs              # Application startup (DI, middleware, routing)
└── appsettings.json        # Configuration file
```

## Database Configuration

The application uses SQL Server LocalDB with the following connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
}
```

## Running the Application

1. **Prerequisites**:
   - .NET 10 SDK
   - Windows (MSMQ and LocalDB are Windows-only)
   - SQL Server LocalDB
   - Microsoft Message Queue (MSMQ) Server enabled

2. **Setup**:
   - `dotnet restore`
   - `dotnet build`
   - `dotnet run`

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

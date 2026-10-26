---
name: migrate-localdb-to-azure-sql
description: Migrate from SQL Server LocalDB to Azure SQL Database. Do not use Azure SQL Managed Instance or SQL Server on a VM.
---

# SQL Server LocalDB to Azure SQL Database

## Overview

Replace a SQL Server or LocalDB database with Azure SQL Database.

Approved target:

- Database: Azure SQL Database
- Authentication: Managed Identity

Do not choose Azure SQL Managed Instance or SQL Server on a virtual machine. Do not choose the SKU or region in this skill. Read the current server, catalog, and connection-string name from the repository. Do not hardcode them.

## Package changes

After the .NET 10 upgrade, use the current SQL Server provider and Azure Identity:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
  <PackageReference Include="Azure.Identity" Version="1.13.2" />
</ItemGroup>
```

Remove the LocalDB connection string from configuration.

## Example usage

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        new SqlConnection
        {
            ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection"),
            AccessToken = new DefaultAzureCredential()
                .GetToken(
                    new TokenRequestContext(new[] { "https://database.windows.net/.default" }))
                .Token
        }));
```

`DefaultConnection` contains the server and database only. It does not contain a SQL password.

## Using Managed Identity

Grant the App Service managed identity `db_datareader` and `db_datawriter` on the target database. Do not create a SQL login for the application.

## Troubleshooting

**Issue: The plan leaves the database target undecided**

```
Solution: Select Azure SQL Database. LocalDB cannot run on App Service on Linux.
```

**Issue: Login failed for user**

```
Solution: Use DefaultAzureCredential and grant the web app identity database roles. Do not add a SQL password.
```
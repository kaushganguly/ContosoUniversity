---
name: migrate-localdb-to-azure-sql
description: Migrate from SQL Server LocalDB to Azure SQL Database, SKU GP_S_Gen5_2, region westus2. Do not use Azure SQL Managed Instance or SQL Server on a VM.
---

# SQL Server LocalDB to Azure SQL Database Migration Instructions

## Overview

Replace the LocalDB catalog used by `SchoolContext` with Azure SQL Database.

Approved target:

- Database: Azure SQL Database
- SKU: General Purpose serverless, `GP_S_Gen5_2`
- Region: westus2
- Authentication: Managed Identity
- Do not choose Azure SQL Managed Instance or SQL Server on a virtual machine

The current source is `(LocalDb)\MSSQLLocalDB`, catalog `ContosoUniversityNoAuthEFCore`.

## Package changes

After the .NET 10 upgrade, replace `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32 and add the Azure identity packages:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
  <PackageReference Include="Azure.Identity" Version="1.13.2" />
</ItemGroup>
```

Remove the LocalDB connection string from `Web.config`.

## Example usage

```csharp
builder.Services.AddDbContext<SchoolContext>(options =>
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

Grant the App Service managed identity the SQL role `db_datareader` and `db_datawriter` on the Contoso database. Do not create a SQL login for the application.

## Troubleshooting

**Issue: The plan leaves the database target undecided**

```
Solution: Select Azure SQL Database, SKU GP_S_Gen5_2, region westus2. LocalDB cannot run on App Service on Linux.
```

**Issue: Login failed for user**

```
Solution: Use DefaultAzureCredential and grant the web app identity database roles. Do not add a SQL password.
```
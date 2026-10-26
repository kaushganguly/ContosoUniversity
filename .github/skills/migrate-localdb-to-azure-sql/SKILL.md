---
name: migrate-localdb-to-azure-sql
description: Migrate from SQL Server LocalDB to Azure SQL Database, SKU GP_S_Gen5_2, region westus2. Do not use Azure SQL Managed Instance or SQL Server on a VM.
---

# Migrate SQL Server LocalDB to Azure SQL Database

## Overview

Use this skill when the application uses SQL Server or LocalDB and is migrated to Azure. The approved database target is Azure SQL Database.

## Plan requirements

- Replace SQL Server LocalDB with Azure SQL Database. Do not choose Azure SQL Managed Instance, SQL Server on a VM, or leave the database target undecided.
- SKU: General Purpose serverless, `GP_S_Gen5_2`.
- Region: `westus2`.
- Authentication: Microsoft Entra ID with Managed Identity. Do not add a SQL password or connection-string secret.
- The Bicep landing zone must include this database. Do not parameterize the database SKU.

## Verification

- `plan.md` names Azure SQL Database, SKU `GP_S_Gen5_2`, and region `westus2`.
- The migration task lists this skill with `"location": "project"`.
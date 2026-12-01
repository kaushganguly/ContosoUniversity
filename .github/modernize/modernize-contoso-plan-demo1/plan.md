# Modernization Plan: Contoso University to .NET 10 and Azure

**Project**: ContosoUniversity

**Plan name**: modernize-contoso-plan-demo1

## Technical Framework

- **Language**: C# on .NET Framework 4.8
- **Framework**: ASP.NET MVC 5 and System.Web
- **Build Tool**: MSBuild and NuGet packages.config
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32 and MSMQ
- **Storage**: Teaching-material images on the local web-server filesystem

## Overview

Refactor the existing non-containerized web application to ASP.NET Core on
.NET 10 and deploy it to Azure App Service on Linux. Preserve its student,
course, instructor, department, enrollment, and notification workflows.
Move LocalDB to Azure SQL Database, MSMQ to an Azure Service Bus queue, and
local teaching-material images to Azure Blob Storage. Externalize application
configuration and secrets, and add Azure monitoring and security controls.

Work in reversible, isolated waves targeting 90 days per wave. Validate data
and message migration and rollback before cutover, and use a staging slot and
production approval for zero-downtime release. The detailed, ordered work is
tracked in the internal task list; this plan does not execute the migration.

Production resources must use an approved Australian region, managed identity
and least-privilege RBAC. Provision resources using Bicep, apply the rulebook's
minimum SKUs, private networking, audit retention, naming and cost tags, and
meet the build, security, and release quality gates before production.

## Migration Impact Summary

| Application | Original Service | New Azure Service | Authentication | Comments |
|---|---|---|---|---|
| Contoso | MVC 5 / .NET 4.8 | App Service Linux / .NET 10 | Entra ID | Web |
| Contoso | SQL Server LocalDB | Azure SQL Database | Managed identity | Data |
| Contoso | MSMQ | Service Bus queue | Managed identity | Notifications |
| Contoso | Local image files | Blob Storage | Managed identity | Uploads |
| Contoso | Web.config | App Configuration and Key Vault | Managed identity | Config |
| Contoso | Debug logging | Azure Monitor / Log Analytics | Managed identity | Telemetry |

## Open Questions & Questionnaire

- [ ] Confirm the approved Australian region and resource ownership.
- [ ] Confirm workload data classification and any declared regulatory scope.
- [ ] Confirm existing Azure resources, user authentication, and cutover window.
- [ ] Confirm message consumer ownership and backlog migration strategy.
- [ ] Confirm the inventory and access requirements for existing uploaded images.

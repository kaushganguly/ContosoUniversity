# Modernization Plan: ContosoUniversity on .NET 10 and Azure App Service

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: Visual Studio/MSBuild with NuGet `packages.config`
- **Database**: SQL Server LocalDB with Entity Framework Core 3.1.32
- **Key Dependencies**: Entity Framework Core, Microsoft.Data.SqlClient, MSMQ

## Overview

> Modernize ContosoUniversity for the latest .NET LTS release and migrate it to
> Azure. The application currently uses a legacy ASP.NET MVC 5 web project,
> LocalDB, and MSMQ. The modernized application will:
>
> - Run on .NET 10 LTS while preserving existing university workflows.
> - Use Azure SQL Database and Azure Service Bus for its database and messaging.
> - Run on Azure App Service and have known dependency CVEs remediated.
>
> Work proceeds from the runtime upgrade through Azure service migration,
> verification, security remediation, and deployment. Infrastructure provisioning
> is not included; Azure resources are expected to be available.

## Migration Impact Summary

| Project | Current | Azure target | Auth | Notes |
|---|---|---|---|---|
| CU | .NET Framework 4.8 | .NET 10 LTS | Existing | Runtime |
| CU | SQL Server LocalDB | Azure SQL DB | Managed identity | Data |
| CU | MSMQ | Azure Service Bus | Managed identity | Messaging |
| CU | Self-hosted app | Azure App Service | Existing | Hosting |

## Open Questions & Questionnaire

- [x] Q: Should the plan include infrastructure provisioning? → A: No; use existing Azure resources.
- [x] Q: Should integration testing be included? → A: Yes; use mocked dependencies because no test infrastructure was specified.
- [x] Q: Should security and CVE remediation be included? → A: Yes; remediate known dependency CVEs.
- [x] Q: Which Azure deployment target should be used? → A: Azure App Service, as indicated by the plan name.
- [x] Q: Should containerization be included? → A: No separate containerization task; App Service does not require it.

# Modernization Plan: Contoso University Azure Migration

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

---

## Overview

> This modernization upgrades ContosoUniversity to the latest .NET LTS and
> moves its application dependencies and deployment to Azure. The current
> application uses a legacy ASP.NET MVC project, LocalDB, MSMQ, and local
> teaching-material files. The target architecture will:
>
> - Run on .NET 10 LTS with a supported ASP.NET Core application framework.
> - Use Azure SQL Database, Azure Service Bus, and Azure Blob Storage for
>   application data, notifications, and uploaded files.
> - Deploy to Azure Container Apps and remediate known dependency CVEs.
>
> Work proceeds through runtime modernization, Azure service migrations,
> verification, security remediation, and deployment.

---

## Migration Impact Summary

| App | Current service | Azure target | Authentication |
|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8 | .NET 10 LTS | N/A |
| ContosoUniversity | LocalDB | Azure SQL Database | Managed Identity |
| ContosoUniversity | MSMQ | Azure Service Bus | Managed Identity |
| ContosoUniversity | Local file I/O | Azure Blob Storage | Managed Identity |
| ContosoUniversity | IIS Express | Azure Container Apps | Managed Identity |

---

## Open Questions & Questionnaire

- [x] Q: Should infrastructure be provisioned? → A: No; use existing Azure
  resources. No infrastructure configuration was found in the repository.
- [x] Q: Should integration testing be included? → A: Yes; use mocked Azure
  dependencies because no test environment was provided.
- [x] Q: Should CVE remediation be included? → A: Yes; scan and remediate all
  known dependency vulnerabilities.
- [x] Q: Which deployment target should be used? → A: Azure Container Apps
  (default).
- [x] Q: Is separate containerization required? → A: No; containerization is
  included in the Azure Container Apps deployment.
- [ ] Which existing Azure Container Apps environment and resource group
  should receive the deployment? Details were not provided.

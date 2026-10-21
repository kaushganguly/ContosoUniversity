# Modernization Plan: Contoso University on Azure

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5.2.9 on .NET Framework 4.8; Entity Framework Core 3.1.32
- **Target Framework**: .NET 10 LTS (`net10.0`)
- **Build Tool**: MSBuild
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core, MSMQ, Microsoft.Data.SqlClient

---

## Overview

> This migration modernizes ContosoUniversity to the latest .NET LTS and moves
> its web application and supporting services to Azure. The application
> currently uses ASP.NET MVC 5, LocalDB, MSMQ, and local file operations. The
> modernized architecture will:
>
> - Run the application on .NET 10 LTS and Azure App Service on Linux.
> - Use Azure SQL Database, Azure Service Bus, and Azure Blob Storage for
>   cloud-hosted data, notifications, and teaching materials.
> - Use Microsoft Entra ID for user authentication, Managed Identity for
>   application access to Azure services, and reusable Bicep modules for
>   deployment.
> - Remediate dependency CVEs and verify the migration with mocked integration
>   tests.
>
> The migration upgrades the application, moves its dependent services,
> validates security and integration behavior, and then deploys the published
> application to Azure App Service on Linux.

---

## Migration Impact Summary

| App | From | To | Auth | Note |
|---|---|---|---|---|
| CU | .NET Framework 4.8 | .NET 10 LTS | N/A | Runtime |
| CU | Windows auth | Entra ID | Entra ID | User sign-in |
| CU | LocalDB | Azure SQL | Managed Identity | Data |
| CU | MSMQ | Service Bus | Managed Identity | Messages |
| CU | Local files | Blob Storage | Managed Identity | Materials |
| CU | IIS Express | App Service Linux | Managed Identity | Hosting |

---

## Infrastructure as Code

Generate reusable Bicep modules for Azure SQL Database, Azure Service Bus,
Azure Blob Storage, and deployment to Azure App Service on Linux. Use an
existing Linux App Service plan and web app when available. This plan requests
module generation, not live resource provisioning; no subscription or resource
group was provided.

---

## Security Compliance

Scan project dependencies for known CVEs and remediate all identified
vulnerabilities, including the reported CVE-2024-0056 affecting
Microsoft.Data.SqlClient. Upgrade vulnerable dependencies to patched versions,
document any required major-version changes and breaking-change risks, and
verify the resulting build and tests.

---

## Open Questions & Questionnaire

- [x] Q: Should the plan provision a new environment? → A: Generate Bicep
  modules, but do not provision resources; use an existing App Service plan
  and Linux web app when available.
- [x] Q: Should integration testing be included? → A: Yes, use mocked
  dependencies because no provisioned environment was specified.
- [x] Q: Should security/CVE remediation be included? → A: Yes, resolve all
  dependency CVEs, including CVE-2024-0056.
- [x] Q: Which Azure deployment target should be used? → A: Azure App Service
  on Linux.
- [x] Q: Should containerization be included? → A: No.

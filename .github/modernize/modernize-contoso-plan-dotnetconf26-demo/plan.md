# Modernization Plan: ContosoUniversity .NET 10 and Azure Modernization

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild and NuGet (`packages.config`)
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ (`System.Messaging`),
  and file-system teaching-material uploads

---

## Overview

> Modernize ContosoUniversity from its legacy web platform and local services to
> a supported Azure-hosted application. The application currently uses ASP.NET
> MVC 5, LocalDB, MSMQ, and local disk for uploaded teaching materials. The
> modernized architecture will:
>
> - Upgrade the web application to ASP.NET Core on .NET 10 and host it on Azure
>   App Service on Linux.
> - Move relational data to Azure SQL Database, notifications to an Azure
>   Service Bus queue, and teaching-material files to private Azure Blob Storage.
> - Use managed identity for Azure access and Azure App Configuration/Key Vault
>   for application settings and secrets.
>
> The work is sequenced as an application upgrade, independently ordered service
> migrations, verification, security remediation, and Azure deployment within a
> 90-day execution wave. Azure resources must follow the approved policy and use
> infrastructure as code.

---

## Migration Impact Summary

| App | Source | Azure target | Auth | Notes |
|-----|--------|--------------|------|-------|
| CU | MVC5/.NET4.8 | ASP.NET Core/.NET10 | MI | Linux App Service |
| CU | SQL Server LocalDB | Azure SQL Database | MI | Preserve data |
| CU | MSMQ | Service Bus queue | MI | Notifications |
| CU | Local upload files | Blob Storage | MI | Private blobs |
| CU | Web.config | App Configuration/Key Vault | MI | Settings/secrets |

---

## Open Questions & Questionnaire

- [ ] Azure subscription and resource-group details are needed before resource
  provisioning or deployment.
- [ ] Integration verification defaults to mocked Azure dependencies; confirm
  whether a provisioned test environment is available before execution.
- [ ] Deployment region must be selected from `eastus`, `eastus2`, or `westus2`.
- [ ] Confirm whether student data requires any additional regulatory controls;
  none are identified in the repository.

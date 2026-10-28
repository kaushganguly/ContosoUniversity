# Modernization Plan: Contoso University to .NET 10 and Azure

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild with NuGet packages.config
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

---

## Overview

> Modernize ContosoUniversity from its legacy .NET web application platform and local services to a supported .NET 10 application hosted on Azure. The modernized application will:
>
> - Preserve the university management experience while moving to a supported runtime.
> - Use managed Azure data and messaging services instead of LocalDB and MSMQ.
> - Run on Azure Container Apps with secure service access and operational monitoring.
>
> The work is phased: upgrade the application, migrate its backing services, verify the migrated behavior, address dependency vulnerabilities, and deploy to Azure.

---

## Migration Impact Summary

| App | From | To | Auth | Notes |
|---|---|---|---|---|
| Web | .NET 4.8 MVC 5 | .NET 10 | Managed identity | Azure Container Apps |
| Data | SQL LocalDB | Azure SQL DB | Managed identity | Validate data and rollback |
| Queue | MSMQ | Service Bus | Managed identity | Preserve notification flow |

---

## Scope and Constraints

- Preserve existing student, course, instructor, department, and notification behavior.
- Target Azure Container Apps, following the rulebook for legacy .NET applications.
- Use approved Azure regions, managed identity, least-privilege RBAC, TLS 1.2+, and platform-managed encryption at rest.
- Keep secrets in Azure Key Vault; do not embed credentials or service connection keys.
- Database migration must include validated data transfer and a rollback plan before cutover.
- Name Azure resources with `{env}-{app}-{service}-{resourcetype}` and apply the
  `environment`, `owner`, `cost-center`, `workload`, and `migration-wave` tags.
- Infrastructure provisioning and resource creation are not included; deployment requires an available Azure environment.

---

## Open Questions & Questionnaire

- [x] Q: Should the plan provision infrastructure? → A: No. No infrastructure configuration was found in the repository; focus on application migration and use an existing Azure environment.
- [x] Q: Should the plan include integration testing? → A: Yes, mock mode by default because no Azure test environment was provided. The baseline will capture the mock/real decision for each external dependency.
- [x] Q: Should the plan include security and CVE remediation? → A: Yes, include the required dependency scan and remediation task.
- [x] Q: Which Azure deployment target should be used? → A: Azure Container Apps, the rulebook target for a legacy .NET application.
- [x] Q: Should the plan include a separate containerization task? → A: No separate task; containerization is included in the Azure Container Apps deployment task.

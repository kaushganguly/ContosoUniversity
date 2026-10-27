# Modernization Plan: Contoso University to .NET 10 and Azure

**Project**: ContosoUniversity  
**Plan name**: contoso-plan-rulebook-1

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild and NuGet `packages.config`
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ, Newtonsoft.Json

---

## Overview

> Modernize Contoso University to a supported .NET runtime and move its web
> application and backing services to Azure. The current application is an
> ASP.NET MVC 5 application that uses SQL Server LocalDB and MSMQ. The target
> architecture will:
>
> - Upgrade the application to .NET 10 while preserving its university
>   management workflows.
> - Move relational data to Azure SQL Database and notifications to Azure
>   Service Bus.
> - Host the non-containerized web application on Azure App Service for Linux.
> - Apply the security, identity, network, observability, and deployment
>   controls required by the modernization rulebook.
>
> The work follows a refactor of the legacy application followed by
> replatforming onto managed Azure services. The migration is planned as one
> independently managed wave, targeted for a 90-day execution cycle.

---

## Migration Impact Summary

| App | Original service | Azure target | Authentication | Comments |
|---|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8 | .NET 10 | N/A | Preserve MVC workflows |
| ContosoUniversity | SQL Server LocalDB | Azure SQL Database | Managed Identity | Migrate application data |
| ContosoUniversity | MSMQ | Azure Service Bus | Managed Identity | Preserve notification flow |
| ContosoUniversity | IIS / Windows hosting | App Service (Linux) | Managed Identity | Non-containerized web app |

---

## Open Questions & Questionnaire

No clarification tool was available, so defaults below are planning
assumptions, not user-confirmed answers.

- [x] Environment setup (inferred): No existing Azure environment or
  infrastructure configuration was supplied; the deployment task covers the
  required Azure resources without recording subscription-specific values.
- [x] Integration testing (inferred): No integration-test task is included
  because it was not explicitly requested.
- [x] Security / CVE remediation (inferred): Include the mandatory dependency
  vulnerability review and remediation task.
- [x] Deployment target (inferred): Azure App Service for Linux, selected for
  the modernized non-containerized web application.
- [x] Containerization (inferred): Not included for the App Service target.

---

## Rulebook-Aligned Deployment Outcomes

- Use Azure resource names following `{env}-contoso-{service}-{resourcetype}`
  and apply the required `environment`, `owner`, `cost-center`, `workload`, and
  `migration-wave` tags. Right-size resources and prefer consumption pricing
  where appropriate.
- Use an approved Azure region; avoid cross-region replication without
  approval. Require TLS 1.2 or later, encryption at rest, least-privilege
  Azure RBAC, managed identity for service-to-service authentication, and Key
  Vault RBAC. Use customer-managed keys for confidential student data.
- Keep secrets out of source, configuration files, and environment variables;
  use Key Vault for secrets and Azure App Configuration for non-secret settings.
- Use private endpoints for Azure SQL Database and Service Bus, NSGs on each
  subnet, and no public workload IPs; route ingress through Front Door,
  Application Gateway, or API Management. Apply WAF and CIS Azure Foundations
  Benchmark and Defender for Cloud controls.
- Enable diagnostic settings for data-plane operations and centralized Log
  Analytics with 90-day online retention and one-year archive.
- Include `/health` and `/ready` checks, structured Azure Monitor /
  OpenTelemetry telemetry, graceful shutdown, and retry with exponential
  backoff and jitter for external calls.
- Use Bicep or Terraform for all infrastructure; define build, unit-test, code
  analysis, dependency/container scan, staging, smoke-test, and approval-gated
  production pipeline checks, including at least 80% code coverage and no
  High/Critical dependency findings before production.
- Follow `.editorconfig`, descriptive naming, async/non-blocking patterns,
  `IHttpClientFactory`, and safe exception handling. Preserve reversible
  migration steps and validate database migration and rollback before cutover;
  isolate resources by resource group, and complete the wave within 90 days.
  Production traffic requires zero-downtime deployment.

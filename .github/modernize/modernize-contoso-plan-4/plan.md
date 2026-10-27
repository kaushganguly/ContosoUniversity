# Modernization Plan: Contoso University .NET 10 and Azure

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild / Visual Studio solution
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

---

## Overview

This modernization moves ContosoUniversity from its legacy application runtime
and local services to a supported .NET runtime and managed Azure services. The
modernized application will:

- Run on .NET 10 to establish a supported foundation for future maintenance.
- Use Azure SQL Database and Azure Service Bus instead of LocalDB and MSMQ.
- Run as a non-containerized web application on Azure App Service.

The work is sequenced so the runtime is upgraded before service migrations,
followed by verification, security remediation, and deployment.

---

## Migration Impact Summary

| Application | Original Service | Azure Service | Authentication | Comments |
|---|---|---|---|---|
| ContosoUniversity | .NET Framework 4.8 | .NET 10 | N/A | Runtime |
| ContosoUniversity | LocalDB | Azure SQL | Managed Identity | Database |
| ContosoUniversity | MSMQ | Service Bus | Managed Identity | Notifications |
| ContosoUniversity | Web application | App Service | Managed Identity | Deployment |

---

## Open Questions & Questionnaire

- [x] Q: Should infrastructure be provisioned? → A: No; use an existing,
  approved Azure environment. No resource details were provided.
- [x] Q: Should integration testing be included? → A: Yes; use mocked
  dependencies because no provisioned environment was provided.
- [x] Q: Should security/CVE remediation be included? → A: Yes; include the
  default dependency scan and remediation task.
- [x] Q: Which Azure deployment target should be used? → A: Azure App Service,
  based on the rulebook for a non-containerized web application.
- [x] Q: Should containerization be included? → A: No; App Service is the
  selected non-containerized target.

---

## Rulebook Guardrails

- Use managed identities for service-to-service authentication; do not embed
  credentials or connection keys in source or configuration.
- Plan validated data migration and a rollback path before any production
  cutover. Use a zero-downtime strategy if this application serves production.
- Apply TLS 1.2 or later and private connectivity for data services.
- Include health and readiness endpoints, structured Azure Monitor /
  OpenTelemetry telemetry, graceful shutdown, and resilient external calls in
  the modernized application.
- Before production, require dependency and container scanning as applicable,
  build and test gates, smoke testing, and approval for production deployment.
- Use approved Azure regions and required resource tags when an Azure
  environment is selected. Infrastructure provisioning and region selection
  remain outside this plan.

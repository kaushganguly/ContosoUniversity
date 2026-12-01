# Modernization Plan: Contoso University

**Project**: ContosoUniversity  
**Plan**: modernize-contoso-plan-demo

## Technical Framework

- **Language**: C# on .NET Framework 4.8
- **Framework**: ASP.NET MVC 5, System.Web, Razor and IIS
- **Build Tool**: MSBuild and NuGet packages.config
- **Database**: SQL Server LocalDB with Entity Framework Core 3.1.32
- **Other dependencies**: MSMQ notifications and local teaching-material uploads

## Overview

Refactor the existing web application to ASP.NET Core on .NET 10 and migrate
it to Azure App Service on Linux without a container image. Move its backing
database, notification queue and uploaded teaching materials to managed Azure
services while preserving business behavior, authorization and data.

Work in a small, reversible wave targeting a 90-day execution cycle. Establish
the current behavior, upgrade the application, migrate its backing services,
remediate dependency vulnerabilities, and deploy through a validated staging
slot before a zero-downtime production cutover. Validate data and rehearse
rollback before cutover. Infrastructure for the selected services is defined
as code in the deployment work; this plan does not execute the migration.

## Migration Impact Summary

| App | Original | Azure target | Authentication | Comments |
|---|---|---|---|---|
| Contoso | MVC 5/IIS | App Service Linux | Entra ID | .NET 10 |
| Contoso | LocalDB | Azure SQL Database | Managed Identity | Preserve data |
| Contoso | MSMQ | Service Bus queue | Managed Identity | Notifications |
| Contoso | Local uploads | Blob Storage | Managed Identity | Images |
| Contoso | Web.config | App Config + Key Vault | Managed Identity | Settings |
| Contoso | Diagnostics | Azure Monitor | Managed Identity | Telemetry |

## Security Compliance

Scan dependencies and remediate vulnerabilities before production; no High or
Critical dependency findings may remain. Record major-version upgrades and
breaking-change risks. The migration must meet the rulebook's identity, network,
encryption, privacy, audit, operational and deployment requirements.

## Open Questions & Questionnaire

- [ ] Confirm the approved Australian region, resource ownership and cost tags.
- [ ] Confirm the user identity and role mapping before replacing IIS auth.
- [ ] Classify the data and confirm any declared regulatory obligations.
- [ ] Confirm the data/queue cutover window, recovery objectives and rollback authority.
- [ ] Confirm whether existing Azure resources are available and policy compliant.

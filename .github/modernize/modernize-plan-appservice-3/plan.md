# Modernization Plan: Contoso University to .NET 10 LTS and Azure App Service

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild / Visual Studio
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

## Overview

> Modernize ContosoUniversity to a supported .NET LTS runtime and host the
> application on Azure App Service. Preserve its existing university
> management behavior while addressing dependency vulnerabilities and
> validating the modernized application.
>
> The work upgrades and adapts the legacy application, remediates known
> dependency CVEs, verifies the result, and prepares its App Service deployment.
> No new Azure infrastructure or unrequested data and messaging services are
> selected by this plan.

## Migration Impact Summary

| App | Source | Azure target | Auth | Notes |
|-----|--------|--------------|------|-------|
| ContosoUniversity | MVC 5 | App Service | TBD | .NET 10 LTS |

## Open Questions & Questionnaire

- [x] Q: Should new infrastructure be provisioned? → A: No; none was requested or found in the repository.
- [x] Q: Should integration testing be included? → A: Yes; use mocked external dependencies because no test infrastructure was specified.
- [x] Q: Should CVEs be remediated? → A: Yes; this was explicitly requested.
- [x] Q: Which Azure deployment target should be used? → A: Azure App Service, inferred from the requested plan name.
- [x] Q: Should containerization be included? → A: No separate containerization task; include it in deployment only if required by the chosen App Service deployment approach.
- [ ] Which existing or separately provisioned App Service should receive the deployment?

## Security Compliance

Scan project dependencies for known CVEs and remediate all identified
vulnerabilities. Upgrade vulnerable dependencies to patched versions, address
breaking changes where required, and verify the resulting build and tests.
Record any vulnerability that cannot be resolved with an available fix for
follow-up rather than reporting it as remediated.

## Deployment

Target Azure App Service. Deployment depends on an App Service target being
identified or provisioned outside this plan; no new infrastructure is
provisioned here. Containerization is part of deployment only if required by
the confirmed deployment approach.

# Modernization Plan: modernize-contoso-plan

**Project**: ContosoUniversity

## User Requirements

Upgrade the application to .NET 10, deploy it to Azure App Service on Linux,
remediate security findings, and generate and provision an Azure landing zone
using Bicep.

**Plan Configuration**:

| Parameter | Value | Description |
|-----------|-------|-------------|
| IaC Tool | Bicep | Generate Azure infrastructure as code |
| Provision | Yes | Provision resources after generating Bicep |
| Subscription | Not provided | Required before provisioning |
| Region | Not provided | To be selected before provisioning |

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild / NuGet (`packages.config`)
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32; MSMQ notifications

## Overview

> Modernize ContosoUniversity to a supported .NET runtime and host it on Azure
> App Service for Linux. The plan also provisions the requested Azure landing
> zone as Bicep and addresses security findings before deployment. Work proceeds
> through runtime modernization, infrastructure preparation, security review,
> deployment, and post-deployment verification.

## Migration Impact Summary

| App | Original | Target | Auth | Notes |
|-----|----------|--------|------|-------|
| ContosoUniversity | .NET 4.8 | .NET 10 | Platform | Upgrade |
| ContosoUniversity | Windows/IIS | App Service Linux | N/A | Hosting |
| Azure landing zone | None | Azure resources | N/A | Bicep |

## Proposed Architecture

```text
Users
  |
  v
Azure App Service (Linux) <--- provisioned Azure landing zone (Bicep)
  |
  +-- .NET 10 ContosoUniversity
```

The resource boundary is limited to the Linux App Service hosting foundation
requested here. No database or messaging destination is specified.

## Azure Resource List

| Resource Type | Resource Name | SKU | Est. Monthly Cost | Purpose |
|---------------|---------------|-----|--------------------|---------|
| App Service plan (Linux) | To be named | TBD | TBD | Host the web application |
| App Service web app (Linux) | To be named | TBD | TBD | Run ContosoUniversity |

Pricing and sizing remain TBD until the deployment region and capacity are
selected. Actual charges depend on the selected SKU and usage.

## Security Compliance

Scan project dependencies and the modernized application for the reported
security findings, remediate applicable vulnerabilities, and verify the build
and tests after remediation. No assessment report or specific finding list was
provided, so findings must be confirmed during execution.

## Scope Notes and Risks

- SQL Server LocalDB and MSMQ are part of the current application. Neither
  destination is specified in this request; their Linux-hosting compatibility
  must be resolved before production deployment. No service migration task is
  added without an explicitly requested destination.
- The Azure subscription and region are not provided. Provisioning cannot start
  until those values are supplied.
- This plan is a proposal; it does not execute the modernization or provision
  Azure resources.

## Open Questions & Questionnaire

- [x] Q: Should the plan provision infrastructure? → A: Yes, provision the
  requested Azure landing zone using Bicep.
- [x] Q: Should the plan include integration testing? → A: Yes, use the
  provisioned environment (inferred default; no clarification tool available).
- [x] Q: Should the plan include security/CVE remediation? → A: Yes, remediate
  the requested security findings.
- [x] Q: Which deployment target? → A: Azure App Service on Linux.
- [x] Q: Should a separate containerization task be included? → A: No separate
  task; the requested App Service deployment task covers the hosting approach.
- [ ] What Azure subscription and region should be used for provisioning?
- [ ] What destination should replace SQL Server LocalDB for Linux deployment?
- [ ] What should replace or remove the current MSMQ notification dependency?

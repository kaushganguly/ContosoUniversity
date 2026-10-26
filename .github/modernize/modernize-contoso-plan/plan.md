# Modernization Plan: Modernize Contoso University

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5; the project file targets .NET Framework 4.8,
  while the README describes .NET Framework 4.8.2
- **Build Tool**: Classic MSBuild project and NuGet `packages.config`
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

---

## Overview

> This modernization upgrades Contoso University to .NET 10 and makes it
> suitable for hosting on Azure App Service on Linux. The current application
> uses ASP.NET MVC 5 on the .NET Framework, which is not supported by the
> requested Linux hosting target. The modernization will:
>
> - Move the application to .NET 10 while preserving its university features.
> - Deploy the application to Azure App Service on Linux.
> - Generate and provision an Azure landing zone using Bicep.
> - Scan and remediate dependency vulnerabilities before deployment.
>
> The upgrade and application migration establish the target runtime first.
> Bicep infrastructure preparation, security remediation, and deployment
> follow, with deployment dependent on the required infrastructure and
> security work.

---

## Migration Impact Summary

| Project | Current | Azure target | Auth | Notes |
|---|---|---|---|---|
| Contoso University | MVC5/.NET4.8 | App Service Linux/.NET10 | TBD | Upgrade |
| Contoso University | SQL Server LocalDB | TBD | TBD | Select cloud DB |
| Contoso University | Manual hosting | Azure App Service Linux | TBD | Bicep |

---

## Infrastructure Requirements

| Parameter | Value | Description |
|---|---|---|
| IaC Tool | Bicep | Generate the Azure landing zone |
| Provision | Yes | User requested provisioning |
| Subscription | Unspecified | Supply before provisioning |
| Region | Unspecified | Select before provisioning |

### Proposed Architecture

```text
Users
  |
  v
Azure App Service on Linux (.NET 10)
  |
  +-- Database target: undecided
      Current source: SQL Server LocalDB

Bicep provisions the App Service hosting resources.
```

### Azure Resource List

| Resource Type | Resource Name | SKU | Est. Monthly Cost | Purpose |
|---|---|---|---|---|
| Linux App Service Plan | TBD | TBD | Not estimated | Host the application |
| Linux Web App | TBD | TBD | Not estimated | Run the .NET 10 application |

> Pricing was not available during plan generation. Names, region, and SKUs
> require confirmation before provisioning.

---

## Security Requirements

Scan project dependencies after the .NET upgrade and remediate identified
vulnerabilities to the minimum patched versions. If a fix requires a major
version change, document the affected dependency, version change, and
breaking-change risk. Verify the build and tests after remediation. No
specific security findings were supplied with this request.

---

## Open Questions & Questionnaire

- [ ] Which Azure subscription, region, and resource group should receive the
  Bicep deployment?
- [ ] What cloud database should replace SQL Server LocalDB for the Linux
  deployment? LocalDB is not a suitable production database target.

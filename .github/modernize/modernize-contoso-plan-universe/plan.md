# Modernization Plan: Contoso University Azure Modernization

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build Tool**: MSBuild and NuGet (`packages.config`)
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ

## Overview

This modernization moves ContosoUniversity from a legacy web platform and
machine-bound services to a supported, Azure-hosted application. It will:

- Establish a supported .NET runtime and web platform.
- Replace local database and messaging dependencies with managed Azure services.
- Host the application in Azure with a secure, reversible production cutover.

Work proceeds from the runtime upgrade, through service and configuration
migrations, to security remediation and Azure deployment.

## Migration Impact Summary

| App | Source | Azure target | Auth | Notes |
|---|---|---|---|---|
| CU | MVC5/.NET 4.8 | ASP.NET Core/.NET 10 | - | Refactor |
| CU | LocalDB | Azure SQL DB | Managed ID | Data |
| CU | MSMQ | Service Bus queue | Managed ID | Messaging |
| CU | Local uploads | Azure Blob Storage | Managed ID | Private |
| CU | Web.config | App Config/Key Vault | Managed ID | Settings/secrets |
| CU | Web/IIS | App Service Linux | Managed ID | S1+ slot |

## Security and Compliance

Use managed identity and Azure RBAC for Azure service access. Keep secrets in
Key Vault, enforce TLS 1.2 or higher, and use private endpoints for data
services. Provision resources through Bicep in an approved region, apply the
required resource tags and approved SKUs, and send diagnostic logs to Log
Analytics. Treat student personal data as confidential, with customer-managed
keys, audit logging, and restricted access. Keep uploaded teaching materials
in private blob storage. Route ingress through Azure Front Door and use an App
Service deployment slot or another approved zero-downtime approach for
production cutover. No PCI-DSS, HIPAA, or FedRAMP scope is identified in the
repository; no additional regulatory regime is assumed.

## Delivery Approach

Upgrade the application before changing its backing services. Then move its
database, messaging, and configuration dependencies to Azure-managed services.
Scan and remediate dependency vulnerabilities before deploying to Azure App
Service on Linux.

# Modernization Plan: Contoso University

**Project**: ContosoUniversity

## User Requirements

Upgrade the application to .NET 10, migrate it to Azure, remediate its
identified security findings, and provision the Azure landing zone using
Bicep. The Azure deployment target is Azure Container Apps, the default
deployment target because no specific target was provided. No Azure region or
subscription was specified; these must be supplied before provisioning.

**Plan Configuration**:

| Parameter | Value | Description |
|-----------|-------|-------------|
| IaC Tool | Bicep | Infrastructure as Code |
| Provision | Yes | Provision the new Azure environment |
| Subscription | Not specified | Supply before provisioning |
| Region | Not specified | Supply before provisioning |

## Technical Framework

- **Language**: C#
- **Current framework**: ASP.NET MVC 5 on .NET Framework 4.8
- **Build tool**: MSBuild, non-SDK-style project
- **Database**: SQL Server LocalDB with EF Core 3.1.32
- **Other dependencies**: MSMQ notifications and local/network file I/O
- **Target framework**: ASP.NET Core on .NET 10 (`net10.0`)

## Overview

This modernization upgrades the legacy web application and moves its
application hosting and dependent services to Azure. The resulting
architecture will:

- Run the modernized application on .NET 10 in Azure Container Apps.
- Replace LocalDB, MSMQ, and local file storage with Azure-hosted services.
- Use Bicep to define and provision the application landing zone.
- Address the security findings identified in the repository assessment.

The work proceeds with the framework upgrade and Azure service migration,
while baseline capture and infrastructure provisioning can proceed in
parallel. Integration verification, security remediation, and deployment
follow.

## Migration Impact Summary

| App | Source | Azure target | Authentication | Notes |
|-----|--------|--------------|----------------|-------|
| Contoso | ASP.NET MVC 5 | Container Apps | Managed identity | .NET 10 |
| Contoso | SQL LocalDB | Azure SQL | Managed identity | EF data |
| Contoso | MSMQ | Service Bus | Managed identity | Notifications |
| Contoso | Local file I/O | Blob Storage | Managed identity | Files |

## Proposed Architecture

```text
Users
  |
  v
Azure Container Apps (ContosoUniversity, .NET 10)
  | system-assigned managed identity
  +--> Azure SQL Database
  +--> Azure Service Bus
  +--> Azure Blob Storage
  +--> Azure Container Registry (application image)
  |
  +--> Azure Monitor / Log Analytics

Bicep provisions the application environment and its Azure dependencies.
```

## Azure Resource List

Resource SKUs and monthly costs are not estimated because pricing and usage
inputs were not provided.

| Resource | Name | SKU | Est. cost | Purpose |
|----------|------|-----|-----------|---------|
| Resource group | Parameterized | N/A | Unestimated | Boundary |
| Container Apps env | Parameterized | Consumption | Unestimated | Hosting |
| Container App | Contoso | Consumption | Unestimated | Application |
| Container Registry | Parameterized | Basic | Unestimated | Images |
| Azure SQL Database | Parameterized | TBD | Unestimated | Persistence |
| Service Bus | Parameterized | TBD | Unestimated | Notifications |
| Storage/blob | Parameterized | TBD | Unestimated | File storage |
| Log Analytics | Parameterized | Usage | Unestimated | Logs |

Resource names, region, and service SKUs are to be selected during
implementation. Configure managed identity and least-privilege role
assignments for service access.

## Security Compliance

Scan and remediate the security findings identified in the repository
assessment. Validate the findings during implementation and address confirmed
vulnerable dependencies, including the reported jquery-validation, jQuery,
Bootstrap, and Microsoft.Data.SqlClient issues. Review the reported code
findings for synchronization, unbounded loops, resource lifetime, logging,
resource/path traversal, cross-site scripting, and permissions; fix confirmed
issues and document any finding that is not applicable. Use patched dependency
versions and verify the resulting build and tests.

## Integration Verification

Capture the existing application's behavioral baseline and its real-service
test strategy before migration. After the application and Azure resources
are ready, run integration tests against the provisioned Azure services and
verify the migrated application.

## Deployment

Build and deploy the .NET 10 application to Azure Container Apps using the
Bicep-provisioned environment and container registry. Deployment depends on
successful application modernization, integration verification, security
remediation, and infrastructure provisioning.

## Open Questions & Questionnaire

- [ ] Which Azure subscription and region should be used for provisioning?
- [ ] Confirm the Azure Container Apps target and service SKU selections
  before provisioning; Container Apps is the default target used in this plan.

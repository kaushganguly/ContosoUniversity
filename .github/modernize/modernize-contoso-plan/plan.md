# Modernization Plan: Modernize Contoso University

**Project**: ContosoUniversity

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8; target .NET 10
- **Build Tool**: MSBuild and NuGet (`packages.config`)
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core 3.1.32, MSMQ (`System.Messaging`)

## Overview

> Modernize ContosoUniversity to .NET 10 and prepare it for deployment to Azure
> App Service on Linux. The plan establishes the requested Azure environment
> using Bicep and includes dependency vulnerability remediation before
> deployment.
>
> Work proceeds through the runtime upgrade, Bicep infrastructure generation
> and provisioning, security remediation, and App Service deployment. The
> infrastructure and application work are scoped to the requested hosting
> target; unspecified data and messaging services are not selected by this
> plan.

## Migration Impact Summary

| App | Original | Azure target | Auth | Notes |
|-----|----------|--------------|------|-------|
| ContosoUniversity | MVC 5 / .NET 4.8 | .NET 10 | Existing | Runtime upgrade |
| ContosoUniversity | IIS Express | App Service Linux | N/A | Linux compatibility |
| ContosoUniversity | No IaC | Bicep | N/A | Provision landing zone |

## User Requirements

- Upgrade the application to .NET 10.
- Migrate the application to Azure App Service on Linux.
- Remediate security findings.
- Generate Bicep and provision the Azure landing zone.

## Plan Configuration

| Parameter | Value | Description |
|-----------|-------|-------------|
| IaC Tool | Bicep | Infrastructure as Code requested |
| Provision | true | Provisioning was explicitly requested |
| Subscription | Not provided | Required before Azure provisioning |
| Region | Not provided | Select before provisioning |

## Proposed Architecture

```text
ContosoUniversity (.NET 10)
           |
           v
Azure App Service on Linux
           |
           +-- Bicep-generated Azure hosting resources
```

## Azure Resource List

| Resource Type | Resource Name | SKU | Est. Monthly Cost | Purpose |
|---------------|---------------|-----|-------------------|---------|
| App Service plan (Linux) | To be named | To be selected | Not estimated | Host the application |
| App Service (Linux web app) | To be named | To be selected | Not estimated | Run ContosoUniversity |

Resource names, region, and SKUs are not specified. Cost estimates are omitted
because these deployment parameters are unknown and no pricing data was
provided.

## Compatibility Constraints and Unresolved Prerequisites

- `Services/NotificationService.cs` uses Windows MSMQ through
  `System.Messaging`. MSMQ is not available on Linux App Service. A compatible
  replacement or an explicit decision to exclude this feature is required
  before the notification functionality can run on the target platform. No
  replacement service was specified, so this plan does not select one.
- The application currently uses SQL Server LocalDB. A production database
  target and connection configuration were not specified; LocalDB cannot serve
  as the hosted application's production database.
- An Azure subscription and deployment region are required before the
  requested provisioning can proceed.
- No security assessment or list of individual findings was supplied. The
  security task will discover and remediate dependency vulnerabilities during
  plan execution.

## Execution Scope

The task plan sequences the .NET 10 upgrade first, then generates and provisions
the requested Bicep infrastructure, remediates security findings after code
changes, and deploys to Linux App Service. No containerization or integration
testing task is included because neither was requested.

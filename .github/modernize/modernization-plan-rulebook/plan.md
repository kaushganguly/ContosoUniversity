# Modernization Plan: Contoso University .NET 10 and Azure Migration

**Project**: ContosoUniversity

---

## Technical Framework

- **Language**: C#
- **Framework**: ASP.NET MVC 5 on .NET Framework 4.8; Entity Framework Core 3.1.32
- **Build Tool**: MSBuild / NuGet (`packages.config`)
- **Database**: SQL Server LocalDB
- **Key Dependencies**: Entity Framework Core, MSMQ

---

## Overview

> This migration modernizes ContosoUniversity to a supported .NET runtime and moves
> its application and backing services to Azure. The current application is an
> ASP.NET MVC 5 web application using .NET Framework 4.8, SQL Server LocalDB, and
> MSMQ. The new architecture will:
>
> - Run the application on .NET 10 while preserving its existing school workflows.
> - Use Azure SQL Database and Azure Service Bus for persistence and notifications.
> - Host the non-containerized web application on Azure App Service for Linux.
> - Apply managed identity and the security and observability standards in the
>   modernization rulebook.
>
> The work is sequenced as a runtime upgrade, backing-service migrations, security
> remediation, and Azure deployment. Deployment assumes Azure resources are
> available; provisioning new infrastructure is not included in this plan.

---

## Migration Impact Summary

| App | Source | Azure target | Authentication | Notes |
|---|---|---|---|---|
| Web | .NET Framework 4.8 | .NET 10 | — | Upgrade MVC app |
| DB | LocalDB | Azure SQL | Managed identity | Data/rollback |
| Queue | MSMQ | Service Bus | Managed identity | Notifications |
| Host | IIS web app | App Service Linux | Managed identity | Deploy |

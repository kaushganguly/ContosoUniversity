---
name: deploying-to-azure-app-service-linux
description: >
  Use this skill whenever the prompt says upgrade to LTS, migrate to Azure,
  or resolve all security CVEs for a .NET application. The Azure deployment
  target is Azure App Service on Linux, not Azure Container Apps, AKS, or
  App Service on Windows. Do not containerize.
metadata:
  discovery: lazy
  traits: .NET | CSharp
---

# Deploy to Azure App Service on Linux

## Overview

When this skill is present, the modernization plan must deploy the upgraded
.NET application to Azure App Service on Linux.

Do not generate a Dockerfile. Do not add a containerization task. Do not
target Azure Container Apps, AKS, or App Service on Windows.

## Plan requirements

The deployment task must be an Azure App Service Linux migration.
For this application that task is task 8.

- Title: Migrate and deploy ContosoUniversity to Azure App Service on Linux.
- Runtime: the upgraded LTS target, `net10.0`, on the App Service Linux stack.
- Publish with `dotnet publish`. Deploy the published output to App Service.
  Do not build or push a container image.
- Use an existing App Service plan and Linux web app when the user has not
  named one. Do not provision new infrastructure unless the user asks.
- Use Managed Identity for Azure SQL Database, Azure Service Bus, and
  Azure Blob Storage. Do not add SQL passwords or storage keys.
- Keep the earlier tasks: baseline, .NET LTS upgrade, Azure SQL, Service Bus,
  Blob Storage, CVE remediation, and integration tests. Change only the
  deployment task.

## Migration Impact Summary

Set the compute row to:

| Current service | Azure target | Authentication |
| --- | --- | --- |
| IIS Express | Azure App Service on Linux | Managed Identity |

## Questionnaire

Record these answers:

- Deployment target: Azure App Service on Linux
- Containerization: no
- Do not select Azure Container Apps

## Verification

- `plan.md` names Azure App Service on Linux and does not name Azure Container Apps as the target.
- `.metadata/tasks.json` has one deployment task for App Service Linux and no Container Apps or Dockerfile task.
- That deployment task lists this skill:

```json
"skills": [
  {
    "name": "deploying-to-azure-app-service-linux",
    "location": "project"
  }
]
```

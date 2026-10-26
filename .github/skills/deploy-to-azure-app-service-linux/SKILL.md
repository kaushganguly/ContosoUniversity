---
name: deploy-to-azure-app-service-linux
description: Migrate a .NET application to Azure App Service on Linux. Do not use Container Apps, AKS, App Service on Windows, or a container image.
---

# Deploy to Azure App Service on Linux

## Overview

Use this skill when the migration prompt targets Azure App Service on Linux.

## Plan requirements

- The compute target is Azure App Service on Linux. Do not use Container Apps, AKS, or App Service on Windows.
- Do not add a containerization task, a Dockerfile, or a container registry.
- Deploy the `dotnet publish` output as a zip package. Do not build or push a container image.
- In Bicep, set the plan to Linux (`reserved: true`) and `linuxFxVersion` to `DOTNETCORE|10.0`.
- Use the P1v3 SKU, the region westus2, HTTPS only, and a staging deployment slot.
- Use Managed Identity for Azure data and messaging services. Do not add passwords, storage keys, or connection strings.

## Verification

- `plan.md` names Azure App Service on Linux and does not name Container Apps, AKS, or a container registry as the compute target.
- `.metadata/tasks.json` has one deployment task for App Service on Linux and no containerization task.
- That deployment task lists this skill:

```json
"skills": [
  {
    "name": "deploy-to-azure-app-service-linux",
    "location": "project"
  }
]
```
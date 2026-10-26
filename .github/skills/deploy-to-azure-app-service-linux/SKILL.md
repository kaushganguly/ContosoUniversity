---
name: deploy-to-azure-app-service-linux
description: >
  Deploy a modernized .NET or Java application to Azure App Service on Linux.
  Use when the task is an Azure migration or deployment. Do not target
  Container Apps, AKS, App Service on Windows, or a container image.
---

# Deploy to Azure App Service on Linux

## Overview

When this skill is selected, the Azure compute target is App Service on Linux.

Do not generate a Dockerfile. Do not add a containerization task. Do not target Azure Container Apps, AKS, or App Service on Windows.

## Plan requirements

Add one deployment task for Azure App Service on Linux.

- Runtime: the upgraded target framework on the App Service Linux stack.
- For .NET, publish with `dotnet publish` and deploy the published output. Do not build or push a container image.
- For Java, deploy the built artifact to the App Service Linux stack. Do not build or push a container image.
- If the prompt asks for infrastructure, generate Bicep for a Linux App Service plan and a Linux web app. Set the plan to Linux (`reserved: true`) and the runtime stack to the upgraded framework.
- If the prompt does not ask for infrastructure, deploy to an existing Linux App Service plan and web app. Do not invent resource names.
- Use Managed Identity for Azure data and messaging services. Do not add passwords, storage keys, or connection strings.

## Migration impact

| Current service | Azure target | Authentication |
| --- | --- | --- |
| IIS or another Windows web host | Azure App Service on Linux | Managed Identity |

## Questionnaire

Record these answers when the planner would otherwise ask:

- Deployment target: Azure App Service on Linux
- Containerization: no
- Do not select Azure Container Apps, AKS, or App Service on Windows

## Verification

- `plan.md` names Azure App Service on Linux and does not name Container Apps, AKS, or App Service on Windows as the compute target.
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
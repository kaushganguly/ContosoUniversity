---
name: deploy-to-azure-app-service-linux
description: Migrate a .NET application to Azure App Service on Linux. Do not use Container Apps, AKS, App Service on Windows, or a container image.
---

# .NET application to Azure App Service on Linux

## Overview

Migrate an ASP.NET application to Azure App Service on Linux after the .NET 10 upgrade.

Approved target:

- Compute: Azure App Service on Linux
- Runtime: `DOTNETCORE|10.0`
- Deploy the `dotnet publish` output as a zip package
- HTTPS only, with a staging deployment slot

Do not use Container Apps, AKS, App Service on Windows, a Dockerfile, or a container registry. Do not choose the SKU or region in this skill. Those values come from the prompt or the infrastructure plan.

## Package changes

No deployment package is added to the web project. The upgraded project targets .NET 10:

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Example usage

```powershell
dotnet publish <project>.csproj -c Release -o ./publish
Compress-Archive -Path ./publish/* -DestinationPath ./publish.zip
az webapp deploy --resource-group <resource-group> --name <app-name> --src-path ./publish.zip --type zip
```

Bicep for the Linux host. Parameterize the location and SKU:

```bicep
resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: appServicePlanSku
  }
  properties: {
    reserved: true
  }
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: webAppName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      ftpsState: 'Disabled'
    }
  }
}
```

## Using Managed Identity

Bind the app identity to Azure SQL and Service Bus. Do not put passwords, storage keys, or connection-string secrets in App Service settings.

## Troubleshooting

**Issue: The plan selects Container Apps**

```
Solution: The compute target is Azure App Service on Linux. Do not add a containerization task.
```

**Issue: Zip deploy fails because no SDK-style project exists**

```
Solution: Complete the .NET 10 upgrade before deployment. App Service on Linux cannot host a .NET Framework build.
```
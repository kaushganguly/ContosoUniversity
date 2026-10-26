---
name: deploy-to-azure-app-service-linux
description: Migrate a .NET application to Azure App Service on Linux, SKU P1v3, region westus2. Do not use Container Apps, AKS, App Service on Windows, or a container image.
---

# .NET Framework to Azure App Service on Linux Migration Instructions

## Overview

Migrate the ASP.NET MVC 5 application to Azure App Service on Linux after the .NET 10 upgrade.

Approved target:

- Compute: Azure App Service on Linux
- SKU: P1v3
- Region: westus2
- Runtime: `DOTNETCORE|10.0`
- Deploy the `dotnet publish` output as a zip package
- HTTPS only, with a staging deployment slot

Do not use Container Apps, AKS, App Service on Windows, a Dockerfile, or a container registry.

## Package changes

No deployment package is added to the web project. Publish the upgraded .NET 10 project:

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Example usage

```powershell
dotnet publish ContosoUniversity.csproj -c Release -o ./publish
Compress-Archive -Path ./publish/* -DestinationPath ./publish.zip
az webapp deploy --resource-group <resource-group> --name <app-name> --src-path ./publish.zip --type zip
```

Bicep for the approved plan:

```bicep
resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: 'westus2'
  sku: {
    name: 'P1v3'
    tier: 'PremiumV3'
  }
  properties: {
    reserved: true
  }
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: webAppName
  location: 'westus2'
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
Solution: The compute target is Azure App Service on Linux, SKU P1v3. Do not add a containerization task.
```

**Issue: Zip deploy fails because no SDK-style project exists**

```
Solution: Complete the .NET 10 upgrade before deployment. App Service on Linux cannot host the .NET Framework 4.8 build.
```
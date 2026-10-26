---
name: migrate-msmq-to-azure-service-bus
description: Migrate from MSMQ to Azure Service Bus, SKU Standard, region westus2. Use a queue. Do not use Event Hubs, Event Grid, or Storage queues.
---

# MSMQ to Azure Service Bus Migration Instructions

## Overview

Replace `System.Messaging.MessageQueue` in `NotificationService` with Azure Service Bus.

Approved target:

- Messaging: Azure Service Bus
- SKU: Standard
- Region: westus2
- One queue: `contoso-university-notifications`
- Authentication: Managed Identity

Do not use Event Hubs, Event Grid, or Storage queues. Do not add a topic unless a second subscriber exists.

The current queue is `.\Private$\ContosoUniversityNotifications`. `SendNotification` serializes a `Notification` to JSON and sends it with `MessageQueue.Send`.

## Package changes

Remove the `System.Messaging` reference. Add the Service Bus package to the upgraded .NET 10 project:

```xml
<ItemGroup>
  <PackageReference Include="Azure.Messaging.ServiceBus" Version="7.18.4" />
  <PackageReference Include="Azure.Identity" Version="1.13.2" />
</ItemGroup>
```

## Example usage

```csharp
public class NotificationService : IAsyncDisposable
{
    private readonly ServiceBusSender _sender;

    public NotificationService(ServiceBusClient client)
    {
        _sender = client.CreateSender("contoso-university-notifications");
    }

    public async Task SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null)
    {
        var notification = new Notification
        {
            EntityType = entityType,
            EntityId = entityId,
            Operation = operation.ToString(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userName ?? "System"
        };
        await _sender.SendMessageAsync(new ServiceBusMessage(JsonConvert.SerializeObject(notification))
        {
            Subject = $"{entityType} {operation}"
        });
    }

    public async ValueTask DisposeAsync() => await _sender.DisposeAsync();
}
```

## Using Managed Identity

```csharp
builder.Services.AddSingleton(_ =>
    new ServiceBusClient(
        builder.Configuration["ServiceBus:Namespace"],
        new DefaultAzureCredential()));
```

`ServiceBus:Namespace` is the host name, for example `contoso.servicebus.windows.net`. Grant the app identity `Azure Service Bus Data Sender`.

## API reference

- `ServiceBusClient` creates connections with `DefaultAzureCredential`.
- `ServiceBusSender.SendMessageAsync` replaces `MessageQueue.Send`.
- `ServiceBusProcessor` replaces `MessageQueue.Receive` when a consumer is required.

## Troubleshooting

**Issue: The plan does not replace MSMQ**

```
Solution: MSMQ cannot run on App Service on Linux. The replacement is Azure Service Bus Standard, queue contoso-university-notifications.
```

**Issue: Unauthorized on send**

```
Solution: Use the namespace host name and grant Azure Service Bus Data Sender to the web app identity. Do not use a shared access key.
```
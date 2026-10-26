---
name: migrate-msmq-to-azure-service-bus
description: Migrate from MSMQ to Azure Service Bus, SKU Standard, region westus2. Use a queue. Do not use Event Hubs, Event Grid, or Storage queues.
---

# MSMQ to Azure Service Bus

## Overview

Replace `System.Messaging.MessageQueue` with Azure Service Bus.

Approved target:

- Messaging: Azure Service Bus
- SKU: Standard
- Region: westus2
- One queue for the existing notification flow
- Authentication: Managed Identity

Do not use Event Hubs, Event Grid, or Storage queues. Do not add a topic unless the code publishes to more than one subscriber. Read the current queue path from configuration. Do not hardcode it.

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

    public NotificationService(ServiceBusClient client, IConfiguration configuration)
    {
        var queueName = configuration["ServiceBus:QueueName"];
        _sender = client.CreateSender(queueName);
    }

    public async Task SendNotificationAsync(string body, string subject)
    {
        await _sender.SendMessageAsync(new ServiceBusMessage(body)
        {
            Subject = subject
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

`ServiceBus:Namespace` is the host name, for example `<namespace>.servicebus.windows.net`. Grant the app identity `Azure Service Bus Data Sender`.

## API reference

- `ServiceBusClient` creates connections with `DefaultAzureCredential`.
- `ServiceBusSender.SendMessageAsync` replaces `MessageQueue.Send`.
- `ServiceBusProcessor` replaces `MessageQueue.Receive` when a consumer is required.

## Troubleshooting

**Issue: The plan does not replace MSMQ**

```
Solution: MSMQ cannot run on App Service on Linux. The replacement is Azure Service Bus Standard and one queue.
```

**Issue: Unauthorized on send**

```
Solution: Use the namespace host name and grant Azure Service Bus Data Sender to the web app identity. Do not use a shared access key.
```
---
name: migrate-msmq-to-azure-service-bus
description: Migrate from MSMQ to Azure Service Bus, SKU Standard, region westus2. Use a queue. Do not use Event Hubs, Event Grid, or Storage queues.
---

# Migrate MSMQ to Azure Service Bus

## Overview

Use this skill when the application uses MSMQ and is migrated to Azure. The approved messaging target is Azure Service Bus.

## Plan requirements

- Replace MSMQ with Azure Service Bus. Do not choose Event Hubs, Event Grid, Storage queues, or leave the messaging target undecided.
- SKU: Standard.
- Region: `westus2`.
- Use one queue for the existing notification flow. Do not add a topic unless the code publishes to multiple subscribers.
- Authentication: Managed Identity. Do not add a shared access key.

## Verification

- `plan.md` names Azure Service Bus, SKU Standard, and region `westus2`.
- The migration task lists this skill with `"location": "project"`.
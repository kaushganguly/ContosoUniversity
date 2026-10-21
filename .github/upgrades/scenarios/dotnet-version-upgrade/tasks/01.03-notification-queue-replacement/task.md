# 01.03-notification-queue-replacement: Replace MSMQ (System.Messaging) notification queue with cross-platform in-process channel queue

## Objective
Replace Services/NotificationService.cs's MSMQ-based implementation (System.Messaging, Windows-only, no .NET 10/Linux equivalent) with a cross-platform in-process queue using System.Threading.Channels, per the confirmed Windows Native APIs = 'No Compatibility Pack' option and the MUST system-messaging-replacement breakdown hint.

## Scope
- Define `INotificationService` interface with the same public surface as today: `SendNotification(entityType, entityId, operation, userName=null)`, `SendNotification(entityType, entityId, entityDisplayName, operation, userName=null)`, `Notification ReceiveNotification()` (non-blocking TryRead), `MarkAsRead(int)`.
- Implement `ChannelNotificationService : INotificationService` backed by `Channel<Notification>` (unbounded, single reader multiple writer or as appropriate), using System.Text.Json or Newtonsoft (keep Newtonsoft only if still needed elsewhere; otherwise use System.Text.Json since it's already an ASP.NET Core dependency) for the message GenerateMessage logic (reuse existing message-generation logic, do not change wording).
- Register as Singleton in Program.cs DI (queue state must be shared app-wide, matching the original single MSMQ queue).
- Update BaseController constructor injection (from 01.01) to depend on `INotificationService` instead of concrete `NotificationService`.
- Delete the old `Services/NotificationService.cs` MSMQ implementation (or repurpose the file for the new implementation) and remove the `System.Messaging` reference entirely.
- Update `Views/Notifications/Index.cshtml` text that describes MSMQ to describe the new in-process queue (user-facing doc text only, not required for build but keep docs accurate).

## Depends on
01.01 (DI container, BaseController refactor).

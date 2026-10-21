# Progress — 01.03-notification-queue-replacement

## What changed
- Deleted `Services/NotificationService.cs` (legacy MSMQ implementation using `System.Messaging`,
  `ConfigurationManager`, and `Newtonsoft.Json`).
- Created `Services/INotificationService.cs` preserving the exact public surface of the old class:
  `SendNotification(entityType, entityId, operation, userName=null)`,
  `SendNotification(entityType, entityId, entityDisplayName, operation, userName=null)`,
  `Notification ReceiveNotification()` (non-blocking), `MarkAsRead(int)`.
- Created `Services/ChannelNotificationService.cs` implementing `INotificationService` with an
  unbounded `System.Threading.Channels.Channel<Notification>` instead of an MSMQ `MessageQueue`.
  Since the channel carries the `Notification` object in-process, the serialize/deserialize round-trip
  (previously `JsonConvert.SerializeObject`/`DeserializeObject` needed only because MSMQ requires a
  wire format) is no longer necessary — removed the `Newtonsoft.Json` dependency entirely (confirmed via
  repo-wide grep that no other file uses `Newtonsoft`/`JsonConvert`).
  `GenerateMessage` wording logic reused unchanged (confirmed byte-for-byte identical against the
  original) to avoid changing user-facing notification text.
- Updated `Program.cs` DI registration: `AddSingleton<INotificationService, ChannelNotificationService>()`.
- Updated `Views/Notifications/Index.cshtml` "Technology Information" panel to describe the in-process
  channel queue instead of MSMQ (doc text only — queue path reference removed since there is no path
  concept for an in-memory channel).

## Verification
- Repo-wide grep for `System.Messaging`, `MessageQueue`, `ConfigurationManager` across all `.cs` files
  confirms no remaining references (the sole match is a doc-comment mention of the old technology name
  in `INotificationService.cs` for historical context, not a code reference).

## Depends on / consumers
- `Controllers/BaseController.cs` (from 01.01) already depends on `INotificationService` via constructor
  injection — no changes needed there.
- `Controllers/NotificationsController.cs` still references the old concrete class pattern and will be
  fully migrated to ASP.NET Core (including its DI wiring) in subtask 01.10.

## Files touched
- Removed: `Services/NotificationService.cs`
- Added: `Services/INotificationService.cs`, `Services/ChannelNotificationService.cs`
- Modified: `Program.cs`, `Views/Notifications/Index.cshtml`

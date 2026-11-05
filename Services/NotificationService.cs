using System;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using ContosoUniversity.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Sends and receives entity-change notifications via Azure Service Bus.
    /// Replaces the original MSMQ-based implementation (System.Messaging.MessageQueue),
    /// which is Windows-only and unsupported on .NET 10 / ASP.NET Core.
    /// Registered as a scoped service; ServiceBusClient (injected) is a singleton
    /// owning the underlying connection, while the sender/receiver pair created
    /// here are scoped to the queue configured in "ServiceBus:QueueName".
    /// </summary>
    public class NotificationService : IAsyncDisposable
    {
        private readonly ServiceBusSender _sender;
        private readonly ServiceBusReceiver _receiver;

        public NotificationService(ServiceBusClient client, IConfiguration configuration)
        {
            var queueName = configuration["ServiceBus:QueueName"]
                ?? throw new InvalidOperationException("Configuration value 'ServiceBus:QueueName' is required.");

            _sender = client.CreateSender(queueName);
            _receiver = client.CreateReceiver(queueName);
        }

        public Task SendNotificationAsync(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            return SendNotificationAsync(entityType, entityId, null, operation, userName);
        }

        public async Task SendNotificationAsync(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
        {
            try
            {
                var notification = new Notification
                {
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                var jsonMessage = JsonConvert.SerializeObject(notification);
                var message = new ServiceBusMessage(jsonMessage)
                {
                    Subject = $"{entityType} {operation}"
                };

                await _sender.SendMessageAsync(message);
            }
            catch (Exception ex)
            {
                // Log error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        public async Task<Notification> ReceiveNotificationAsync()
        {
            try
            {
                var message = await _receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(1));
                if (message == null)
                {
                    // No messages available
                    return null;
                }

                var jsonContent = message.Body.ToString();
                var notification = JsonConvert.DeserializeObject<Notification>(jsonContent);
                await _receiver.CompleteMessageAsync(message);
                return notification;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to receive notification: {ex.Message}");
                return null;
            }
        }

        public Task MarkAsReadAsync(int notificationId)
        {
            // In a real implementation, you might want to store notifications in database as well
            // for persistence and tracking read status
            return Task.CompletedTask;
        }

        private string GenerateMessage(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName)
                ? $"{entityType} '{entityDisplayName}'"
                : $"{entityType} (ID: {entityId})";

            switch (operation)
            {
                case EntityOperation.CREATE:
                    return $"New {displayText} has been created";
                case EntityOperation.UPDATE:
                    return $"{displayText} has been updated";
                case EntityOperation.DELETE:
                    return $"{displayText} has been deleted";
                default:
                    return $"{displayText} operation: {operation}";
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _sender.DisposeAsync();
            await _receiver.DisposeAsync();
        }
    }
}

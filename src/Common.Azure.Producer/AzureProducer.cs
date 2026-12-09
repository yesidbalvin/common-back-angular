using Azure.Messaging.ServiceBus;
using Common.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace Common.Azure.Producer
{
    public class AzureProducer(IConfiguration configuration)
    {
        ServiceBusClient client;
        
        public async Task ProduceAsync(CancellationToken cancellationToken)
        {
            client = new ServiceBusClient(configuration.GetValue<string>("ConnectionStrings:AzureServiceBus"));
            var sender = client.CreateSender(configuration.GetValue<string>("Topics:UserTopic"));
            using var messageBatch = await sender.CreateMessageBatchAsync(cancellationToken);
            
            var user = User.Create(Guid.NewGuid(), 30, "John", "Doe");

            var message = new ServiceBusMessage(System.Text.Json.JsonSerializer.Serialize(user));
            messageBatch.TryAddMessage(message);
            try
            {
                await sender.SendMessagesAsync(messageBatch, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                await sender.DisposeAsync();
                await client.DisposeAsync();
            }
        }
    }
}

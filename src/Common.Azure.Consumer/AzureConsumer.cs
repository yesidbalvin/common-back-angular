using Azure.Messaging.ServiceBus;
using Common.Domain.Interfaces.BusinessLogic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Common.Azure.Consumer
{
    public class AzureConsumer(IServiceProvider serviceProvider, IConfiguration configuration): BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = new ServiceBusClient(configuration.GetValue<string>("ConnectionStrings:AzureServiceBus"));
            var processor = client.CreateProcessor(configuration.GetValue<string>("Topics:TopicName"),
                configuration.GetValue<string>("Topics:SubscriptionName"),
                new ServiceBusProcessorOptions());
            processor.ProcessMessageAsync += HandleMessageAsync;
            processor.ProcessErrorAsync += HandleErrorAsync;

            await processor.StartProcessingAsync(stoppingToken);
            await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            await processor.StopProcessingAsync(stoppingToken);
        }

        private async Task HandleMessageAsync(ProcessMessageEventArgs args)
        {
            var userService = serviceProvider.GetRequiredService<IUserService>();
            
            var message = args.Message;
            var body = message.Body.ToString();
            Console.WriteLine($"Received message: {body}");

            // serialize the message body to UserDto
            var userDto = System.Text.Json.JsonSerializer.Deserialize<Common.Domain.Dto.UserDto>(body);
            await userService.SaveUserAsync(userDto, args.CancellationToken);

            await args.CompleteMessageAsync(message);
        }

        private async Task HandleErrorAsync(ProcessErrorEventArgs args)
        {
            Console.WriteLine($"Error occurred: {args.Exception.Message}");
        }

    }
}

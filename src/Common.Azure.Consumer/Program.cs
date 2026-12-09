using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.WriteLine("Welcome to Azure Service Bus Consumer!");

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
var configuration = builder.Configuration;

builder.Services.AddSingleton(configuration);
builder.Services.AddHostedService<Common.Azure.Consumer.AzureConsumer>();
var host = builder.Build();
await host.RunAsync(CancellationToken.None).ConfigureAwait(false);
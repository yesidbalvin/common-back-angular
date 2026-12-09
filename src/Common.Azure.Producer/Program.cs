using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.WriteLine("Welcome to Azure Service Bus Producer!");

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
var configuration = builder.Configuration;

builder.Services.AddSingleton(configuration);
builder.Services.AddScoped<Common.Azure.Producer.AzureProducer>();
var host = builder.Build();

var producer = host.Services.GetRequiredService<Common.Azure.Producer.AzureProducer>();
producer.ProduceAsync(CancellationToken.None).GetAwaiter().GetResult();

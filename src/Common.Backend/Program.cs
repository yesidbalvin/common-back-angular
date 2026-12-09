using Common.BusinessLogic.ServiceCollection;
using Common.Repository.ServiceCollection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.WriteLine("Welcome to the Interview App Console!");
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSingleton<Common.ConsoleApp.UserApp>();
builder.Services.AddBusinessLogicServices();
builder.Services.AddRepositoryServices();

using var host = builder.Build();

var userApp = host.Services.GetRequiredService<Common.ConsoleApp.UserApp>();
userApp.RunAsync(CancellationToken.None).GetAwaiter().GetResult();

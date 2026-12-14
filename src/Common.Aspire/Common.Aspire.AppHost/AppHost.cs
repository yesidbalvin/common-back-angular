var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddDotnetProject("apiservice", "../Common.Aspire.ApiService/Common.Aspire.ApiService.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("webfrontend", "../Common.Aspire.Web/Common.Aspire.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

var myApi =builder.AddDotnetProject("my-api", "../../../Common.API/Common.API.csproj");

builder.Build().Run();

using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var goldenDbConnectionString = builder.Configuration.GetConnectionString("GoldenDb");

if (string.IsNullOrWhiteSpace(goldenDbConnectionString))
{
    throw new InvalidOperationException("""
        Required connection string 'GoldenDb' is missing.

        Provide it via:
        - appsettings.Development.json (local, gitignored)
        - Environment variable: ConnectionStrings__GoldenDb (prod / CI)
        """);
}

var salesApi = builder
    .AddProject<Projects.Sales_API>("sales-api")
    .WithEnvironment(
        "ConnectionStrings__GoldenDb",
        goldenDbConnectionString)
    .WithExternalHttpEndpoints();

salesApi.WithReplicas(1);

builder.Build().Run();
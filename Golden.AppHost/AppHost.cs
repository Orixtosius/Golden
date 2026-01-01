var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var goldenDb = postgres.AddDatabase("golden");

builder.AddProject<Projects.Sales_API>("sales-api")
    .WithReference(goldenDb);

builder.Build().Run();
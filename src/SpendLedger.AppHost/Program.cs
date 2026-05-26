var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL with persistent volume
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("spendledger-pgdata")
    .WithPgAdmin();

var db = postgres.AddDatabase("spendledgerdb");

// API project — gets connection string injected automatically
var api = builder.AddProject<Projects.SpendLedger_Api>("api")
    .WithReference(db)
    .WaitFor(db);

// React frontend with Vite dev server
var web = builder.AddNpmApp("web", "../SpendLedger.Web", "dev")
    .WithReference(api)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

builder.Build().Run();

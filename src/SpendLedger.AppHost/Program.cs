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

// React frontend (will be added when scaffolded)
// var web = builder.AddNpmApp("web", "../../src/SpendLedger.Web")
//     .WithReference(api)
//     .WithHttpEndpoint(env: "PORT")
//     .WithExternalHttpEndpoints();

builder.Build().Run();

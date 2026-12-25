var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", secret: true);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithHostPort(5433)
    .WithDataVolume();
var menuDb = postgres.AddDatabase("menudb");

builder.AddDotnetProject("menu", "../Services/Menu/Menu.Controller/Menu.Controller.csproj")
    .WithReference(menuDb)
    .WaitFor(menuDb);

builder.Build().Run();

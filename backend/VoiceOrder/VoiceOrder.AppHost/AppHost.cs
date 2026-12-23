var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithHostPort(5433)
                                                        .WithPgAdmin();
var menuDb = postgres.AddDatabase("menudb");

builder.AddDotnetProject("menu", "../Services/Menu/Menu.Controller/Menu.Controller.csproj")
    .WithReference(menuDb)
    .WaitFor(menuDb);

builder.Build().Run();

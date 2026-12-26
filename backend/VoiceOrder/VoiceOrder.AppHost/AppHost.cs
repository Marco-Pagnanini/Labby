var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", secret: true);

// Every service has its own PostgreSQL. The one of Menu keeps the name "postgres", because its data volume has that name.
var menuDb = builder.AddPostgres("postgres", password: postgresPassword)
    .WithHostPort(5433)
    .WithDataVolume()
    .AddDatabase("menudb");

var tenantDb = builder.AddPostgres("postgres-tenant", password: postgresPassword)
    .WithHostPort(5434)
    .WithDataVolume()
    .AddDatabase("tenantdb");

// Generated on the first start and saved on this computer, outside the repository.
var generated = new GenerateParameterDefault { MinLength = 24, Special = false };
var ownerPassword = builder.AddParameter("owner-password", generated, secret: true, persist: true);
var staffPassword = builder.AddParameter("staff-password", generated, secret: true, persist: true);
var voiceAgentSecret = builder.AddParameter("voice-agent-secret", generated, secret: true, persist: true);

// The realm is imported only if it does not exist yet.
var keycloak = builder.AddKeycloak("keycloak", 8080)
    .WithDataVolume()
    .WithRealmImport("./Realms")
    .WithEnvironment("OWNER_PASSWORD", ownerPassword)
    .WithEnvironment("STAFF_PASSWORD", staffPassword)
    .WithEnvironment("VOICE_AGENT_SECRET", voiceAgentSecret);

builder.AddDotnetProject("menu", "../Services/Menu/Menu.Controller/Menu.Controller.csproj")
    .WithReference(menuDb)
    .WaitFor(menuDb)
    .WithReference(keycloak)
    .WaitFor(keycloak)
    .WithEnvironment("SampleMenu", "true");

builder.AddDotnetProject("tenant", "../Services/Tenant/Tenant.Controller/Tenant.Controller.csproj")
    .WithReference(tenantDb)
    .WaitFor(tenantDb)
    .WithReference(keycloak)
    .WaitFor(keycloak)
    .WithEnvironment("SampleRestaurants", "true");

builder.Build().Run();

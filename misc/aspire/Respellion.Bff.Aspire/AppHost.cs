var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var postgres = builder.AddPostgres("postgres-server");
var weatherForecastDatabase = postgres.AddDatabase("weatherforecast-db");

var weatherForecast = builder
    .AddProject<Projects.Respellion_WeatherForecast_API>("weather-api")
    .WithReference(cache)
    .WithReference(weatherForecastDatabase)
    .WaitFor(weatherForecastDatabase)
    .WaitFor(cache);

var location = builder
    .AddProject<Projects.Respellion_Location_API>("location-api")
    .WithReference(cache)
    .WaitFor(cache);

var portal = builder
    .AddNpmApp("portal", "../../../src/frontend/portal", "dev")
    .WithEnvironment("BROWSER", "none")
    .WithHttpEndpoint(env: "VITE_PORT")
    .WithExternalHttpEndpoints();

var bff = builder
    .AddProject<Projects.Respellion_Web_Bff>("bff")
    .WaitFor(weatherForecast)
    .WaitFor(location)
    .WaitFor(portal)
    .WithReference(weatherForecast)
    .WithReference(location)
    .WithReference(portal)
    .WithExternalHttpEndpoints();

await builder
    .Build()
    .RunAsync();

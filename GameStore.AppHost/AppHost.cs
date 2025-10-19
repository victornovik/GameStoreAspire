using Projects;

var builder = DistributedApplication.CreateBuilder(args);

const int PgAdminPort = 5050;
const int AspireHostPort = 5432;

var postgres = builder
    .AddPostgres("postgres")
    .WithHostPort(AspireHostPort)
    .WithDataVolume()
    .WithPgAdmin(pgAdmin =>
    {
        pgAdmin.WithHostPort(PgAdminPort);
    });

var database = postgres.AddDatabase("GameStore");

var redis = builder.AddRedis("redis");

builder.AddProject<GameStore_Api>("gamestore-api")
    .WithHttpHealthCheck("/health")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(redis)
    .WaitFor(redis);

builder.Build().Run();
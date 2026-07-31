var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis", 6379)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithRedisInsight(containerName: "redis-insight")
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject<Projects.FusionCache_WebAPI>("fusioncache-webapi")
    .WithReference(redis)
    .WaitFor(redis);

builder.Build().Run();

using Azure.Provisioning.Redis;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddAzureRedis("cache")
  .WithAccessKeyAuthentication()
  .ConfigureInfrastructure(infra =>
  {
    var redis = infra.GetProvisionableResources()
                      .OfType<Azure.Provisioning.Redis.RedisResource>()
                      .Single();

    redis.Sku = new()
    {
      Family = RedisSkuFamily.BasicOrStandard,
      Name = RedisSkuName.Basic,
      Capacity = 0,
    };
  })
  .RunAsContainer(configureContainer =>
  {
    configureContainer.WithRedisInsight();
  });

var api = builder.AddProject<Projects.Api>("api")
  .WithReference(cache);

var postgres = builder.AddAzurePostgresFlexibleServer("postgres")
  .RunAsContainer(configureContainer =>
  {
    configureContainer.WithDataVolume(isReadOnly: false);
    configureContainer.WithPgAdmin();
  });

var weatherDb = postgres.AddDatabase("weatherdb");

var web = builder.AddProject<Projects.MyWeatherHub>("myweatherhub")
  .WithReference(api)
  .WithReference(weatherDb)
  .WaitFor(postgres)  // Ensures database is ready before app starts
  .WithExternalHttpEndpoints();

builder.Build().Run();

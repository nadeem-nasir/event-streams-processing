var host = new HostBuilder()
     .ConfigureAppConfiguration((context, config) => {
         config
         .SetBasePath(Directory.GetCurrentDirectory())
         .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
         .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true)
         .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
         .AddEventStreamsProcessingAzureKeyVault()
         .AddEnvironmentVariables();
     })
     .ConfigureFunctionsWorkerDefaults((IFunctionsWorkerApplicationBuilder workerApplication) => {

     })
    .ConfigureLogging(loggingBuilder => {

    })
    .ConfigureServices((hostContext, services) => {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        services.AddOptions<StorageConfiguration>().Configure<IConfiguration>((settings, configuration) => configuration.GetSection("CosmosDB").Bind(settings));
        services.AddCosmosDbUsingConnectionString();
        services.AddRepository();
        services.AddServices();
    })
    .Build();

await host.RunAsync();


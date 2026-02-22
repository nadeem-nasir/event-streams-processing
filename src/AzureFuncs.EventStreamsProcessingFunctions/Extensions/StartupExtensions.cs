namespace AzureFuncs.EventStreamsProcessingFunctions.Extensions;
public static class StartupExtensions
{
    public static IConfigurationBuilder AddEventStreamsProcessingAzureKeyVault(this IConfigurationBuilder config)
    {
        var builtConfig = config.Build();
        config.AddAzureKeyVault(
         new Uri($"https://{builtConfig["KeyVault:Name"]}.vault.azure.net/"),
         new DefaultAzureCredential(),

         new PrefixKeyVaultSecretProvider(builtConfig["KeyVault:Prefix"]));

        return config;

    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {

        services.AddTransient<IDeviceTelemetrySimulatorService, DeviceTelemetrySimulatorService>();

        return services;

    }

    public static IServiceCollection AddRepository(this IServiceCollection services)
    {

        services.AddTransient<IDeviceTelemetryRepository, DeviceTelemetryRepository>();

        return services;

    }
    public static IServiceCollection AddCosmosDbUsingConnectionString(this IServiceCollection services)
    {
        services.TryAddSingleton<ICosmosStorageClientFactory>(c => {
            var config = c.GetRequiredService<IOptions<StorageConfiguration>>().Value;

            ArgumentNullException.ThrowIfNull(config, nameof(config));
            ArgumentNullException.ThrowIfNull(config.CosmosDBConnectionString, nameof(config.CosmosDBConnectionString));

            var cosmosClientOptions = GetCosmosClientOptions();
            var cosmosClient = new CosmosClient(config.CosmosDBConnectionString, cosmosClientOptions);

            //This line seed the databases and containers. Uncomment it if you want to seed them
            // SeedDataBaseAndContainersAsync(cosmosClient, config).GetAwaiter().GetResult();

            return new CosmosStorageClientFactory(cosmosClient, config);

        });

        return services;
    }

    public static IServiceCollection AddCosmosDbUsingDefaultAzureCredential(this IServiceCollection services)
    {
        services.TryAddSingleton<ICosmosStorageClientFactory>(c => {
            var config = c.GetRequiredService<IOptions<StorageConfiguration>>().Value;

            ArgumentNullException.ThrowIfNull(config, nameof(config));
            ArgumentNullException.ThrowIfNull(config.CosmosDBAccountEndpoint, nameof(config.CosmosDBAccountEndpoint));

            var cosmosClientOptions = GetCosmosClientOptions();
            var defaultAzureCredentialOptions = GetDefaultAzureCredentialOptions();

            var cosmosClient = new CosmosClient(config.CosmosDBAccountEndpoint, new DefaultAzureCredential(defaultAzureCredentialOptions), cosmosClientOptions);

            //This line seed the databases and containers. Uncomment it if you want to seed them
            // SeedDataBaseAndContainersAsync(cosmosClient, config).GetAwaiter().GetResult();

            return new CosmosStorageClientFactory(cosmosClient, config);

        });

        return services;

    }

    private static DefaultAzureCredentialOptions GetDefaultAzureCredentialOptions()
    {
        return new DefaultAzureCredentialOptions {
            ExcludeAzureCliCredential = true,
            ExcludeEnvironmentCredential = true,
            ExcludeInteractiveBrowserCredential = true,
            ExcludeAzureDeveloperCliCredential = true,
            ExcludeAzurePowerShellCredential = true,
            ExcludeSharedTokenCacheCredential = true,
            ExcludeVisualStudioCodeCredential = true,
            ExcludeWorkloadIdentityCredential = true,
        };
    }

    private static CosmosClientOptions GetCosmosClientOptions()
    {
        return new CosmosClientOptions {
            MaxRetryAttemptsOnRateLimitedRequests = 3,
            MaxRetryWaitTimeOnRateLimitedRequests = TimeSpan.FromSeconds(60),
            AllowBulkExecution = true,
            SerializerOptions = new CosmosSerializationOptions {
                PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
            },
            //make sure the HttpClient can react to DNS changes on your account by customizing the pooled connection lifetime.
            //As long as pooled connections are kept open, they don't react to DNS changes.
            //This setting forces pooled connections to be closed periodically, ensuring that your application reacts to DNS changes
            HttpClientFactory = () => new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) }, disposeHandler: false)
        };
    }

    /// <summary>
    ///  It validates the arguments and throws an ArgumentNullException if any of them is null.
    ///   create databases and containers for each database info in the storage configuration. 
    ///   It uses the CreateDatabaseIfNotExistsAsync and CreateContainerIfNotExistsAsync methods of the CosmosClient and Database classes
    /// </summary>
    /// <param name="cosmosClient"></param>
    /// <param name="storageConfiguration"></param>
    /// <returns></returns>
    private static async Task SeedDataBaseAndContainersAsync(CosmosClient cosmosClient, StorageConfiguration storageConfiguration)
    {
        // Validate the arguments
        ArgumentNullException.ThrowIfNull(cosmosClient, nameof(cosmosClient));
        ArgumentNullException.ThrowIfNull(storageConfiguration, nameof(storageConfiguration));

        // Use parallel tasks to create databases and containers
        var tasks = storageConfiguration.DatabaseInfo.Select(async databaseInfo => {
            var databaseResponse = await cosmosClient.CreateDatabaseIfNotExistsAsync(databaseInfo.DatabaseName);
            await Task.WhenAll(databaseInfo.Containers.Select(async container => {
                await databaseResponse.Database.CreateContainerIfNotExistsAsync(new ContainerProperties {
                    PartitionKeyPath = container.PartitionKey,
                    Id = container.Name
                });
            }));
        });

        // Wait for all tasks to complete
        await Task.WhenAll(tasks);

    }
}

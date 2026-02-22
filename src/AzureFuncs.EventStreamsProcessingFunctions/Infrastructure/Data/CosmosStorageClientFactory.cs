namespace AzureFuncs.EventStreamsProcessingFunctions.Infrastructure.Data;

public interface ICosmosStorageClientFactory
{
    CosmosClient GetCosmosClient();
    Task<Microsoft.Azure.Cosmos.Database> CreateDatabaseAsync(string databaseName);
    Microsoft.Azure.Cosmos.Database GetDatabaseAsync(string cosmosDatabaseName);
    Task<Microsoft.Azure.Cosmos.Container> CreateContainerAsync(string databaseName, string containerName, string partitionKeyPath);
    Microsoft.Azure.Cosmos.Container GetCosmosContainer(string cosmosDatabaseName, string cosmosContainerName);
}
public class CosmosStorageClientFactory(CosmosClient cosmosClient, StorageConfiguration storageConfiguration) : ICosmosStorageClientFactory
{
    private readonly CosmosClient _cosmosClient = cosmosClient;

    private readonly StorageConfiguration _storageConfiguration = storageConfiguration;

    public virtual CosmosClient GetCosmosClient()
    {
        return _cosmosClient;

    }
    public virtual Microsoft.Azure.Cosmos.Container GetCosmosContainer(string cosmosDatabaseName, string cosmosContainerName)
    {
        ArgumentNullException.ThrowIfNull(cosmosDatabaseName, nameof(cosmosDatabaseName));
        ArgumentNullException.ThrowIfNull(cosmosContainerName, nameof(cosmosContainerName));

        return _cosmosClient.GetContainer(cosmosDatabaseName, cosmosContainerName);

    }

    public virtual Microsoft.Azure.Cosmos.Database GetDatabaseAsync(string cosmosDatabaseName)
    {
        ArgumentNullException.ThrowIfNull(cosmosDatabaseName, nameof(cosmosDatabaseName));

        return _cosmosClient.GetDatabase(cosmosDatabaseName);

    }

    public virtual async Task<Microsoft.Azure.Cosmos.Database> CreateDatabaseAsync(string databaseName)
    {
        ArgumentNullException.ThrowIfNull(databaseName, nameof(databaseName));

        var response = await _cosmosClient.CreateDatabaseIfNotExistsAsync(databaseName);

        return response.Database;

    }

    public virtual async Task<Microsoft.Azure.Cosmos.Container> CreateContainerAsync(string databaseName, string containerName, string partitionKeyPath)
    {
        ArgumentNullException.ThrowIfNull(databaseName, nameof(databaseName));
        ArgumentNullException.ThrowIfNull(containerName, nameof(containerName));
        ArgumentNullException.ThrowIfNull(partitionKeyPath, nameof(partitionKeyPath));

        var database = _cosmosClient.GetDatabase(databaseName);

        var response = await database.CreateContainerIfNotExistsAsync(new ContainerProperties {
            PartitionKeyPath = partitionKeyPath,
            Id = containerName
        });

        return response.Container;

    }
}


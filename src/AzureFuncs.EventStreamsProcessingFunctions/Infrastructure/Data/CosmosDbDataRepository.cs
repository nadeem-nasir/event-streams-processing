using Microsoft.Azure.Cosmos.Linq;
using System.Text.RegularExpressions;

namespace AzureFuncs.EventStreamsProcessingFunctions.Infrastructure.Data;

public interface IContainerContext<T> where T : class
{
    string ContainerName { get; }
    string DatabaseName { get; }
}
public record CosmosDbDataRepositoryResult<T>(HttpStatusCode StatusCode, T Model, string ErrorMessage);
public interface IDataRepository<T> where T : class
{
    Task<CosmosDbDataRepositoryResult<T>> CreateAsync(T newEntity, int partitionKey);
    Task<List<CosmosDbDataRepositoryResult<T>>> CreateAsync(List<T> newEntities);
    Task<T> ReadAsync(string entityId);
    Task<IReadOnlyList<T>> ReadAllAsync();
    Task<CosmosDbDataRepositoryResult<T>> UpdateAsync(T entity, string entityId);
    Task<CosmosDbDataRepositoryResult<T>> DeleteAsync(string entityId);
    Task<CosmosDbDataRepositoryResult<T>> Delete(string entityId, string partitionKey);
    IOrderedQueryable<T> Query(string partitionKey);
    IOrderedQueryable<T> Query();
    Task<List<T>> QuerySql(string sql, object paramValues, string partitionKey);
    Task<CosmosDbDataRepositoryResult<T>> Upsert(string partitionKey, T model);
    Task<List<T>> LinqQueryToResults(IQueryable<T> queryable);
}

public abstract class CosmosDbDataRepository<T> : IDataRepository<T>, IContainerContext<T> where T : class
{
    private readonly ICosmosStorageClientFactory _cosmosStorageClientFactory;
    protected readonly ILogger _logger;
    private readonly Container _container;
   /// <summary>
   /// Container name for the device telemetry data. Change this to the name of the container in your Cosmos DB account.
   /// </summary>
    public abstract string ContainerName { get; }
    /// <summary>
    /// Database name for the device telemetry data. Change this to the name of the database in your Cosmos DB account.
    /// </summary>
    public abstract string DatabaseName { get; }
    public CosmosDbDataRepository(ICosmosStorageClientFactory cosmosStorageClientFactory, ILogger<T> logger)
    {
        _cosmosStorageClientFactory = cosmosStorageClientFactory ?? throw new ArgumentNullException(nameof(cosmosStorageClientFactory));

        _container = _cosmosStorageClientFactory.GetCosmosContainer(DatabaseName, ContainerName);

        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }


    /// <summary>
    /// It validates the parameter and throws an ArgumentNullException if it is null.
    /// It uses parallel tasks to create items in the container using the CreateItemAsync method and the GetItemRequestOptions method.
    /// It catches any CosmosException that may occur and logs the error message.
    /// It returns a list of CosmosDbDataRepositoryResult objects that contain the status code, the resource, and the error message for each item creation.
    /// </summary>
    /// <param name="newEntities"></param>
    /// <returns></returns>
    public async Task<List<CosmosDbDataRepositoryResult<T>>> CreateAsync(List<T> newEntities)
    {
        // Validate the arguments
        ArgumentNullException.ThrowIfNull(newEntities, nameof(newEntities));

        ItemResponse<T>? createResponse = null;

        // Use a list to store the results
        var results = new List<CosmosDbDataRepositoryResult<T>>();

        // Use parallel tasks to create items in the container
        var options = GetItemRequestOptions();
        var tasks = newEntities.Select(async entity => {
            try
            {
                // Create an item and get the response
                createResponse = await _container.CreateItemAsync(item: entity);
                // Add a successful result to the list
                results.Add(new CosmosDbDataRepositoryResult<T>(createResponse.StatusCode, createResponse.Resource, string.Empty));
            }
            catch (CosmosException ex)
            {
                // Log the error and add a failed result to the list
                _logger.LogError("New entity {newEntity} was not added successfully - error details: {Message}", ex.Message, entity);

                results.Add(new CosmosDbDataRepositoryResult<T>(ex.StatusCode, entity, ex.Message));
            }
        });

        // Wait for all tasks to complete
        await Task.WhenAll(tasks);

        // Return the list of results
        return results;
    }

    public async Task<CosmosDbDataRepositoryResult<T>> CreateAsync(T newEntity, int partitionKey)
    {
        ItemResponse<T>? createResponse = null;
        try
        {

            var options = GetItemRequestOptions();


            createResponse = await _container.CreateItemAsync(item: newEntity);

            return new CosmosDbDataRepositoryResult<T>(createResponse.StatusCode, createResponse.Resource, string.Empty);

        }

        catch (CosmosException ex)
        {
            _logger.LogError("New entity {newEntity} was not added successfully - error details: {Message}", ex.Message, newEntity);

            return new CosmosDbDataRepositoryResult<T>(createResponse == null ? HttpStatusCode.BadRequest : createResponse.StatusCode, newEntity, ex.Message);

        }
    }

    public async Task<T> ReadAsync(string entityId)
    {
        ItemResponse<T>? response = null;
        try
        {

            response = await _container.ReadItemAsync<T>(entityId, new Microsoft.Azure.Cosmos.PartitionKey(entityId));

        }
        catch (CosmosException ex)
        {
            _logger.LogError("Entity with ID: {entityId} was not retrieved successfully - error details: {Message}", ex.Message, entityId);
        }

        return response?.Resource ?? default!;

    }

    public async Task<IReadOnlyList<T>> ReadAllAsync()
    {
        List<T> entities = [];

        try
        {

            var queryResultSetIterator = _container.GetItemQueryIterator<T>();

            while (queryResultSetIterator.HasMoreResults)
            {

                var response = await queryResultSetIterator.ReadNextAsync();

                entities.AddRange(response.Resource);

            }
        }

        catch (CosmosException ex)
        {
            _logger.LogError("Entities was not retrieved successfully - error details {Message}", ex.Message);

        }

        return entities;

    }

    public async Task<CosmosDbDataRepositoryResult<T>> UpdateAsync(T entity, string entityId)
    {
        ItemResponse<T>? response = null;

        try
        {
            // result.StatusCode == System.Net.HttpStatusCode.OK || historyResult.StatusCode == System.Net.HttpStatusCode.Created
            response = await _container.ReplaceItemAsync(entity, entityId, new Microsoft.Azure.Cosmos.PartitionKey(entityId));

            return new CosmosDbDataRepositoryResult<T>(response.StatusCode, response.Resource, string.Empty);

        }
        catch (CosmosException ex)
        {
            return new CosmosDbDataRepositoryResult<T>(response == null ? HttpStatusCode.BadRequest : response.StatusCode, entity, ex.Message);
        }
    }

    public async Task<CosmosDbDataRepositoryResult<T>> DeleteAsync(string entityId)
    {
        ItemResponse<T>? response = null;
        try
        {
            response = await _container.DeleteItemAsync<T>(entityId, new Microsoft.Azure.Cosmos.PartitionKey(entityId));

            return new CosmosDbDataRepositoryResult<T>(response.StatusCode, response.Resource, string.Empty);

        }

        catch (CosmosException ex)
        {
            _logger.LogError("Entity with ID: {entityId} was not removed successfully - error details: {Message}", entityId, ex.Message);

            return new CosmosDbDataRepositoryResult<T>(response == null ? HttpStatusCode.BadRequest : response.StatusCode, response?.Resource ?? default!, ex.Message);

        }
    }
    public async Task<CosmosDbDataRepositoryResult<T>> Delete(string entityId, string partitionKey)
    {
        ItemResponse<T>? response = null;
        try
        {
            response = await _container.DeleteItemAsync<T>(entityId, new Microsoft.Azure.Cosmos.PartitionKey(partitionKey));

            return new CosmosDbDataRepositoryResult<T>(response.StatusCode, response.Resource, string.Empty);

        }

        catch (CosmosException ex)
        {
            _logger.LogError("Entity with ID: {entityId} was not removed successfully - error details: {Message}", entityId, ex.Message);

            return new CosmosDbDataRepositoryResult<T>(response == null ? HttpStatusCode.BadRequest : response.StatusCode, response?.Resource ?? default!, ex.Message);

        }
    }

    public IOrderedQueryable<T> Query(string partitionKey)
    {
        return _container.GetItemLinqQueryable<T>(requestOptions: new QueryRequestOptions { PartitionKey = new Microsoft.Azure.Cosmos.PartitionKey(partitionKey) });
    }

    public IOrderedQueryable<T> Query()
    {
        return _container.GetItemLinqQueryable<T>();
    }

    public async Task<List<T>> QuerySql(string sql, object paramValues, string partitionKey)
    {
        // remove \r\n and whitespace
        var query = new QueryDefinition(Regex.Replace(sql, @"\s+", " ").Trim());
        var dictionary = paramValues.GetType().GetProperties()
                .ToDictionary(x => x.Name, x => x.GetValue(paramValues)?.ToString() ?? "");
        foreach (var kvp in dictionary)
        {
            query.WithParameter("@" + kvp.Key, kvp.Value);
        }

        var results = new List<T>();
        using FeedIterator<T> resultSetIterator = _container.GetItemQueryIterator<T>(
            query,
            requestOptions: new QueryRequestOptions() {
                PartitionKey = new Microsoft.Azure.Cosmos.PartitionKey(partitionKey)
            });
        while (resultSetIterator.HasMoreResults)
        {
            var response = await resultSetIterator.ReadNextAsync();

            results.AddRange(response.Resource);

        }

        return results;
    }

    public async Task<CosmosDbDataRepositoryResult<T>> Upsert(string partitionKey, T model)
    {
        ItemResponse<T>? response = null;
        try
        {
            // result.StatusCode == System.Net.HttpStatusCode.OK || historyResult.StatusCode == System.Net.HttpStatusCode.Created
            response = await _container.UpsertItemAsync(partitionKey: new PartitionKey(partitionKey), item: model);

            return new CosmosDbDataRepositoryResult<T>(response.StatusCode, response.Resource, string.Empty);

        }
        catch (CosmosException ex)
        {
            return new CosmosDbDataRepositoryResult<T>(response == null ? HttpStatusCode.BadRequest : response.StatusCode, response?.Resource ?? default!, ex.Message);
        }
    }

    public async Task<List<T>> LinqQueryToResults(IQueryable<T> queryable)
    {
        var results = new List<T>();
        using var iterator = queryable.ToFeedIterator();
        while (iterator.HasMoreResults)
        {
            foreach (var item in await iterator.ReadNextAsync())
            {
                results.Add(item);
            }
        }
        return results;
    }

    protected ItemRequestOptions GetItemRequestOptions()
    {
        return new ItemRequestOptions {
            // Do not return the resource body in the response
            EnableContentResponseOnWrite = true,
            // Use a lower consistency level than the account default
            ConsistencyLevel = ConsistencyLevel.Eventual
        };
    }
}

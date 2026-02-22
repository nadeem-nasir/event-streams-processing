namespace AzureFuncs.EventStreamsProcessingFunctions.Infrastructure.Configuration;
public class StorageConfiguration
{
    public string CosmosDBConnectionString { get; set; } = default!;
    public string CosmosDBAccountEndpoint { get; set; } = default!;
    public List<DatabaseInfo> DatabaseInfo { get; set; } = default!;

}
public class DatabaseInfo
{
    public string DatabaseName { get; set; } = default!;
    public List<ContainerInfo> Containers { get; set; } = default!;

}
public class ContainerInfo
{
    public string Name { get; set; } = default!;
    public string PartitionKey { get; set; } = default!;

}

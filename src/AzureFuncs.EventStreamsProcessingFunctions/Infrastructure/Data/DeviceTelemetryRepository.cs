namespace AzureFuncs.EventStreamsProcessingFunctions.Infrastructure.Data;

public interface IDeviceTelemetryRepository
{
    Task<List<DeviceTelemetryReadingModel>> GetDeviceTelemetryByDeviceId(int deviceId);
    Task<IReadOnlyList<DeviceTelemetryReadingModel>> GetAllDeviceTelemetry();
    Task<int> CreateDeviceTelemetryAsync(List<DeviceTelemetryReadingModel> newEntities);

    Task<CosmosDbDataRepositoryResult<DeviceTelemetryReadingModel>> CreateDeviceTelemetryAsync(DeviceTelemetryReadingModel newEntity);

}
public class DeviceTelemetryRepository(ICosmosStorageClientFactory cosmosStorageClientFactory, ILogger<DeviceTelemetryReadingModel> logger) : CosmosDbDataRepository<DeviceTelemetryReadingModel>(cosmosStorageClientFactory, logger), IDeviceTelemetryRepository
{
    /// <summary>
    /// Container name for the device telemetry data. Change this to the name of the container in your Cosmos DB account.
    /// </summary>
    public override string ContainerName { get; } = "device-telemetry-stream-data";

    /// <summary>
    /// Database name for the device telemetry data. Change this to the name of the database in your Cosmos DB account.
    /// </summary>
    public override string DatabaseName { get; } = "cosmos-showcase-device-db-dev-we-01";


    public async Task<List<DeviceTelemetryReadingModel>> GetDeviceTelemetryByDeviceId(int deviceId)
    {
        var query = this.Query().Where(d => d.DeviceId == deviceId);
        var result = await this.LinqQueryToResults(query);

        return result;
    }

    public async Task<IReadOnlyList<DeviceTelemetryReadingModel>> GetAllDeviceTelemetry()
    {
        return await this.ReadAllAsync();
    }

    public async Task<int> CreateDeviceTelemetryAsync(List<DeviceTelemetryReadingModel> newEntities)
    {

        var result = await this.CreateAsync(newEntities);

        return result.Count;
    }

    public async Task<CosmosDbDataRepositoryResult<DeviceTelemetryReadingModel>> CreateDeviceTelemetryAsync(DeviceTelemetryReadingModel newEntity)
    {

        return await this.CreateAsync(newEntity, newEntity.DeviceId);

    }
}

namespace AzureFuncs.EventStreamsProcessingFunctions.Functions;
public class DeviceTelemetryInsertInCosmosDbFunction(ILogger<DeviceTelemetryInsertInCosmosDbFunction> logger, IDeviceTelemetryRepository deviceTelemetryRepository)
{

    private readonly ILogger<DeviceTelemetryInsertInCosmosDbFunction> _logger = logger;

    private readonly IDeviceTelemetryRepository _deviceTelemetryRepository = deviceTelemetryRepository;

    [Function(nameof(ReceiveDeviceTelemetryFromIotHub))]
    public async Task ReceiveDeviceTelemetryFromIotHub([EventHubTrigger("%EventHubName%", Connection = "EventHubConnectionString")] List<DeviceTelemetryReadingModel> events)
    {

        //var getResult = await _deviceTelemetryRepository.GetDeviceTelemetryByDeviceId(2);
        var get2result = await _deviceTelemetryRepository.GetAllDeviceTelemetry();

        var result = await _deviceTelemetryRepository.CreateDeviceTelemetryAsync(events);
    }

}

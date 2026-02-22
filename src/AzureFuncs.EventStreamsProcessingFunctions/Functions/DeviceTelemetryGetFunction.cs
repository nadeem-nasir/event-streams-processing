namespace AzureFuncs.EventStreamsProcessingFunctions.Functions;

public class DeviceTelemetryGetFunction(ILogger<DeviceTelemetryGetFunction> logger, IDeviceTelemetryRepository deviceTelemetryRepository)
{
    private readonly ILogger<DeviceTelemetryGetFunction> _logger = logger;
    private readonly IDeviceTelemetryRepository _deviceTelemetryRepository = deviceTelemetryRepository;

    [Function("DeviceTelemetryGetFunction")]
    public async Task<HttpResponseData> DeviceTelemetryGetFunction1([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var response = req.CreateResponse(HttpStatusCode.OK);

        var result = await _deviceTelemetryRepository.GetAllDeviceTelemetry();

        await response.WriteAsJsonAsync(result);

        return response;
    }
}

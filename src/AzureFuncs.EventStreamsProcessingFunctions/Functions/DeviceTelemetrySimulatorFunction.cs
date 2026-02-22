namespace AzureFuncs.EventStreamsProcessingFunctions.Functions;
public class DeviceTelemetrySimulatorFunction(ILoggerFactory loggerFactory, IDeviceTelemetrySimulatorService deviceTelemetrySimulatorService)
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<DeviceTelemetrySimulatorFunction>();
    private readonly IDeviceTelemetrySimulatorService _deviceTelemetrySimulatorService = deviceTelemetrySimulatorService;

    [Function(nameof(SendDeviceTelemetryToHub))]
    [FixedDelayRetry(5, "00:00:10")]
    [EventHubOutput("%EventHubName%", Connection = "EventHubConnectionString")]
    public IEnumerable<DeviceTelemetryReadingModel> SendDeviceTelemetryToHub([TimerTrigger("0 */10 * * * *")] TimerInfo timerInfo)
    {
        try
        {
            _logger.LogInformation("sending device telemetry to Event Hub at {time}:", DateTime.Now);

            return _deviceTelemetrySimulatorService.SimulateDeviceTelemetry(2);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while sending device telemetry to Event Hub");

            throw;
        }
    }
}




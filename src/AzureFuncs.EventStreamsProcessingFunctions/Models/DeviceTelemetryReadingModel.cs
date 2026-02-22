namespace AzureFuncs.EventStreamsProcessingFunctions.Models;
public class DeviceTelemetryReadingModel
{

    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = default!;

    public decimal DeviceTemperature { get; set; }

    public string DamageLevel { get; set; } = default!;

    public int DeviceAgeInDays { get; set; }

}

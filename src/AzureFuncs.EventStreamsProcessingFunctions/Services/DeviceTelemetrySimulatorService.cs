using Bogus;

namespace AzureFuncs.EventStreamsProcessingFunctions.Services;
public interface IDeviceTelemetrySimulatorService
{
    public IEnumerable<DeviceTelemetryReadingModel> SimulateDeviceTelemetry(int numberOfEvents = 1);

}
public class DeviceTelemetrySimulatorService : IDeviceTelemetrySimulatorService
{
    public IEnumerable<DeviceTelemetryReadingModel> SimulateDeviceTelemetry(int numberOfEvents = 1)
    {
        var deviceIterations = new Faker<DeviceTelemetryReadingModel>()
                    .RuleFor(i => i.Id, (fake) => Guid.NewGuid().ToString())
                    .RuleFor(i => i.DeviceId, (fake) => fake.Random.Number(1, 5))
                    .RuleFor(i => i.DeviceName, (fake) => fake.PickRandom(new List<string> { "Room 100", "Room 200", "Room 300", "Room 400", "Room 500" }))
                    .RuleFor(i => i.DeviceTemperature, (fake) => Math.Round(fake.Random.Decimal(0.00m, 30.00m), 2))
                    .RuleFor(i => i.DamageLevel, (fake) => fake.PickRandom(new List<string> { "Low", "Medium", "High" }))
                    .RuleFor(i => i.DeviceAgeInDays, (fake) => fake.Random.Number(1, 100))
                    .GenerateLazy(numberOfEvents);

        return deviceIterations;

    }

}

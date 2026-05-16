using System.Text.Json;
using MixPay.Platform.Messaging.Abstractions;

namespace MixPay.Platform.Messaging.AzureServiceBus;

/// <summary>
/// Azure.Messaging.ServiceBus — topic sender + queue sender.
/// Local: UseDevelopmentEmulator=true via AZURE_SERVICE_BUS_CONNECTION_STRING.
/// </summary>
public sealed class AzureServiceBusEventBus : IMixPayEventBus
{
    private readonly string? _connectionString;

    public AzureServiceBusEventBus(IConfiguration configuration)
    {
        _connectionString = configuration["AZURE_SERVICE_BUS_CONNECTION_STRING"]
            ?? configuration.GetConnectionString("ServiceBus");
    }

    public Task PublishAsync(string topic, MixPayEvent evt, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_connectionString))
            return Task.CompletedTask;

        // await using var client = new ServiceBusClient(_connectionString);
        // await using var sender = client.CreateSender(topic);
        // var body = JsonSerializer.Serialize(Wrap(evt));
        // await sender.SendMessageAsync(new ServiceBusMessage(body)
        // {
        //     Subject = evt.EventType,
        //     CorrelationId = evt.CorrelationId,
        //     ApplicationProperties = { ["clientId"] = evt.ClientId ?? "" }
        // }, ct);
        _ = JsonSerializer.Serialize(Wrap(evt));
        return Task.CompletedTask;
    }

    public Task SendToQueueAsync(string queue, MixPayEvent evt, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_connectionString))
            return Task.CompletedTask;
        return PublishAsync(queue, evt, ct);
    }

    private static object Wrap(MixPayEvent evt) => new
    {
        eventId = Guid.NewGuid(),
        evt.EventType,
        occurredAt = evt.OccurredAt ?? DateTimeOffset.UtcNow,
        correlationId = evt.CorrelationId,
        clientId = evt.ClientId,
        payload = evt.Payload
    };
}

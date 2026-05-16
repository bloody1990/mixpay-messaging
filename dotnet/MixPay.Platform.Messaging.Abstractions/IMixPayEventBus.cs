namespace MixPay.Platform.Messaging.Abstractions;

public sealed record MixPayEvent(
    string EventType,
    string? ClientId,
    object Payload,
    string? CorrelationId = null,
    DateTimeOffset? OccurredAt = null);

public interface IMixPayEventBus
{
    Task PublishAsync(string topic, MixPayEvent evt, CancellationToken ct = default);
    Task SendToQueueAsync(string queue, MixPayEvent evt, CancellationToken ct = default);
}

public static class MixPayTopics
{
    public const string Transfers = "mixpay.transfers";
    public const string Clients = "mixpay.clients";
    public const string Conversion = "mixpay.conversion";
    public const string Audit = "mixpay.audit";
}

public static class MixPayQueues
{
    public const string ExportJobs = "mixpay.exports.jobs";
    public const string WebhookDispatch = "mixpay.webhooks.dispatch";
}

namespace AR.Infrastructure.BackgroundServices.Models;

internal sealed class OutboxEventEntity
{
    public long Id { get; init; }
    public string? EntityId { get; init; }
    public required string EventTypeName { get; init; }
    public required string Payload { get; init; }
}

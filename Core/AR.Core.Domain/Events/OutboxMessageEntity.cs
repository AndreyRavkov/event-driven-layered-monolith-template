using AR.Core.Events;
using JetBrains.Annotations;

namespace AR.Domain.Events;

[UsedImplicitly]
public class OutboxMessageEntity : AuditableEntity
{
    public long Id { get; init; }
    public string? EntityId { get; init; }
    public required string EventTypeName { get; init; }
    public required string Payload { get; init; }
    public DateTime OccurredOn { get; init; }
    public EventStatus StatusId { get; init; }
    public int Attempts { get; init; }
    public DateTime? NextAttemptOn { get; init; }
    public Guid? LockToken { get; init; }
    public DateTime? LockedUntil { get; init; }
    public string? LastError { get; init; }
    public string? CorrelationId { get; init; }
}

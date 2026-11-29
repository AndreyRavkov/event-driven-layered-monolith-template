namespace AR.Core.Events;

public interface IEventHandler
{
    Type EventType { get; }

    Task PreCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default);

    Task PostCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default);
}

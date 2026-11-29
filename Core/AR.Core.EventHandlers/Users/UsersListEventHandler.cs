using AR.Core.Events;
using AR.Core.Events.Users;
using AR.Core.Persistence.Repositories.Events;
using AR.Domain.Events;
using AR.Infrastructure.Json;
using AR.Infrastructure.Providers;
using JetBrains.Annotations;

namespace AR.Core.EventHandlers.Users;

[UsedImplicitly]
internal sealed class UsersListEventHandler : IEventHandler
{
    private readonly IOutboxMessageRepository _outboxMessageRepository;
    private readonly IExecutionContextProvider _executionContextProvider;

    public UsersListEventHandler(IOutboxMessageRepository outboxMessageRepository,
                                 IExecutionContextProvider executionContextProvider)
    {
        _outboxMessageRepository = outboxMessageRepository;
        _executionContextProvider = executionContextProvider;
    }

    public Type EventType => typeof(UsersListEvent);
    public Task PreCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default) => Task.CompletedTask;

    public async Task PostCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default)
    {
        var obj = (UsersListEvent)@event;
        var entity = new OutboxMessageEntity()
        {
            EventTypeName = obj.Type.Name,
            Payload = JsonProvider.Serialize(obj),
            Attempts = 0,
            Active = true,
            CorrelationId = _executionContextProvider.CorrelationId,
            EntityId = obj.Id.ToString(),
            OccurredOn = obj.OccuredOn,
            StatusId = EventStatus.Pending,
        };
        await _outboxMessageRepository.AddAsync(entity, ct);
    }
}

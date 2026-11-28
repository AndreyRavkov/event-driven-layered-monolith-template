using AR.Core.Events;
using AR.Core.Events.Users;
using AR.Core.Persistence.Repositories.Events;
using AR.Core.Persistence.Repositories.Users;
using AR.Domain.Events;
using AR.Infrastructure.Json;
using AR.Infrastructure.Providers;
using JetBrains.Annotations;

namespace AR.Core.EventHandlers.Users;

[UsedImplicitly]
internal sealed class UserLoginEventHandler : IEventHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IOutboxMessageRepository _outboxMessageRepository;
    private readonly IExecutionContextProvider _executionContextProvider;

    public UserLoginEventHandler(
        IUserRepository userRepository,
        IOutboxMessageRepository outboxMessageRepository,
        IExecutionContextProvider executionContextProvider)
    {
        _userRepository = userRepository;
        _outboxMessageRepository = outboxMessageRepository;
        _executionContextProvider = executionContextProvider;
    }

    public Type EventType => typeof(UserLoginEvent);

    public async Task PreCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default)
    {
        var obj = (UserLoginEvent)@event;
        var users = await _userRepository.GetAsync();
        Console.WriteLine($"In DB there are {users.Count} users. Processing event {obj.Type}");
    }

    public async Task PostCommitHandlerAsync(BaseDomainEvent @event, CancellationToken ct = default)
    {
        var obj = (UserLoginEvent)@event;
        var entity = new OutboxMessageEntity()
        {
            Payload = JsonProvider.Serialize(obj),
            Attempts = 0,
            CorrelationId = _executionContextProvider.CorrelationId,
            EntityId = obj.Id.ToString(),
            EventTypeName = obj.Type.Name,
            OccurredOn = obj.OccuredOn,
            StatusId = EventStatus.Pending,
            Active = true,
        };
        await _outboxMessageRepository.AddAsync(entity, ct);
    }
}

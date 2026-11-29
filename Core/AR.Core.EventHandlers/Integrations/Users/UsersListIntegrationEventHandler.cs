using AR.Core.Events;
using AR.Core.Events.Users;
using AR.Infrastructure.Json;
using JetBrains.Annotations;

namespace AR.Core.EventHandlers.Integrations.Users;

[UsedImplicitly]
internal sealed class UsersListIntegrationEventHandler : IIntegrationEventHandler
{
    public Type Type => typeof(UsersListEvent);

    public Task ExecuteAsync(string message, CancellationToken ct)
    {
        var @event = JsonProvider.DeserializeOrThrow<UsersListEvent>(message);
        Console.WriteLine($"{nameof(UsersListIntegrationEventHandler)}.{nameof(ExecuteAsync)} - {@event.Id}");
        return Task.CompletedTask;
    }
}

using AR.Core.Events;
using AR.Core.Events.Users;
using AR.Infrastructure.Json;
using AR.Shared.Options;
using JetBrains.Annotations;

namespace AR.Core.EventHandlers.Integrations.Users;

[UsedImplicitly]
internal sealed class UserLoginIntegrationEventHandler : IIntegrationEventHandler
{
    private readonly DataBaseSettings _dataBaseSettings;

    public UserLoginIntegrationEventHandler(DataBaseSettings dataBaseSettings) =>
        _dataBaseSettings = dataBaseSettings;

    public Type Type => typeof(UserLoginEvent);

    public Task ExecuteAsync(string message, CancellationToken ct)
    {
        var @event = JsonProvider.DeserializeOrThrow<UserLoginEvent>(message);
        Console.WriteLine($"{nameof(UserLoginIntegrationEventHandler)}.{nameof(ExecuteAsync)} - {@event.Id}");
        return Task.CompletedTask;
    }
}

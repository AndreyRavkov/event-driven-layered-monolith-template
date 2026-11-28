using AR.Core.Events.Users;
using AR.Infrastructure.Json;
using AR.Shared.Options;

namespace AR.Core.EventQueueConsumers.Users;

internal sealed class UserLoginEventQueueConsumer : IQueueConsumer
{
    private readonly DataBaseSettings _dataBaseSettings;

    public UserLoginEventQueueConsumer(DataBaseSettings dataBaseSettings) =>
        _dataBaseSettings = dataBaseSettings;

    public Type Type => typeof(UserLoginEvent);

    public Task ExecuteAsync(string message, CancellationToken ct)
    {
        var @event = JsonProvider.DeserializeOrThrow<UserLoginEvent>(message);
        Console.WriteLine($"{nameof(UserLoginEventQueueConsumer)}.{nameof(ExecuteAsync)} - {@event.Id}");
        return Task.CompletedTask;
    }
}

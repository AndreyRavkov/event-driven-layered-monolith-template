using AR.Core.Events.Users;
using AR.Infrastructure.Json;

namespace AR.Core.EventQueueConsumers.Users;

internal sealed class UsersListEventConsumer : IQueueConsumer
{
    public Type Type => typeof(UsersListEvent);
    public Task ExecuteAsync(string message, CancellationToken ct)
    {
        var @event = JsonProvider.DeserializeOrThrow<UsersListEvent>(message);
        Console.WriteLine($"{nameof(UsersListEventConsumer)}.{nameof(ExecuteAsync)} - {@event.Id}");
        return Task.CompletedTask;
    }
}

using System.Collections.Concurrent;
using AR.Core.Events;

namespace AR.Core.Persistence.Context;

public interface IRequestEventBuffer
{
    IReadOnlyList<BaseDomainEvent> GetEvents();
    void Add(BaseDomainEvent @event);
    void Add(IReadOnlyList<BaseDomainEvent> events);
}

internal sealed class RequestEventBuffer : IRequestEventBuffer
{
    private readonly ConcurrentQueue<BaseDomainEvent> _events = new();

    public IReadOnlyList<BaseDomainEvent> GetEvents()
    {
        var events = new List<BaseDomainEvent>();
        while (_events.TryDequeue(out var @event))
        {
            events.Add(@event);
        }
        return events;
    }

    public void Add(BaseDomainEvent @event) =>
        _events.Enqueue(@event);

    public void Add(IReadOnlyList<BaseDomainEvent> events)
    {
        foreach (var @event in events)
        {
            _events.Enqueue(@event);
        }
    }
}

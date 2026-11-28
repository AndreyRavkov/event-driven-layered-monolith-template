namespace AR.Core.EventQueueConsumers;

public interface IQueueConsumer
{
    Type Type { get; }

    Task ExecuteAsync(string message, CancellationToken ct);
}

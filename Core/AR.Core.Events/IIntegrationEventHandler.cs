namespace AR.Core.Events;

public interface IIntegrationEventHandler
{
    Type Type { get; }

    Task ExecuteAsync(string message, CancellationToken ct);
}

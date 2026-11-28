using AR.Core.EventQueueConsumers;
using AR.Core.Events;
using AR.Infrastructure.BackgroundServices.Models;
using AR.Infrastructure.BackgroundServices.Services;
using AR.NetExt.Utils.Collections;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AR.Infrastructure.BackgroundServices;

internal sealed class EventsQueueBackgroundService : BackgroundService
{
    private const int SleepInSeconds = 5;
    private readonly ILogger<EventsQueueBackgroundService> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public EventsQueueBackgroundService(ILogger<EventsQueueBackgroundService> logger,
                                         IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var eventConsumers = scope.ServiceProvider.GetServices<IQueueConsumer>().AsReadOnlyListExt();
        var readBackgroundService = scope.ServiceProvider.GetRequiredService<IEventRepository>();
        if (!eventConsumers.Any())
        {
            _logger.LogError($"{nameof(EventsQueueBackgroundService)} has no {nameof(IQueueConsumer)} implementations.");
            // stop background service
            return;
        }

        while (!ct.IsCancellationRequested)
        {
            await ProcessEventsAsync(readBackgroundService, eventConsumers, ct);
            if (!ct.IsCancellationRequested)
            {
                // sleep for 5 seconds if there are no messages
                await Task.Delay(TimeSpan.FromSeconds(SleepInSeconds), ct);
            }
        }
    }

    private async Task ProcessEventsAsync(IEventRepository eventRepository,
                                          IReadOnlyList<IQueueConsumer> eventConsumers,
                                          CancellationToken ct)
    {
        var eventEntity = await ReadEventAsync(eventRepository, ct);
        if (eventEntity is null)
        {
            return;
        }

        _logger.LogInformation("Start processing event '{TypeName}' for {EntityId}", eventEntity.EventTypeName, eventEntity.EntityId);
        var handler = eventConsumers.FirstOrDefault(x => x.Type.Name == eventEntity.EventTypeName);
        if (handler is null)
        {
            _logger.LogError("Handler not found for event type '{TypeName}' for {EntityId}. Process event finished", eventEntity.EventTypeName, eventEntity.EntityId);
            return;
        }

        try
        {
            await handler.ExecuteAsync(eventEntity.Payload, ct);
            _logger.LogInformation("Finish processing event '{TypeName}' for {EntityId} successfully", eventEntity.EventTypeName, eventEntity.EntityId);

            await eventRepository.UpdateStatusAsync(eventEntity, EventStatus.Processed, ct);

            _logger.LogInformation("Finished processing event '{TypeName}' for {EntityId} successfully", eventEntity.EventTypeName, eventEntity.EntityId);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Process event '{TypeName}' for {EntityId} by '{Name}' failed. Process event finished",
                eventEntity.EventTypeName,
                eventEntity.EntityId,
                handler.Type);
        }
    }

    private async Task<OutboxEventEntity?> ReadEventAsync(IEventRepository backgroundService, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Start reading event from DB");
            var eventEntity = await backgroundService.DequeueEventAsync(ct);
            if (eventEntity is not null)
            {
                return eventEntity;
            }

            _logger.LogInformation("No events for processing. Sleep for {SleepInSeconds} seconds...", SleepInSeconds);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error while reading events from DB");
        }
        return null;
    }

    public override async Task StartAsync(CancellationToken ct)
    {
        _logger.LogInformation($"{nameof(EventsQueueBackgroundService)} is starting.");
        await base.StartAsync(ct);
        _logger.LogInformation($"{nameof(EventsQueueBackgroundService)} is started.");
    }

    public override async Task StopAsync(CancellationToken ct)
    {
        _logger.LogInformation($"{nameof(EventsQueueBackgroundService)} is stopping.");
        await base.StopAsync(ct);
        _logger.LogInformation($"{nameof(EventsQueueBackgroundService)} is stopped.");
    }
}

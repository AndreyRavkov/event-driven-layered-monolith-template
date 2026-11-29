using System.Data;
using AR.Core.Events;
using AR.Domain;
using AR.NetExt.Utils.Collections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AR.Core.Persistence.Context;

public interface IUnitOfWork
{
    IEventDispatcher EventDispatcher { get; }

    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadUncommitted);
    Task SaveChangesAsync();

    IReadOnlyList<BaseDomainEvent> GetDomainEvents();
    void AddEvent(BaseDomainEvent @event);
    void AddEvent(IReadOnlyList<BaseDomainEvent> events);
}

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly DbDomainContext _dbDomainContext;
    private readonly IRequestEventBuffer _requestEventBuffer;

    public UnitOfWork(DbDomainContext dbDomainContext, IRequestEventBuffer requestEventBuffer, IEventDispatcher eventDispatcher)
    {
        _dbDomainContext = dbDomainContext;
        _requestEventBuffer = requestEventBuffer;
        EventDispatcher = eventDispatcher;
    }

    public IEventDispatcher EventDispatcher { get; }

    public async Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadUncommitted)
    {
        var contextTransaction = _dbDomainContext.Database.CurrentTransaction
                                 ?? await _dbDomainContext.Database.BeginTransactionAsync(isolationLevel);

        return contextTransaction;
    }

    public Task SaveChangesAsync() => _dbDomainContext.SaveChangesAsync();

    public IReadOnlyList<BaseDomainEvent> GetDomainEvents()
    {
        var trackedEntities = _dbDomainContext
                                  .ChangeTracker
                                  .Entries<Entity>()
                                  .Select(entry => entry.Entity)
                                  .Where(x => x.DomainEvents.Any())
                                  .AsListExt();

        var domainEvents = trackedEntities.SelectMany(x => x.DomainEvents).AsListExt();

        // clear events
        trackedEntities.ForEach(x => x.ClearDomainEvents());

        // add & clear events
        domainEvents.AddRange(_requestEventBuffer.GetEvents());

        return domainEvents;
    }

    public void AddEvent(BaseDomainEvent @event) =>
        AddEvent([@event]);

    public void AddEvent(IReadOnlyList<BaseDomainEvent> events) =>
        _requestEventBuffer.Add(events);
}

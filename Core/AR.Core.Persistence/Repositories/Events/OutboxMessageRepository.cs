using System.Linq.Expressions;
using AR.Core.Persistence.Context;
using AR.Domain.Events;
using AR.NetExt.Utils.Collections;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;

namespace AR.Core.Persistence.Repositories.Events;

public interface IOutboxMessageRepository
{
    Task<IReadOnlyList<OutboxMessageEntity>> GetAllAsync(Expression<Func<OutboxMessageEntity, bool>> predicate);

    ValueTask AddAsync(OutboxMessageEntity entity, CancellationToken ct);
}

[UsedImplicitly]
internal sealed class OutboxMessageRepository : IOutboxMessageRepository
{
    private readonly DbSet<OutboxMessageEntity> _dbSet;

    public OutboxMessageRepository(DbDomainContext context) => _dbSet = context.Set<OutboxMessageEntity>();

    public async Task<IReadOnlyList<OutboxMessageEntity>> GetAllAsync(Expression<Func<OutboxMessageEntity, bool>> predicate)
    {
        var entities = await _dbSet.Where(predicate).ToListAsync();
        return entities.AsReadOnlyListExt();
    }

    public async ValueTask AddAsync(OutboxMessageEntity entity, CancellationToken ct) =>
        await _dbSet.AddAsync(entity, ct);
}

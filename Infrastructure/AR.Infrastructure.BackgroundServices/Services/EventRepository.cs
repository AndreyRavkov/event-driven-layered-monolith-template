using System.Data;
using AR.Core.Events;
using AR.Infrastructure.BackgroundServices.Models;
using AR.Shared.Options;
using Dapper;
using Microsoft.Data.Sqlite;

namespace AR.Infrastructure.BackgroundServices.Services;

internal interface IEventRepository
{
    Task<EventEntity?> GetEventEntityAsync(CancellationToken ct);

    Task UpdateStatusAsync(EventEntity entity, EventStatus status, CancellationToken ct);
}

internal sealed class EventRepository : IEventRepository
{
    private readonly DataBaseSettings _dbSettings;

    public EventRepository(DataBaseSettings dbSettings) =>
        _dbSettings = dbSettings;

    public async Task<EventEntity?> GetEventEntityAsync(CancellationToken ct)
    {
        const int maxAttempts = 10;
        var lockedUntil = DateTime.UtcNow.AddMinutes(3);
        var nextAttemptOn = DateTime.UtcNow.AddMinutes(5);
        const string sql = """
                           UPDATE outbox_messages
                             SET status_id = 10 /* Processing */
                                ,locked_until = @lockedUntil
                                ,next_attempt_on = @nextAttemptOn
                                ,attempts = attempts + 1
                           WHERE id =
                                 (SELECT id
                                   FROM outbox_messages
                                   WHERE active = 1
                                       AND attempts < @maxAttempts
                                       AND status_id NOT IN (20, 30) /* Processed, Failed */
                                       AND
                                           ((next_attempt_on IS NULL OR next_attempt_on <= strftime('%Y-%m-%d %H:%M:%f', 'now'))
                                               OR locked_until < strftime('%Y-%m-%d %H:%M:%f', 'now'))
                                       ORDER BY id
                                       LIMIT 1)
                           RETURNING
                               id AS Id
                               ,entity_id AS EntityId
                               ,event_type_name AS EventTypeName
                               ,payload AS Payload
                               ,occurred_on AS OccurredOn
                               ,status_id AS StatusId
                               ,attempts AS Attempts
                               ,next_attempt_on AS NextAttemptOn
                               ,lock_token AS LockToken
                               ,locked_until AS LockedUntil
                               ,last_error AS LastError
                               ,correlation_id AS CorrelationId
                               ,updated_on AS UpdatedOn
                               ,active as Active
                           """;
        var parameters = new
        {
            maxAttempts,
            lockedUntil,
            nextAttemptOn,
        };
        await using var connection = new SqliteConnection(_dbSettings.MainDb);
        var command = new CommandDefinition(sql, parameters, cancellationToken: ct, commandType: CommandType.Text);
        return await connection.QueryFirstOrDefaultAsync<EventEntity>(command);
    }

    public async Task UpdateStatusAsync(EventEntity entity, EventStatus status, CancellationToken ct)
    {
        const string sql = """
                               UPDATE outbox_messages
                               SET status_id = @status
                                    ,updated_on = @updatedOn
                                    ,change_source = @changeSource
                               WHERE id = @id
                           """;
        await using var connection = new SqliteConnection(_dbSettings.MainDb);
        var parameters = new
        {
            id = entity.Id,
            updatedOn = DateTime.UtcNow,
            changeSource = $"{nameof(EventRepository)}.{nameof(UpdateStatusAsync)}",
            status,
        };
        var command = new CommandDefinition(sql, parameters, cancellationToken: ct, commandType: CommandType.Text);
        await connection.ExecuteAsync(command);
    }
}

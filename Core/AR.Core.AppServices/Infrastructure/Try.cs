using AR.Core.Persistence.Context;

namespace AR.Core.AppServices.Infrastructure;

internal static class Try
{
    internal static async Task CommitAsync(this IUnitOfWork unitOfWork, Action action)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        try
        {
            action();

            var events = unitOfWork.GetDomainEvents();
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPreEventsAsync(events);
            }

            // to set entity state
            await unitOfWork.SaveChangesAsync();

            // dispatch post events before commit, due outbox pattern usage
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPostEventsAsync(events);
            }

            await unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    internal static async Task CommitAsync(this IUnitOfWork unitOfWork, Func<Task> action)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        try
        {
            await action();

            var events = unitOfWork.GetDomainEvents();
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPreEventsAsync(events);
            }

            // to set entity state
            await unitOfWork.SaveChangesAsync();

            // dispatch post events before commit, due outbox pattern usage
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPostEventsAsync(events);
            }

            await unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    internal static async Task<T> CommitAsync<T>(this IUnitOfWork unitOfWork, Func<Task<T>> action)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        try
        {
            var result = await action();

            var events = unitOfWork.GetDomainEvents();
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPreEventsAsync(events);
            }

            // to set entity state
            await unitOfWork.SaveChangesAsync();

            // dispatch post events before commit, due outbox pattern usage
            if (events.Any())
            {
                await unitOfWork.EventDispatcher.DispatchPostEventsAsync(events);
            }

            await unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

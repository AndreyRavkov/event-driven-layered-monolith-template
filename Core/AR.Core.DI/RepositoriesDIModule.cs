using AR.Core.Persistence.Context;
using AR.Core.Persistence.Handlers;
using AR.Core.Persistence.Interceptors;
using AR.Core.Persistence.Repositories;
using AR.Shared.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace AR.Core.DI;

internal static class RepositoriesDIModule
{
    private const string RepositoryPostfix = "Repository";
    private const string QueryHandlerPostfix = "QueryHandler";
    private const string CommandHandlerPostfix = "CommandHandler";

    internal static void Load(IServiceCollection services)
    {
        LoadCustomDiServices(services);

        services.AddScopedServicesFromAssemblyExt(typeof(IRepository<>).Assembly, RepositoryPostfix);
        services.AddScopedServicesFromAssemblyExt(typeof(BaseHandler).Assembly, QueryHandlerPostfix);
        services.AddScopedServicesFromAssemblyExt(typeof(BaseHandler).Assembly, CommandHandlerPostfix);
    }

    private static void LoadCustomDiServices(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRequestEventBuffer, RequestEventBuffer>();
        services.AddScoped<IEventDispatcher, EventDispatcher>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddSingleton<UpdateAuditableEntityInterceptor>();
    }
}

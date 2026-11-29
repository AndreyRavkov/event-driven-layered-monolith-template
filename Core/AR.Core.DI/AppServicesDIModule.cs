using AR.Core.AppServices.Infrastructure;
using AR.Core.Persistence.Context;
using AR.Shared.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace AR.Core.DI;

public static class AppServicesDIModule
{
    private const string AppServicePostfix = "AppService";
    private const string DomainServicePostfix = "DomainService";

    public static void Load(IServiceCollection services, string mainDb)
    {
        // load services
        services.AddScopedServicesFromAssemblyExt(typeof(Try).Assembly, AppServicePostfix);
        services.AddScopedServicesFromAssemblyExt(typeof(Try).Assembly, DomainServicePostfix);

        DbContextConfiguration.LoadDbContext(services, mainDb);
        RepositoriesDIModule.Load(services);
        EventHandlersDIModule.Load(services);
    }
}

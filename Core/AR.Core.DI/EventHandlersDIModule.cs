using AR.Core.EventHandlers.Integrations.Users;
using AR.Core.EventHandlers.Users;
using AR.Shared.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace AR.Core.DI;

internal static class EventHandlersDIModule
{
    private const string EventHandlerPostfix = "EventHandler";
    private const string IntegrationEventHandlerPostfix = "IntegrationEventHandler";

    public static void Load(IServiceCollection services)
    {
        services.AddScopedServicesFromAssemblyExt(typeof(UserLoginEventHandler).Assembly, EventHandlerPostfix);
        services.AddScopedServicesFromAssemblyExt(typeof(UsersListIntegrationEventHandler).Assembly, IntegrationEventHandlerPostfix);
    }
}

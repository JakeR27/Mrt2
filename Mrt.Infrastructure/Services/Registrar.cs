
using Microsoft.Extensions.DependencyInjection;
using Mrt.Application;

namespace Mrt.Infrastructure.Services
{
    public static class Registrar
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddTransient<IPublicSessionService, PublicSessionService>();
            return services;
        }
    }
}

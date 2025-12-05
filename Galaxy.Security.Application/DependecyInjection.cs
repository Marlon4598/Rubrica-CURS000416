using Galaxy.Security.Application.InPorts.Reclamo;
using Galaxy.Security.Application.UseCases.Reclamo;
using Microsoft.Extensions.DependencyInjection;

namespace Galaxy.Security.Application
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICreateReclamoUseCase, CreateReclamoUseCase>();
            services.AddScoped<IGetReclamoByCodeUseCase, GetReclamoByCodeUseCase>();
            return services;
        }
    }
}

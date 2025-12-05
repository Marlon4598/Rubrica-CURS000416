using Galaxy.Security.Domain.OutPort.Persistence;
using Galaxy.Security.Domain.OutPort.Secrets;
using Galaxy.Security.Infraestructure.Adapters.Persistence;
using Galaxy.Security.Infraestructure.Adapters.Services;
using Galaxy.Security.Infraestructure.Configurations.Context;
using Galaxy.Security.Infraestructure.Configurations.Secrets;
using Galaxy.Security.Shared.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Galaxy.Security.Infraestructure
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {

            // Integrar Vault
            services.AddVaultSecrets(configuration);

            var sp = services.BuildServiceProvider();
            var secretProvider = sp.GetRequiredService<IVaultSecretsProvider>();
            var secrets = secretProvider.GetSecretsAsync().GetAwaiter().GetResult(); // sincronizar

            // Inyección del contexto de base de datos
            services.AddDbContext<IdentityDbContext>((sp, options) =>
            {
                var cs = secrets["DbSecurity"];
                options.UseNpgsql(cs);
            });

            //services.AddSingleton<IConnectionMultiplexer>(sp =>
            //{
            //    var redisCon = secrets["RedisConnection"];
            //    return ConnectionMultiplexer.Connect(redisCon);
            //});

            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var cs = config.GetConnectionString("Redis")
                         ?? Environment.GetEnvironmentVariable("ConnectionStrings__Redis")
                         ?? "127.0.0.1:6379,abortConnect=false";

                var opts = ConfigurationOptions.Parse(cs);
                opts.AbortOnConnectFail = false;
                opts.ConnectRetry = 5;
                opts.ConnectTimeout = 10000;
                opts.SyncTimeout = 10000;
                opts.ReconnectRetryPolicy = new ExponentialRetry(5000);

                return ConnectionMultiplexer.Connect(opts);
            });

            services.AddScoped<IReclamoRepository, ReclamoRepository>();

            return services;
        }
    }
}

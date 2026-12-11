using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Infrastructure.Caching;
using AbySalto.Mid.Infrastructure.ExternalServices.DummyJson;
using AbySalto.Mid.Infrastructure.Persistence;
using AbySalto.Mid.Infrastructure.Persistence.Repositories;
using AbySalto.Mid.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace AbySalto.Mid.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddDatabase(configuration)
                .AddSecurity(configuration)
                .AddServices(configuration);
        }

        private static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<DummyJsonOptions>()
                .Bind(configuration.GetSection(DummyJsonOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddHttpClient<DummyJsonProductCatalog>((sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<DummyJsonOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                    // Timeouts are enforced by the resilience pipeline below.
                    client.Timeout = Timeout.InfiniteTimeSpan;
                })
                .AddStandardResilienceHandler()
                .Configure((resilience, sp) =>
                {
                    var attempt = TimeSpan.FromSeconds(
                        sp.GetRequiredService<IOptions<DummyJsonOptions>>().Value.TimeoutSeconds);

                    resilience.AttemptTimeout.Timeout = attempt;
                    resilience.TotalRequestTimeout.Timeout = attempt * 3;
                    // The circuit breaker's sampling window must be at least twice the attempt timeout.
                    resilience.CircuitBreaker.SamplingDuration =
                        TimeSpan.FromTicks(Math.Max(TimeSpan.FromSeconds(30).Ticks, (attempt * 2).Ticks));
                });

            // Callers get the DummyJSON client wrapped in a caching decorator.
            services.AddOptions<ProductCacheOptions>()
                .Bind(configuration.GetSection(ProductCacheOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddHybridCache();
            services.AddTransient<IProductCatalog>(sp => ActivatorUtilities.CreateInstance<CachedProductCatalog>(
                sp, sp.GetRequiredService<DummyJsonProductCatalog>()));

            return services;
        }

        private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            services.AddDbContext<AppDbContext>(options => options
                .UseSqlServer(connectionString, sql =>
                    sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))
                // EF logs every failed SaveChanges as an error, including unique-key violations we translate to
                // ConflictException and handle. Failures nobody handles are still logged by the global
                // exception handler as 500s.
                .ConfigureWarnings(w => w.Log((CoreEventId.SaveChangesFailed, LogLevel.Debug))));

            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFavoriteRepository, FavoriteRepository>();
            services.AddScoped<IBasketRepository, BasketRepository>();

            return services;
        }

        private static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<ITokenService, JwtTokenService>();

            return services;
        }
    }
}

using AspNetCoreRateLimit;
namespace XmlIsValid__API.Middlerware
{
    public static class RateLimitingMiddleware
    {
        public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {  services.AddMemoryCache();

            //carrega as configurações do appsettings.json
            services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimitingSettings"));
            services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));

            //registra os serviços de rate limiting baseados em memória
            services.AddInMemoryRateLimiting();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

            return services;
        }
        public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder app)
        {
            app.UseIpRateLimiting();
            return app;
        }
    }
}

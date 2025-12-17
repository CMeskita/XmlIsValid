using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_INFRA.ContextDbs;
using XmlIsValid_INFRA.Repositoires;

namespace XmlIsValid__API.Middlerware
{
    public static class PersistenceDependency
    {
        private static string _database = "";
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            // _database = Environment.GetEnvironmentVariable("_USER_DATABASE") + "";
            // services.AddDbContext<PostgreContext>(opt => opt.UseNpgsql(_database));

            services.AddScoped<Context>();

            //Repositorys
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IXmlRepository, XmlRepository>();
      

            //Patterns
            services.AddScoped<IUnitofWork, UnitofWork>();
        }
    }
}

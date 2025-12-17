using XmlIsValid_CORE.Handler.Commands;
using XmlIsValid_CORE.Handler.Core;
using XmlIsValid_CORE.Handler.Features.XsdValid;
using XmlIsValid_CORE.Handler.Responses;

namespace XmlIsValid__API.Middlerware
{
    public static class FeatureDependency
    {
        public static void AddApplication(this IServiceCollection services)
        {
            //registra todos os handlers dentro da aplicação
            services.AddSingleton<MediatorService>();

            // Registra todos os handlers 
            services.AddTransient<IHandler<XsdCommand, Response>, SaveXsdHandler>();
            services.AddTransient<IHandler<XsdCommandId, Response>, DeleteXsdHandler>();
            services.AddTransient<IHandler<XsdCommandFile, ResponseResultin>, ValidXmlNfeHandler>();
        }
    }
}

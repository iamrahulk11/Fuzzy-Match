using domain.Wrapper;
using FuzzyMatch.Interface;
using FuzzyMatch.Repository;
using FuzzyMatch.Service;
using Microsoft.Extensions.DependencyInjection;
namespace infinity_schedular.Handlers
{
    public static class dependencyInjectionHandler
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // register services
            services.AddLogging();
            services.AddScoped<fuzzyMatchScore>();
            services.AddScoped<AppWorker>();

            services.AddScoped<ICommon, CommonRepository>();
           
            return services;
        }
        
    }
}

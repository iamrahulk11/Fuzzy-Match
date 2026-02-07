using FuzzyMatch.Service;
using infinity_schedular.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

class Program
{
    static void Main(string[] args)
    {
        string _module = string.Empty;
        IHost _builder = Host.CreateDefaultBuilder().ConfigureAppConfiguration((context, config) =>
        {
            //adding appsetting file according to environment variable
            config.SetBasePath(Directory.GetCurrentDirectory())
                  .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                  .AddEnvironmentVariables();

        }).ConfigureServices((context, services) =>
        {
            dependencyInjectionHandler.AddInfrastructure(services);
        })
        .Build();

        var svc = ActivatorUtilities.CreateInstance<AppWorker>(_builder.Services);
        svc.Worker();

        Environment.Exit(0);
    }  
}
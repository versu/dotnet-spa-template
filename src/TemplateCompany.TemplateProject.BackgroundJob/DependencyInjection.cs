using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.BackgroundJob;

public static class DependencyInjection
{
    public static IServiceCollection AddBackgroundJob(this IServiceCollection services)
    {
        // Application Service
        services.Scan(scan => scan
           .FromAssemblies(Assembly.GetExecutingAssembly())
           .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Job")))
           .AsSelf()
           .WithScopedLifetime()
        );

        return services;
    }
}

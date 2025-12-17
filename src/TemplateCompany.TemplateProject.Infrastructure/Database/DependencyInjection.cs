using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Infrastructure.Database;

public static class DependencyInjection
{
    public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var env = configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT");
        services.AddDbContext<DBNameDBContext>(options =>
            {
#if (db == sqlserver)
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlServerOptions => sqlServerOptions.CommandTimeout(120));
#elif (db == postgres)
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npgsqlOptions => npgsqlOptions.CommandTimeout(120));
#endif

                if (env == "Local")
                {
                    options.EnableSensitiveDataLogging();
                }
            });
    }
}

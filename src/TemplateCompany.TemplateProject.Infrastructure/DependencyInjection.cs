using TemplateCompany.TemplateProject.Infrastructure.Database;
using TemplateCompany.TemplateProject.Infrastructure.FileClient;
using TemplateCompany.TemplateProject.Infrastructure.QueryService;
using TemplateCompany.TemplateProject.Infrastructure.Repositories;
#if (useJobWorker)
using TemplateCompany.TemplateProject.Hangfire;
using Microsoft.EntityFrameworkCore;
#endif
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Infrastructure;

/// <summary>
/// インフラストラクチャ関連サービスの依存関係注入用の拡張クラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// インフラストラクチャ関連サービスを登録します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    /// <param name="configuration">構成情報</param>
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddRepository();
        services.AddQueryService();
        services.AddFileClient();
#if (useJobWorker)
        services.AddScoped<DbContext, RRV7PlaygroundDBContext>();
        services.AddHangfireUtility();
#endif
        // services.AddReportApiClient(configuration);
    }
}

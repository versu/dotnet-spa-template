using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Hangfire;

/// <summary>
/// 依存性注入拡張クラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Hangfireユーティリティをサービスコレクションに追加します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    public static void AddHangfireUtility(this IServiceCollection services)
    {
        services.AddScoped<IJobQueueClient, JobQueueClient>();
    }
}

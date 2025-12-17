using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Domain.Config;

/// <summary>
/// 依存性注入設定用クラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 設定情報をサービスコレクションに追加します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    /// <param name="configuration">構成情報</param>
    /// <returns>サービスコレクション</returns>
    public static IServiceCollection AddConfig(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddOptions<SharedConfig>()
            .Bind(configuration)
            .ValidateDataAnnotations()
            .ValidateOnStart()
            .Services;
    }
}

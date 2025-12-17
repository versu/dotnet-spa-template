using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Infrastructure.QueryService;

/// <summary>
/// 依存性注入に関する拡張メソッドクラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// QueryServiceをDIコンテナに登録します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    public static void AddQueryService(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("QueryService")))
            .AsMatchingInterface()
            .WithScopedLifetime()
        );
    }
}

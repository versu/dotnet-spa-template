using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Usecase;

/// <summary>
/// 依存性注入に関する静的クラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Usecase関連のサービスをスコープライフタイムでDIコンテナに登録します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    public static void AddUsecase(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(c => c.Where(type => type.Name.EndsWith("Usecase")))
            .AsSelf()
            .WithScopedLifetime()
        );
    }
}

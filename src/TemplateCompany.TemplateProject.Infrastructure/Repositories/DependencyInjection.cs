using System.Reflection;
using TemplateCompany.TemplateProject.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Infrastructure.Repositories;

/// <summary>
/// 依存性注入拡張クラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// リポジトリ関連のサービスをDIコンテナに登録します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    public static void AddRepository(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(c => c.Where(type => type.Name.EndsWith("Repository")))
            .AsMatchingInterface()
            .WithScopedLifetime()
        );

        services.AddTransient<IUnitOfWork, UnitOfWork>();
    }
}

using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateCompany.TemplateProject.Infrastructure.FileClient;

/// <summary>
/// 依存性注入用の拡張メソッドクラス
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// ファイルクライアントをDIコンテナに登録します
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    public static void AddFileClient(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("FileClient")))
            .AsMatchingInterface()
            .WithScopedLifetime()
        );
    }
}

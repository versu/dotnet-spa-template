using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TemplateCompany.TemplateProject.OpenApi;

/// <summary>
/// Swaggerサービスを追加および設定するための拡張メソッドを提供します。
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Swaggerサービスをサービスコレクションに追加します。
    /// </summary>
    /// <param name="services">サービスコレクション</param>
    /// <param name="configuration">アプリケーション設定</param>
    /// <param name="assembly">APIプロジェクトのアセンブリ</param>
    /// <returns>設定されたサービスコレクション</returns>
    public static IServiceCollection AddSwagger(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<SwaggerGenOptions>(options =>
        {
            var xmlFile = $"{assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);
            options.SupportNonNullableReferenceTypes();
            options.NonNullableReferenceTypesAsRequired();
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // openapi-spec に operationId を含める
            options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");

            // Enum のスキーマをカスタマイズするフィルターを追加
            options.SchemaFilter<EnumSchemaFilter>();

            // APIのリクエスト・レスポンスのスキーマに同じクラス名が存在する場合に衝突を避けるため、スキーマIDをカスタマイズ
            // デフォルトでは、SwashBackleche はクラス名のみを使用するため、名前空間が異なる同名クラスがあると衝突する
            // ここでは、型の完全修飾名（名前空間を含む）を使用するように設定
            // https://stackoverflow.com/questions/61881770/invalidoperationexception-cant-use-schemaid-the-same-schemaid-is-already-us
            options.CustomSchemaIds(type => type.ToString());
        });

        return services;
    }
}

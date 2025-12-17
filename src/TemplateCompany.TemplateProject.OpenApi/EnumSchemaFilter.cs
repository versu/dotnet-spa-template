using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TemplateCompany.TemplateProject.OpenApi;

/// <summary>
/// openapi-specにEnum型のスキーマにx-enumNames拡張プロパティを出力するためのSchemaFilterです。
/// Swagger UIで列挙体の名前を表示するために使用します。
/// </summary>
public class EnumSchemaFilter : ISchemaFilter
{
    /// <summary>
    /// Enum型の場合、x-enumNames拡張プロパティに列挙体の名前リストを追加します。
    /// </summary>
    /// <param name="model">OpenAPIスキーマモデル</param>
    /// <param name="context">スキーマフィルターのコンテキスト</param>
    public void Apply(OpenApiSchema model, SchemaFilterContext context)
    {
        if (context.Type.IsEnum)
        {
            var varNamesArray = new OpenApiArray();
            foreach (var memberVal in Enum.GetValues(context.Type))
            {
                var memberName = Enum.GetName(context.Type, memberVal);
                varNamesArray.Add(new OpenApiString(memberName));
            }

            // 出力するフィールド名を指定する。
            model.Extensions.Add("x-enumNames", varNamesArray);
        }
    }
}

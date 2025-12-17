using Newtonsoft.Json;

namespace TemplateCompany.TemplateProject.Common.Enumeration;

/// <summary>
/// StringEnum型用のJSONコンバーター
/// </summary>
/// <remarks>
/// このコンバーターは、文字列をStringEnum派生型に自動変換し、
/// 未定義の値でも正常にデシリアライゼーションを行います。
/// </remarks>
public class StringEnumJsonConverter : JsonConverter
{
    /// <summary>
    /// 指定された型がStringEnum派生型かどうかを判定します
    /// </summary>
    /// <param name="objectType">変換対象の型</param>
    /// <returns>StringEnum派生型の場合はtrue、それ以外はfalse</returns>
    public override bool CanConvert(Type objectType)
    {
        return typeof(StringEnum).IsAssignableFrom(objectType);
    }

    /// <summary>
    /// JSONから StringEnum派生型のオブジェクトを読み取ります
    /// </summary>
    /// <param name="reader">JSONリーダー</param>
    /// <param name="objectType">変換先の型</param>
    /// <param name="existingValue">既存の値</param>
    /// <param name="serializer">JSONシリアライザー</param>
    /// <returns>StringEnum派生型のインスタンス</returns>
    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String)
        {
            var value = reader.Value?.ToString();
            if (!string.IsNullOrEmpty(value))
            {
                var constructor = objectType.GetConstructor([typeof(string)]);
                return constructor?.Invoke([value]);
            }
        }
        return null;
    }

    /// <summary>
    /// StringEnum派生型のオブジェクトをJSONに書き込みます
    /// </summary>
    /// <param name="writer">JSONライター</param>
    /// <param name="value">変換元のオブジェクト</param>
    /// <param name="serializer">JSONシリアライザー</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        if (value is StringEnum stringEnum)
        {
            writer.WriteValue(stringEnum.Value);
        }
        else
        {
            writer.WriteNull();
        }
    }
}

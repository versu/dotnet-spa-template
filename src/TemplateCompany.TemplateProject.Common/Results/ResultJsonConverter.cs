using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TemplateCompany.TemplateProject.Common.Results;

/// <summary>
/// Result&lt;TValue, TError&gt;のカスタムJsonConverter
/// readonly record structのシリアライズ・デシリアライズ問題を解決
/// </summary>
public class ResultJsonConverter<TValue, TError> : JsonConverter<Result<TValue, TError>>
{
    public override void WriteJson(JsonWriter writer, Result<TValue, TError> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();

        // IsSuccess/IsFailureの書き込み
        writer.WritePropertyName("IsSuccess");
        writer.WriteValue(value.IsSuccess);

        writer.WritePropertyName("IsFailure");
        writer.WriteValue(value.IsFailure);

        if (value.IsSuccess)
        {
            // 成功時: Valueを書き込み、Errorはnull
            writer.WritePropertyName("Value");
            serializer.Serialize(writer, value.Value);

            writer.WritePropertyName("Error");
            writer.WriteNull();
        }
        else
        {
            // 失敗時: Valueはnull、Errorを書き込み
            writer.WritePropertyName("Value");
            writer.WriteNull();

            writer.WritePropertyName("Error");
            serializer.Serialize(writer, value.Error);
        }

        writer.WriteEndObject();
    }

    public override Result<TValue, TError> ReadJson(JsonReader reader, Type objectType, Result<TValue, TError> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to Result<TValue, TError>");
        }

        var jsonObject = JObject.Load(reader);

        // IsSuccessの読み取り
        var isSuccessToken = jsonObject["IsSuccess"];
        if (isSuccessToken == null)
        {
            throw new JsonSerializationException("IsSuccess property is required for Result deserialization");
        }

        var isSuccess = isSuccessToken.Value<bool>();

        if (isSuccess)
        {
            // 成功の場合: Valueを読み取り
            var valueToken = jsonObject["Value"];
            TValue? deserializedValue = default;

            if (valueToken != null && valueToken.Type != JTokenType.Null)
            {
                deserializedValue = valueToken.ToObject<TValue>(serializer);
            }

            return Result.Success<TValue, TError>(deserializedValue!);
        }
        else
        {
            // 失敗の場合: Errorを読み取り
            var errorToken = jsonObject["Error"];
            if (errorToken == null || errorToken.Type == JTokenType.Null)
            {
                throw new JsonSerializationException("Error property is required for failure Result deserialization");
            }

            var deserializedError = errorToken.ToObject<TError>(serializer);
            if (deserializedError == null)
            {
                throw new JsonSerializationException("Error value cannot be null for failure Result");
            }

            return Result.Failure<TValue, TError>(deserializedError);
        }
    }
}

/// <summary>
/// Result&lt;TValue, TError&gt;用の汎用JsonConverterFactory
/// 属性ベースでの適用に使用
/// </summary>
public class ResultJsonConverterFactory : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType.IsGenericType &&
               objectType.GetGenericTypeDefinition() == typeof(Result<,>);
    }

    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        var genericArgs = objectType.GetGenericArguments();
        var converterType = typeof(ResultJsonConverter<,>).MakeGenericType(genericArgs);
        var converter = Activator.CreateInstance(converterType) as JsonConverter;

        return converter?.ReadJson(reader, objectType, existingValue, serializer)
               ?? throw new JsonSerializationException($"Failed to create converter for {objectType}");
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        if (value == null)
        {
            writer.WriteNull();
            return;
        }

        var objectType = value.GetType();
        var genericArgs = objectType.GetGenericArguments();
        var converterType = typeof(ResultJsonConverter<,>).MakeGenericType(genericArgs);
        var converter = Activator.CreateInstance(converterType) as JsonConverter;

        converter?.WriteJson(writer, value, serializer);
    }
}

using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneOf;

namespace TemplateCompany.TemplateProject.Common.OneOf;

/// <summary>
/// OneOf型用のJsonConverter Factory
/// </summary>
public class OneOfJsonConverterFactory : JsonConverter
{
    static readonly IReadOnlyDictionary<Type, string> empty = new Dictionary<Type, string>();
    static readonly Regex oneOfGenericTypeNameRegex = new("^OneOf.OneOf`[1-9]+$");

    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverterFactory() : this(empty) { }

    public OneOfJsonConverterFactory(IReadOnlyDictionary<Type, string> propertyNames)
    {
        this.propertyNames = propertyNames;
    }

    public OneOfJsonConverterFactory(params (Type Type, string PropertyName)[] propertyNames)
        : this(propertyNames.ToDictionary(tuple => tuple.Type, tuple => tuple.PropertyName)) { }

    public override bool CanConvert(Type objectType)
    {
        if (!objectType.IsGenericType)
        {
            return false;
        }

        var genericTypeDefinition = objectType.GetGenericTypeDefinition();
        return genericTypeDefinition.FullName is not null && oneOfGenericTypeNameRegex.IsMatch(genericTypeDefinition.FullName);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        var genericArguments = objectType.GetGenericArguments();
        var converterType = CreateConverterType(genericArguments);
        var converter = Activator.CreateInstance(converterType, propertyNames) as JsonConverter;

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
        var genericArguments = objectType.GetGenericArguments();
        var converterType = CreateConverterType(genericArguments);
        var converter = Activator.CreateInstance(converterType, propertyNames) as JsonConverter;

        converter?.WriteJson(writer, value, serializer);
    }

    private Type CreateConverterType(Type[] genericArguments)
    {
        var converterTypeName = genericArguments.Length switch
        {
            1 => typeof(OneOfJsonConverter<>),
            2 => typeof(OneOfJsonConverter<,>),
            3 => typeof(OneOfJsonConverter<,,>),
            4 => typeof(OneOfJsonConverter<,,,>),
            5 => typeof(OneOfJsonConverter<,,,,>),
            6 => typeof(OneOfJsonConverter<,,,,,>),
            7 => typeof(OneOfJsonConverter<,,,,,,>),
            8 => typeof(OneOfJsonConverter<,,,,,,,>),
            9 => typeof(OneOfJsonConverter<,,,,,,,,>),
            _ => throw new NotSupportedException($"OneOf with {genericArguments.Length} type arguments is not supported")
        };

        return converterTypeName.MakeGenericType(genericArguments);
    }
}

/// <summary>
/// OneOf<T0>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0> : JsonConverter<OneOf<T0>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0> ReadJson(JsonReader reader, Type objectType, OneOf<T0> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1> : JsonConverter<OneOf<T0, T1>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2> : JsonConverter<OneOf<T0, T1, T2>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3> : JsonConverter<OneOf<T0, T1, T2, T3>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3, T4>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3, T4> : JsonConverter<OneOf<T0, T1, T2, T3, T4>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3, T4> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else if (value.IsT4) { currentType = typeof(T4); currentValue = value.AsT4; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3, T4> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3, T4> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }
        else if (typeName == GetTypeName(typeof(T4)))
        {
            var value = valueToken.ToObject(typeof(T4), serializer);
            return (T4)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3, T4, T5>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3, T4, T5> : JsonConverter<OneOf<T0, T1, T2, T3, T4, T5>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3, T4, T5> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else if (value.IsT4) { currentType = typeof(T4); currentValue = value.AsT4; }
        else if (value.IsT5) { currentType = typeof(T5); currentValue = value.AsT5; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3, T4, T5> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3, T4, T5> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }
        else if (typeName == GetTypeName(typeof(T4)))
        {
            var value = valueToken.ToObject(typeof(T4), serializer);
            return (T4)value!;
        }
        else if (typeName == GetTypeName(typeof(T5)))
        {
            var value = valueToken.ToObject(typeof(T5), serializer);
            return (T5)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3, T4, T5, T6>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3, T4, T5, T6> : JsonConverter<OneOf<T0, T1, T2, T3, T4, T5, T6>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3, T4, T5, T6> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else if (value.IsT4) { currentType = typeof(T4); currentValue = value.AsT4; }
        else if (value.IsT5) { currentType = typeof(T5); currentValue = value.AsT5; }
        else if (value.IsT6) { currentType = typeof(T6); currentValue = value.AsT6; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3, T4, T5, T6> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3, T4, T5, T6> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }
        else if (typeName == GetTypeName(typeof(T4)))
        {
            var value = valueToken.ToObject(typeof(T4), serializer);
            return (T4)value!;
        }
        else if (typeName == GetTypeName(typeof(T5)))
        {
            var value = valueToken.ToObject(typeof(T5), serializer);
            return (T5)value!;
        }
        else if (typeName == GetTypeName(typeof(T6)))
        {
            var value = valueToken.ToObject(typeof(T6), serializer);
            return (T6)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3, T4, T5, T6, T7>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3, T4, T5, T6, T7> : JsonConverter<OneOf<T0, T1, T2, T3, T4, T5, T6, T7>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3, T4, T5, T6, T7> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else if (value.IsT4) { currentType = typeof(T4); currentValue = value.AsT4; }
        else if (value.IsT5) { currentType = typeof(T5); currentValue = value.AsT5; }
        else if (value.IsT6) { currentType = typeof(T6); currentValue = value.AsT6; }
        else if (value.IsT7) { currentType = typeof(T7); currentValue = value.AsT7; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3, T4, T5, T6, T7> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3, T4, T5, T6, T7> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }
        else if (typeName == GetTypeName(typeof(T4)))
        {
            var value = valueToken.ToObject(typeof(T4), serializer);
            return (T4)value!;
        }
        else if (typeName == GetTypeName(typeof(T5)))
        {
            var value = valueToken.ToObject(typeof(T5), serializer);
            return (T5)value!;
        }
        else if (typeName == GetTypeName(typeof(T6)))
        {
            var value = valueToken.ToObject(typeof(T6), serializer);
            return (T6)value!;
        }
        else if (typeName == GetTypeName(typeof(T7)))
        {
            var value = valueToken.ToObject(typeof(T7), serializer);
            return (T7)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

/// <summary>
/// OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>用のJsonConverter
/// </summary>
public class OneOfJsonConverter<T0, T1, T2, T3, T4, T5, T6, T7, T8> : JsonConverter<OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>>
{
    readonly IReadOnlyDictionary<Type, string> propertyNames;

    public OneOfJsonConverter() : this(new Dictionary<Type, string>()) { }
    public OneOfJsonConverter(IReadOnlyDictionary<Type, string> propertyNames) { this.propertyNames = propertyNames; }

    public override void WriteJson(JsonWriter writer, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Type");

        Type currentType;
        object? currentValue;

        if (value.IsT0) { currentType = typeof(T0); currentValue = value.AsT0; }
        else if (value.IsT1) { currentType = typeof(T1); currentValue = value.AsT1; }
        else if (value.IsT2) { currentType = typeof(T2); currentValue = value.AsT2; }
        else if (value.IsT3) { currentType = typeof(T3); currentValue = value.AsT3; }
        else if (value.IsT4) { currentType = typeof(T4); currentValue = value.AsT4; }
        else if (value.IsT5) { currentType = typeof(T5); currentValue = value.AsT5; }
        else if (value.IsT6) { currentType = typeof(T6); currentValue = value.AsT6; }
        else if (value.IsT7) { currentType = typeof(T7); currentValue = value.AsT7; }
        else if (value.IsT8) { currentType = typeof(T8); currentValue = value.AsT8; }
        else
        {
            throw new JsonSerializationException("OneOf value is in an invalid state");
        }

        writer.WriteValue(GetTypeName(currentType));
        writer.WritePropertyName("Value");
        serializer.Serialize(writer, currentValue);
        writer.WriteEndObject();
    }

    public override OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> ReadJson(JsonReader reader, Type objectType, OneOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            throw new JsonSerializationException("Cannot deserialize null to OneOf");
        }

        var jsonObject = JObject.Load(reader);
        var typeToken = jsonObject["Type"] ?? throw new JsonSerializationException("Type property is required");
        var valueToken = jsonObject["Value"] ?? throw new JsonSerializationException("Value property is required");
        var typeName = typeToken.Value<string>();

        if (typeName == GetTypeName(typeof(T0)))
        {
            var value = valueToken.ToObject(typeof(T0), serializer);
            return (T0)value!;
        }
        else if (typeName == GetTypeName(typeof(T1)))
        {
            var value = valueToken.ToObject(typeof(T1), serializer);
            return (T1)value!;
        }
        else if (typeName == GetTypeName(typeof(T2)))
        {
            var value = valueToken.ToObject(typeof(T2), serializer);
            return (T2)value!;
        }
        else if (typeName == GetTypeName(typeof(T3)))
        {
            var value = valueToken.ToObject(typeof(T3), serializer);
            return (T3)value!;
        }
        else if (typeName == GetTypeName(typeof(T4)))
        {
            var value = valueToken.ToObject(typeof(T4), serializer);
            return (T4)value!;
        }
        else if (typeName == GetTypeName(typeof(T5)))
        {
            var value = valueToken.ToObject(typeof(T5), serializer);
            return (T5)value!;
        }
        else if (typeName == GetTypeName(typeof(T6)))
        {
            var value = valueToken.ToObject(typeof(T6), serializer);
            return (T6)value!;
        }
        else if (typeName == GetTypeName(typeof(T7)))
        {
            var value = valueToken.ToObject(typeof(T7), serializer);
            return (T7)value!;
        }
        else if (typeName == GetTypeName(typeof(T8)))
        {
            var value = valueToken.ToObject(typeof(T8), serializer);
            return (T8)value!;
        }

        throw new JsonSerializationException($"Unknown type: {typeName}");
    }

    private string GetTypeName(Type type)
    {
        if (propertyNames.TryGetValue(type, out var customName))
        {
            return customName;
        }

        return type.Name;
    }
}

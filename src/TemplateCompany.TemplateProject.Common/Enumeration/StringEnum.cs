using Newtonsoft.Json;

namespace TemplateCompany.TemplateProject.Common.Enumeration;

/// <summary>
/// 文字列列挙型の基底クラス
/// </summary>
/// <remarks>
/// このクラスは、文字列を基にした列挙型を定義するための基底クラスです。
/// </remarks>
/// <example>
/// <code>
/// public record CustomCode : StringEnum
/// {
///     /// <summary>
///     /// 種別A
///     /// </summary>
///     public static readonly CustomCode TypeA = new("01");
///
///     /// <summary>
///     /// 種別B
///     /// </summary>
///     public static readonly CustomCode TypeB = new("02");
///
///     public CustomCode(string value) : base(value) { }
/// }
/// </code>
/// </example>
[JsonConverter(typeof(StringEnumJsonConverter))]
public abstract record StringEnum
{
    /// <summary>
    /// 列挙値
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// StringEnum クラスの新しいインスタンスを初期化します
    /// </summary>
    /// <param name="value">列挙値</param>
    protected StringEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// 列挙値を文字列として返します
    /// </summary>
    /// <returns>列挙値の文字列</returns>
    public sealed override string ToString() => Value;
}

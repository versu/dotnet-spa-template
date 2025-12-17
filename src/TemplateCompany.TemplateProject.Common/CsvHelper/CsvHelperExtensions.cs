using CsvHelper;

namespace TemplateCompany.TemplateProject.Common.CsvHelper;

/// <summary>
/// CsvHelper拡張メソッド
/// </summary>
public static class CsvHelperExtensions
{
    /// <summary>
    /// 指定したフィールド名の値を取得し、存在しない場合はフォールバック値を返します
    /// </summary>
    /// <typeparam name="T">取得する値の型</typeparam>
    /// <param name="csv">CsvReaderインスタンス</param>
    /// <param name="name">フィールド名</param>
    /// <param name="fallbackValue">フィールドが存在しない場合に返す値</param>
    /// <returns>取得した値またはフォールバック値</returns>
    public static T GetOptionalValue<T>(this CsvReader csv, string name, T fallbackValue = default!) where T : IConvertible
    {
        return csv.TryGetField<T>(name, out var value) ? value : fallbackValue;
    }
}

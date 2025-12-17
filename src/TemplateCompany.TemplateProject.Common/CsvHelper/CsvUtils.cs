using System.Text;
using CsvHelper;
using CsvHelper.Configuration;

namespace TemplateCompany.TemplateProject.Common.CsvHelper;

/// <summary>
/// CSVに関するユーティリティ
/// </summary>
public static class CsvUtils
{
    /// <summary>
    /// 指定したレコードのリストをCSV形式のバイト配列に変換します
    /// </summary>
    /// <typeparam name="T">レコードの型</typeparam>
    /// <param name="records">出力対象のレコードのリスト</param>
    /// <param name="encoding">出力時のエンコーディング</param>
    /// <param name="configuration">CSV設定（省略時はデフォルト設定を使用）</param>
    /// <returns>CSVデータのバイト配列を返却します</returns>
    public static byte[] WriteRecords<T>(IEnumerable<T> records, Encoding encoding, CsvConfiguration? configuration = null)
    {
        configuration ??= new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            // ヘッダ行を出力する
            HasHeaderRecord = true,

            // 区切り文字をカンマに設定する
            Delimiter = ",",

            // 全てのフィールドをダブルクォーテーションで囲む
            ShouldQuote = context => true

        };
        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream, encoding);
        using var csv = new CsvWriter(writer, configuration);
        csv.WriteRecords(records);
        writer.Flush();
        return memoryStream.ToArray();
    }
}

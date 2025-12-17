namespace TemplateCompany.TemplateProject.Common.Results;

/// <summary>
/// 結果オブジェクトを作成するための静的ファクトリメソッドを提供します。
/// </summary>
public static class Result
{
    /// <summary>
    /// 成功の結果を作成します。
    /// </summary>
    /// <typeparam name="TValue">値の型</typeparam>
    /// <typeparam name="TError">エラーの型</typeparam>
    /// <param name="value">成功時の値</param>
    /// <returns>成功の結果</returns>
    public static Result<TValue, TError> Success<TValue, TError>(TValue value) => new(value);

    /// <summary>
    /// 失敗の結果を作成します。
    /// </summary>
    /// <typeparam name="TValue">値の型</typeparam>
    /// <typeparam name="TError">エラーの型</typeparam>
    /// <param name="error">失敗時のエラー</param>
    /// <returns>失敗の結果</returns>
    public static Result<TValue, TError> Failure<TValue, TError>(TError error) => new(error);
}

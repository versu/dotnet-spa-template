using Newtonsoft.Json;

namespace TemplateCompany.TemplateProject.Common.Results;

/// <summary>
/// 成功または失敗の結果を表す構造体です。
/// </summary>
[JsonConverter(typeof(ResultJsonConverterFactory))]
public readonly record struct Result<TValue, TError>
{
    private readonly TValue? value;
    private readonly TError? error;

    /// <summary>
    /// 結果が成功かどうかを示すフラグを取得します。
    /// </summary>
    public bool IsSuccess { get; }
    /// <summary>
    /// 結果が失敗かどうかを示すフラグを取得します。
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// 成功時の値を取得します。
    /// </summary>
    /// <exception cref="InvalidOperationException">結果が失敗の場合にアクセスするとスローされます。</exception>
    public TValue Value => IsSuccess
        ? value!
        : default!;

    /// <summary>
    /// 失敗時のエラーを取得します。
    /// </summary>
    /// <exception cref="InvalidOperationException">結果が成功の場合にアクセスするとスローされます。</exception>
    public TError Error => IsFailure
        ? error!
        : default!;

    /// <summary>
    /// 成功の結果を初期化します。
    /// </summary>
    /// <param name="value">成功時の値</param>
    internal Result(TValue value)
    {
        IsSuccess = true;
        this.value = value;
        error = default;
    }

    /// <summary>
    /// 失敗の結果を初期化します。
    /// </summary>
    /// <param name="error">失敗時のエラー</param>
    internal Result(TError error)
    {
        IsSuccess = false;
        value = default;
        this.error = error;
    }

    /// <summary>
    /// 成功または失敗の結果に基づいて処理を行います。
    /// </summary>
    /// <typeparam name="TResult">処理結果の型</typeparam>
    /// <param name="onSuccess">成功時の処理</param>
    /// <param name="onFailure">失敗時の処理</param>
    /// <returns>処理結果</returns>
    public TResult Match<TResult>(
        Func<TValue, TResult> onSuccess,
        Func<TError, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess(Value) : onFailure(Error);
    }

    /// <summary>
    /// 成功時の値を新しい値に変換します。
    /// </summary>
    /// <typeparam name="TNewValue">新しい値の型</typeparam>
    /// <param name="mapper">変換関数</param>
    /// <returns>変換後の結果</returns>
    public Result<TNewValue, TError> Map<TNewValue>(Func<TValue, TNewValue> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        return IsSuccess
            ? Result.Success<TNewValue, TError>(mapper(Value))
            : Result.Failure<TNewValue, TError>(Error);
    }
}

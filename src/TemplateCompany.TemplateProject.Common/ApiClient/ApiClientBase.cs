using System.Text;
using TemplateCompany.TemplateProject.Common.Results;
using Newtonsoft.Json;

namespace TemplateCompany.TemplateProject.Common.ApiClient;

/// <summary>
/// 外部APIとの通信のための基底クラスです。
/// GET/POSTリクエストの送信やレスポンスのハンドリングを共通化します。
/// </summary>
public abstract class ApiClientBase
{
    /// <summary>
    /// Httpクライアント
    /// </summary>
    private readonly HttpClient httpClient;

    /// <summary>
    /// <see cref="ApiClientBase"/> クラスの新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="httpClient">HTTPクライアント</param>
    public ApiClientBase(
        HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /// <summary>
    /// GETリクエストを送信します。
    /// ネットワークエラー等で接続先がレスポンスを返せない場合は例外をthrowします
    /// </summary>
    /// <typeparam name="TRequest">リクエストパラメータの型</typeparam>
    /// <typeparam name="TResponse">レスポンスの型</typeparam>
    /// <param name="endpoint">リクエスト先のエンドポイント</param>
    /// <param name="request">リクエストパラメータ</param>
    /// <returns>GETリクエストの結果レスポンス</returns>
    protected async Task<Result<TResponse, HttpResponseMessage>> GetAsync<TRequest, TResponse>(string endpoint, TRequest request)
    {
        var queryString = ToQueryString(request);

        var response = await httpClient.GetAsync($"{endpoint}{queryString}");
        return await HandleHttpResponse<TResponse>(response);
    }

    /// <summary>
    /// POSTリクエストを送信します。
    /// ネットワークエラー等で接続先がレスポンスを返せない場合は例外をthrowします
    /// </summary>
    /// <typeparam name="TRequest">リクエストパラメータの型</typeparam>
    /// <typeparam name="TResponse">レスポンスの型</typeparam>
    /// <param name="url">リクエスト先のURL</param>
    /// <param name="request">リクエストパラメータ</param>
    /// <returns>POSTリクエストの結果レスポンス</returns>
    protected async Task<Result<TResponse, HttpResponseMessage>> PostAsync<TRequest, TResponse>(string url, TRequest request)
    {
        var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(url, content);
        return await HandleHttpResponse<TResponse>(response);
    }

    /// <summary>
    /// HTTPレスポンスを処理し、結果を返します。
    /// </summary>
    /// <typeparam name="TResponse">レスポンスの型</typeparam>
    /// <param name="response">HTTPレスポンス</param>
    /// <returns>処理結果</returns>
    private async Task<Result<TResponse, HttpResponseMessage>> HandleHttpResponse<TResponse>(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            if (typeof(TResponse) == typeof(byte[]))
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                return Result.Success<TResponse, HttpResponseMessage>((TResponse)(object)bytes);
            }
            else
            {
                var json = await response.Content.ReadAsStringAsync();
                return Result.Success<TResponse, HttpResponseMessage>(JsonConvert.DeserializeObject<TResponse>(json)!);
            }
        }

        // ステータスコードが200系でない時
        return Result.Failure<TResponse, HttpResponseMessage>(response);
    }

    /// <summary>
    /// オブジェクトをクエリ文字列に変換します。
    /// </summary>
    /// <typeparam name="T">リクエストパラメータの型</typeparam>
    /// <param name="request">リクエストパラメータ</param>
    /// <returns>クエリ文字列</returns>
    private string ToQueryString<T>(T request)
    {
        var param = JsonConvert.SerializeObject(request);
        var dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(param)!;

        var queryString = string.Join("&",
            dic.Where(d => d.Value != null)
               .Select(d => $"{Uri.EscapeDataString(d.Key)}={Uri.EscapeDataString(d.Value!.ToString()!)}")
        );

        return string.IsNullOrEmpty(queryString) ? "" : "?" + queryString;
    }
}

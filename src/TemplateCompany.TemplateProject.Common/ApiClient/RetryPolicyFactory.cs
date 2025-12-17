using Polly;
using Polly.Extensions.Http;
using Polly.Retry;

namespace TemplateCompany.TemplateProject.Common.ApiClient;

/// <summary>
/// 汎用的なリトライポリシーのファクトリ
/// </summary>
public static class RetryPolicyFactory
{
    /// <summary>
    /// 一時的な障害に対応する非同期リトライポリシーを返します
    /// 3回まで指数バックオフとジッターを組み合わせて再試行します
    /// </summary>
    public static AsyncRetryPolicy<HttpResponseMessage> CreateDefault() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: static retryAttempt =>
                {
                    // 指数バックオフの基本値を計算
                    var baseDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));

                    // 基本値の0%～20%のランダムなジッターを追加
                    var jitterSeconds = baseDelay.TotalSeconds * Random.Shared.NextDouble() * 0.2;

                    return baseDelay + TimeSpan.FromSeconds(jitterSeconds);
                }
            );
}

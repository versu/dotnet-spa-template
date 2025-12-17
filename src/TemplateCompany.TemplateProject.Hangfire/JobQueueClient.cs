using System.Linq.Expressions;
using System.Reflection;
using Hangfire;
#if (db == sqlserver)
using Hangfire.SqlServer;
#elif (db == postgres)
using Hangfire.PostgreSql;
using Hangfire.PostgreSql.Factories;
#endif
using Microsoft.EntityFrameworkCore;

namespace TemplateCompany.TemplateProject.Hangfire;

/// <summary>
/// ジョブキュークライアントのインターフェース
/// </summary>
public interface IJobQueueClient
{
    /// <summary>
    /// BackgroundJobClientを設定します
    /// </summary>
    /// <remarks >通常はDIコンテナで注入されるため、外部から設定する必要はありません。HangfireDBとビジネスDBを同一トランザクションで更新したい場合に使用します</remarks>
    /// <examples>
    /// <code>
    ///    using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
    ///    {
    ///        var connection = dBContext.Database.GetDbConnection();
    ///        // Hangfireバックグラウンドジョブ（ビジネスDBと同じ接続を使用）
    ///        var storage = new SqlServerStorage(connection);
    ///        var backgroundJobClient = new BackgroundJobClient(storage);
    ///        try
    ///        {
    ///            // ビジネスDBに対する更新
    ///            await Hogerepository.Save(HogeEntity);
    ///
    ///            // ヤマト配送伝票作成ジョブをキューに登録する
    ///            backgroundJobQueueClient.Enqueue<CreateYamatoShippingLabelJob>(job => job.Execute(shippingNumber));
    ///
    ///            scope.Complete();
    ///        }
    ///    }
    /// </code>
    /// </examples>

    /// <summary>
    /// ジョブを即時実行としてキューに登録します
    /// </summary>
    /// <typeparam name="TJob">ジョブ型</typeparam>
    /// <param name="methodCall">実行メソッド式</param>
    /// <returns>ジョブID</returns>
    string Enqueue<TJob>(Expression<Action<TJob>> methodCall) where TJob : class;

    /// <summary>
    /// 非同期ジョブを即時実行としてキューに登録します
    /// </summary>
    /// <typeparam name="TJob">ジョブ型</typeparam>
    /// <param name="methodCall">実行メソッド式</param>
    /// <returns>ジョブID</returns>
    string Enqueue<TJob>(Expression<Func<TJob, Task>> methodCall) where TJob : class;

    /// <summary>
    /// ジョブを即時実行としてキューに登録します
    /// </summary>
    /// <param name="methodCall">実行メソッド式</param>
    /// <returns>ジョブID</returns>
    string Enqueue(Expression<Action> methodCall);

    /// <summary>
    /// ジョブを指定時刻にスケジューリングします
    /// </summary>
    /// <typeparam name="TJob">ジョブ型</typeparam>
    /// <param name="methodCall">実行メソッド式</param>
    /// <param name="enqueueAt">実行時刻</param>
    /// <returns>ジョブID</returns>
    string Schedule<TJob>(Expression<Action<TJob>> methodCall, DateTimeOffset enqueueAt) where TJob : class;

    /// <summary>
    /// 定期実行ジョブを追加または更新します
    /// </summary>
    /// <typeparam name="TJob">ジョブ型</typeparam>
    /// <param name="recurringJobId">定期ジョブID</param>
    /// <param name="methodCall">実行メソッド式</param>
    /// <param name="cronExpression">Cron式</param>
    /// <param name="timeZone">タイムゾーン</param>
    void RecurringJobAddOrUpdate<TJob>(string recurringJobId, Expression<Action<TJob>> methodCall, string cronExpression, TimeZoneInfo timeZone) where TJob : class;
}

/// <summary>
/// ジョブキュークライアント
/// </summary>
public class JobQueueClient : IJobQueueClient
{
    private readonly BackgroundJobClient backgroundJobClient;

    /// <summary>
    /// BackgroundJobQueueClient を生成します
    /// </summary>
    /// <param name="dBContext">アプリケーションのデータベースコンテキスト</param>
    public JobQueueClient(
        DbContext dBContext)
    {
#if (db == sqlserver)
        var backgroundJobClient = new BackgroundJobClient(new SqlServerStorage(dBContext.Database.GetDbConnection()));
#elif (db == postgres)
        var backgroundJobClient = new BackgroundJobClient(new PostgreSqlStorage(new NpgsqlConnectionFactory(dBContext.Database.GetDbConnection().ConnectionString, new PostgreSqlStorageOptions())));
#endif

        this.backgroundJobClient = backgroundJobClient;
    }

    /// <inheritdoc />
    public string Enqueue<TJob>(Expression<Action<TJob>> methodCall) where TJob : class
    {
        return backgroundJobClient is null ?
        BackgroundJob.Enqueue<TJob>(
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>(),
            methodCall: methodCall) :
        backgroundJobClient.Enqueue<TJob>(
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>(),
            methodCall: methodCall);
    }

    /// <inheritdoc />
    public string Enqueue<TJob>(Expression<Func<TJob, Task>> methodCall) where TJob : class
    {
        return backgroundJobClient is null ?
        BackgroundJob.Enqueue<TJob>(
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>(),
            methodCall: methodCall) :
        backgroundJobClient.Enqueue<TJob>(
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>(),
            methodCall: methodCall);
    }

    /// <inheritdoc />
    public string Enqueue(Expression<Action> methodCall)
    {
        return BackgroundJob.Enqueue(
            queue: GetModuleVersionIdFromExpression(methodCall),
            methodCall: methodCall);
    }

    /// <inheritdoc />
    public string Schedule<TJob>(Expression<Action<TJob>> methodCall, DateTimeOffset enqueueAt) where TJob : class
    {
        return BackgroundJob.Schedule(
            methodCall: methodCall,
            enqueueAt: enqueueAt,
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>());
    }

    /// <inheritdoc />
    public void RecurringJobAddOrUpdate<TJob>(string recurringJobId, Expression<Action<TJob>> methodCall, string cronExpression, TimeZoneInfo timeZone) where TJob : class
    {
        RecurringJob.AddOrUpdate(
            recurringJobId: recurringJobId,
            methodCall: methodCall,
            cronExpression: cronExpression,
            options: new RecurringJobOptions
            {
                TimeZone = timeZone,
            },
            queue: ModuleVersionIdUtil.GetModuleVersionId<TJob>());
    }

    /// <summary>
    /// メソッド式からモジュールバージョンIDを取得します
    /// </summary>
    /// <param name="methodCall">メソッド式</param>
    /// <returns>モジュールバージョンID</returns>
    /// <exception cref="ArgumentException">無効なメソッド式の場合にスローされます</exception>
    private static string GetModuleVersionIdFromExpression(Expression<Action> methodCall)
    {
        if (methodCall.Body is MethodCallExpression methodCallExpression)
        {
            var declaringType = methodCallExpression.Method.DeclaringType;
            if (declaringType != null)
            {
                // ジェネリックメソッドを正しく取得
                var methods = typeof(ModuleVersionIdUtil).GetMethods(BindingFlags.Public | BindingFlags.Static);
                var genericMethod = methods.Single(m =>
                    m.Name == nameof(ModuleVersionIdUtil.GetModuleVersionId) &&
                    m.IsGenericMethodDefinition &&
                    !m.GetParameters().Any() &&                 // パラメータなし
                    m.GetGenericArguments().Length == 1);       // ジェネリック型引数が1つ

                var method = genericMethod.MakeGenericMethod(declaringType);
                return (string)method.Invoke(null, null)!;
            }
        }

        throw new ArgumentException("Invalid method call expression", nameof(methodCall));
    }
}

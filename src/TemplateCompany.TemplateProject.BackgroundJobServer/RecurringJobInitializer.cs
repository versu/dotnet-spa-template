using TemplateCompany.TemplateProject.Common;
using TemplateCompany.TemplateProject.Hangfire;
using TemplateCompany.TemplateProject.Infrastructure.Database;

namespace TemplateCompany.TemplateProject.BackgroundJobServer;

/// <summary>
/// 定期ジョブ初期化処理クラス
/// </summary>
public static class RecurringJobInitializer
{
    /// <summary>
    /// 定期ジョブを初期化します
    /// </summary>
    /// <param name="host">ホストインスタンス</param>
    public static void Execute(IHost host)
    {
        // HangfireUtils.RemoveAllRecurringJobs(host);

        // TODO: 定期ジョブの登録処理を実装してください
        // using var serviceScope = host.Services.CreateScope();
        // var dBContext = serviceScope.ServiceProvider.GetService<PsBeeDBContext>()!;
        // var schedule = dBContext.Schedules.SingleOrDefault(s => s.JobType == JobType.ImportOrderCsv);

        // if (schedule != null)
        // {
        //     var dataSource = dBContext.DataSources.SingleOrDefault(ds => ds.DataSourceType == DataSourceType.OrderCsv);
        //     if (dataSource != null)
        //     {
        //         if (!Directory.Exists(dataSource.DirectoryPath))
        //         {
        //             Directory.CreateDirectory(dataSource.DirectoryPath);
        //         }
        //     }

        //     var readOrderCsvJob = serviceScope.ServiceProvider.GetService<ReadOrderCsvJob>()!;

        //     var jobQueueClient = serviceScope.ServiceProvider.GetService<IJobQueueClient>()!;
        //     jobQueueClient.RecurringJobAddOrUpdate<ReadOrderCsvJob>(
        //         recurringJobId: "注文情報CSV読み込み",
        //         methodCall: readOrderCsvJob => readOrderCsvJob.Execute(),
        //         cronExpression: CronUtil.MinuteInterval(schedule.ScheduleInterval),
        //         timeZone: TimeZoneInfo.Local
        //     );
        // }
    }
}

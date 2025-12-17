using Hangfire;
using Hangfire.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace TemplateCompany.TemplateProject.Hangfire;

public static class HangfireUtils
{
    /// <summary>
    /// すべての定期実行ジョブを削除します。
    /// </summary>
    public static void RemoveAllRecurringJobs(IHost host)
    {
        using var scope = host.Services.CreateScope();
        var connection = scope.ServiceProvider.GetRequiredService<JobStorage>().GetConnection();
        var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
        var recurringJobs = connection.GetRecurringJobs();

        foreach (var job in recurringJobs)
        {
            recurringJobManager.RemoveIfExists(job.Id);
            Console.WriteLine($"Removed Recurring Job: {job.Id}");
        }
    }
}

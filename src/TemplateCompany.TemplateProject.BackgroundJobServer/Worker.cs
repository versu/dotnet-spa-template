using TemplateCompany.TemplateProject.Hangfire;

namespace TemplateCompany.TemplateProject.BackgroundJobServer;

public class Worker(
        ILogger<Worker> logger) : BackgroundService
{
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        // ここにサービス開始時の処理を書く
        return base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            Console.WriteLine("startJobServer");
            Console.WriteLine($"queue: {ModuleVersionIdUtil.GetModuleVersionId("TemplateCompany.TemplateProject.BackgroundJob")}");


            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // When the stopping token is canceled, for example, a call made from services.msc,
            // we shouldn't exit with a non-zero exit code. In other words, this is expected...
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Message}", ex.Message);

            // Terminates this process and returns an exit code to the operating system.
            // This is required to avoid the 'BackgroundServiceExceptionBehavior', which
            // performs one of two scenarios:
            // 1. When set to "Ignore": will do nothing at all, errors cause zombie services.
            // 2. When set to "StopHost": will cleanly stop the host, and log errors.
            //
            // In order for the Windows Service Management system to leverage configured
            // recovery options, we need to terminate the process with a non-zero exit code.
            Environment.Exit(1);
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        // ここにサービス終了時の処理を書く
        return base.StopAsync(cancellationToken);
    }
}


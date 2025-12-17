using TemplateCompany.TemplateProject.BackgroundJob;
using TemplateCompany.TemplateProject.BackgroundJobServer;
using TemplateCompany.TemplateProject.Common;
using TemplateCompany.TemplateProject.Domain.Config;
using TemplateCompany.TemplateProject.Hangfire;
using TemplateCompany.TemplateProject.Infrastructure;
using TemplateCompany.TemplateProject.Usecase;
using Hangfire;
using TemplateCompany.TemplateProject.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// appsettings
builder.Configuration
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"sharedsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

// DI
builder.Services.AddConfig(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddBackgroundJob();
builder.Services.AddUsecase();
/*
 * WebApplication.CreateBuilder で生成されるデフォルトのロガーを上書きして設定し直します
 * AddDebug()
 *   デバッグコンソールにログを出力するプロバイダですが、以下の理由で追加していません
 *   - VSCodeでデバッグする場合、VSCode はコンソールに出力されたログをデバッグコンソールにリダイレクトするため、同じ内容のログが2回出力されてしまう
 *     - [Duplicate log lines in vscode when debugging ASP.NET Core app - Stack Overflow](https://stackoverflow.com/questions/63872967/duplicate-log-lines-in-vscode-when-debugging-asp-net-core-app)
 */
builder.Logging.ClearProviders();
builder.Services.AddLog(builder.Configuration);

// Windows Service Setting
builder.Services.AddWindowsService(options => options.ServiceName = "TemplateProjectJobWorker");
builder.Services.AddHostedService<Worker>();

// HangFire
builder.Services.AddHangfire(config => config.UseSqlServerStorage(builder.Configuration.GetConnectionString("HangFireConnection")));
builder.Services.AddHangfireServer((option) => option.Queues = [ModuleVersionIdUtil.GetModuleVersionId("TemplateCompany.TemplateProject.BackgroundJob")]);

var host = builder.Build();

RecurringJobInitializer.Execute(host);

host.Run();


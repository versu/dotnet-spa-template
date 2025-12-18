using System.Reflection;
using TemplateCompany.TemplateProject.OpenApi;
using TemplateCompany.TemplateProject.Usecase;
using TemplateCompany.TemplateProject.Infrastructure;
using TemplateCompany.TemplateProject.Domain.Config;
using TemplateCompany.TemplateProject.Logging;
using TemplateCompany.TemplateProject.Web.Controllers.Auth;
#if (useJobWorker)
using Hangfire;
#if (db == postgres)
using Hangfire.PostgreSql;
#endif
#endif

var builder = WebApplication.CreateBuilder(args);

var env = builder.Environment;
builder.Configuration
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"sharedsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSpaStaticFiles(configuration => configuration.RootPath = "ClientApp/build/client");

builder.Services.AddSwagger(builder.Configuration, Assembly.GetExecutingAssembly());

#if (useJobWorker)
#if (db == sqlserver)
builder.Services.AddHangfire(config => config.UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireConnection")));
#elif (db == postgres)
builder.Services.AddHangfire(config => config.UsePostgreSqlStorage(c => c.UseNpgsqlConnection(builder.Configuration.GetConnectionString("HangfireConnection"))));
#endif
#endif

// DI
builder.Services.AddConfig(builder.Configuration);
builder.Services.AddUsecase();
builder.Services.AddInfrastructure(builder.Configuration);

/*
 * WebApplication.CreateBuilder で生成されるデフォルトのロガーを上書きして設定し直します
 * AddDebug()
 *   デバッグコンソールにログを出力するプロバイダですが、以下の理由で追加していません
 *   - VSCodeでデバッグする場合、VSCode はコンソールに出力されたログをデバッグコンソールにリダイレクトするため、同じ内容のログが2回出力されてしまう
 *     - [Duplicate log lines in vscode when debugging ASP.NET Core app - Stack Overflow](https://stackoverflow.com/questions/63872967/duplicate-log-lines-in-vscode-when-debugging-asp-net-core-app)
 */
builder.Logging.ClearProviders();
builder.Services.AddLog(builder.Configuration);

builder.Services.AddAuth(env.EnvironmentName);

var app = builder.Build();

#if (useWebfrontBasePath)
/*
 * base path を変更するための設定
 * UseRoutingもセットで呼び出す必要がある。
 */
app.UsePathBase(new PathString(builder.Configuration.GetSection("BaseConfig").GetValue<string>("BasePath") ?? string.Empty));
#endif
app.UseRouting();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.UseCors();

#if (useJobWorker)
app.UseHangfireDashboard();
# endif

/* Swagger
 * app.UseSpa よりも前で呼び出すことが重要
 *   /swagger/index.htmlへのリクエストもUseSpaミドルウェアが処理しようとするため
 */
app.UseSwagger();
app.UseSwaggerUI();

app.UseSpaStaticFiles();
app.UseSpa(spa => spa.Options.SourcePath = Path.Join(builder.Environment.ContentRootPath, "ClientApp"));

app.Run();

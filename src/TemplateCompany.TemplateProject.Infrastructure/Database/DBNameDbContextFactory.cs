using TemplateCompany.TemplateProject.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TemplateCompany.TemplateProject.Infrastructure.Database;

/// <summary>
/// Entity Framework マイグレーション用のデザインタイム DbContext ファクトリ
/// 環境に応じた設定ファイルを読み込んで DbContext を生成
/// </summary>
public class DBNameDbContextFactory : IDesignTimeDbContextFactory<DBNameDBContext>
{
    /// <summary>
    /// マイグレーション実行時に呼び出される DbContext 生成メソッド
    /// </summary>
    /// <param name="args">コマンドライン引数</param>
    /// <returns>構成済みの DBNameDBContext</returns>
    public DBNameDBContext CreateDbContext(string[] args)
    {
        // 環境変数から環境名を取得
        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        var contentsRootPath = AppDomain.CurrentDomain.BaseDirectory;

        Console.WriteLine($"Environment Name: {environmentName}");
        Console.WriteLine($"ContentsRoot Path: {contentsRootPath}");

        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(contentsRootPath)
            .AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"sharedsettings.{environmentName}.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        var configuration = configurationBuilder.Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string 'DefaultConnection' not found in configuration. " +
                $"Environment: {environmentName}, ContentsRoot path: {contentsRootPath}");
        }

        var optionsBuilder = new DbContextOptionsBuilder<DBNameDBContext>();
#if (db == sqlserver)
        optionsBuilder.UseSqlServer(connectionString,
            sqlServerOptions => sqlServerOptions.CommandTimeout(120));
#elif (db == postgres)
        optionsBuilder.UseNpgsql(connectionString,
            npgsqlOptions => npgsqlOptions.CommandTimeout(120));
#endif

        if (environmentName == "Local" && args.Contains("seed"))
        {
            // 初期データを投入
            optionsBuilder.UseSeeding(Seeder.Seed);
        }

        return new DBNameDBContext(optionsBuilder.Options);
    }
}

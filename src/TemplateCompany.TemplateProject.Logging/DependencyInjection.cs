using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace TemplateCompany.TemplateProject.Logging;

/// <summary>
/// ログ設定用の拡張メソッドを提供します。
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Serilog を使用したロギングをサービスコレクションに追加します。
    /// </summary>
    /// <param name="services">サービスコレクション。</param>
    /// <param name="configuration">アプリケーション構成。</param>
    /// <returns>設定されたサービスコレクション。</returns>
    public static IServiceCollection AddLog(this IServiceCollection services, IConfiguration configuration)
    {
        // 「Serilog.Settings.Configuration」によって、設定ファイルでログファイルの出力パスを指定できるが、相対パスを指定するとカレントディレクトリからの相対パスとして解決されます。
        // アプリケーションディレクトリを基準にできるように、環境変数 APP_DIR を設定しています。
        // これにより、Serilog の設定ファイルで %APP_DIR% を使用してアプリケーションディレクトリを指定できます。
        // ref: https://stackoverflow.com/questions/55474771/how-to-config-serilog-to-write-to-the-application-directory-with-the-cofig-fil
        Environment.SetEnvironmentVariable("APP_DIR", AppDomain.CurrentDomain.BaseDirectory);

        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        // Serilog の構成を追加
        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(logger, dispose: true));

        return services;
    }
}

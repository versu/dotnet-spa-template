using Microsoft.AspNetCore.Authentication.Cookies;

namespace TemplateCompany.TemplateProject.Admin.Controllers.Auth;

/// <summary>
/// 依存性注入に関する静的クラス
/// </summary>
public static class DependencyInjection
{
  /// <summary>
  /// 認証関連のサービスをDIコンテナに登録します
  /// </summary>
  /// <param name="services">サービスコレクション</param>
  /// <param name="environmentName">環境名</param>
  public static void AddAuth(this IServiceCollection services, string environmentName)
  {
    // ローカル開発環境では、クロスドメインで動作させるための設定を行う
    if (environmentName == "Local")
    {
      services.AddCors(options =>
      {
        options.AddDefaultPolicy(policy =>
              {
            policy.SetIsOriginAllowed(_ => true)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
          });
      });

      // Cookie認証の設定
      // ステートレスCookieを使用
      services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
      .AddCookie(options =>
      {
        options.Cookie.Name = "ProjectNameAuthCookie";
        options.Cookie.HttpOnly = true;
        // 開発時はクロスドメインで動作させるための設定
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // Cookie の有効期間
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        // Cookie の有効期限をアクセスの度に延長するかどうか
        options.SlidingExpiration = true;
        // 認証に失敗した場合（Autorize属性が付与されたエンドポイントに未認証の状態でアクセスした場合）の挙動をカスタマイズ
        // デフォルトではログインページにリダイレクトされるが、401ステータスコードを返すように変更
        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            // リクエストのOriginヘッダーを取得
            var origin = ctx.Request.Headers.Origin.FirstOrDefault();
            ctx.Response.Headers.Append("Access-Control-Allow-Origin", origin);
            ctx.Response.Headers.Append("Access-Control-Allow-Credentials", "true");
            return Task.CompletedTask;
        };
        // 認証には成功したが認可に失敗した場合（Autorize属性が付与されたエンドポイントに認証済みの状態でアクセスしたが、権限がない場合）の挙動をカスタマイズ
        // デフォルトではログインページにリダイレクトされるが、403ステータスコードを返すように変更
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            // リクエストのOriginヘッダーを取得
            var origin = ctx.Request.Headers.Origin.FirstOrDefault();
            ctx.Response.Headers.Append("Access-Control-Allow-Origin", origin);
            ctx.Response.Headers.Append("Access-Control-Allow-Credentials", "true");
            return Task.CompletedTask;
        };
      });
    }
    else
    {
      // ローカル開発環境以外では、同一ドメイン向けの設定を行う
      services.AddCors(options =>
      {
        options.AddDefaultPolicy(policy =>
              {
            policy.SetIsOriginAllowed(_ => true)
                        .AllowAnyMethod()
                        .AllowAnyHeader();
          });
      });

      // Cookie認証の設定
      // ステートレスCookieを使用
      services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
      .AddCookie(options =>
      {
        options.Cookie.Name = "ProjectNameAuthCookie";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        // Cookie の有効期間
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        // Cookie の有効期限をアクセスの度に延長するかどうか
        options.SlidingExpiration = true;
        // 認証に失敗した場合（Autorize属性が付与されたエンドポイントに未認証の状態でアクセスした場合）の挙動をカスタマイズ
        // デフォルトではログインページにリダイレクトされるが、401ステータスコードを返すように変更
        options.Events.OnRedirectToLogin = ctx =>
        {
          ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
          return Task.CompletedTask;
        };
        // 認証には成功したが認可に失敗した場合（Autorize属性が付与されたエンドポイントに認証済みの状態でアクセスしたが、権限がない場合）の挙動をカスタマイズ
        // デフォルトではログインページにリダイレクトされるが、403ステータスコードを返すように変更
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
      });
    }

    services.AddAuthorization();
  }
}


using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace TemplateCompany.TemplateProject.Domain.Config;

/// <summary>
/// 共通のアプリケーション設定
/// </summary>
public class SharedConfig
{
    /// <summary>
    /// 接続文字列設定情報
    /// </summary>
    [ValidateObjectMembers]
    public ConnectionStringConfig ConnectionStringConfig { get; set; } = default!;
}

/// <summary>
/// 接続文字列設定情報
/// </summary>
public class ConnectionStringConfig
{
    /// <summary>
    /// デフォルト接続文字列
    /// </summary>
    [Required]
    public string DefaultConnection { get; set; } = default!;

    /// <summary>
    /// Hangfire接続文字列
    /// </summary>
    [Required]
    public string HangfireConnection { get; set; } = default!;
}

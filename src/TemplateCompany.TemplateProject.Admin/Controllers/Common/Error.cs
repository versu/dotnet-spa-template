namespace TemplateCompany.TemplateProject.Admin.Controllers.Common;

/// <summary>
/// エラー情報を表すレコード
/// </summary>
/// <param name="Code">エラーコード</param>
/// <param name="Message">エラーメッセージ</param>
/// <param name="AdditionalInfo">任意の追加情報</param>
public record Error(
    string Code,
    string Message,
    object? AdditionalInfo = null);


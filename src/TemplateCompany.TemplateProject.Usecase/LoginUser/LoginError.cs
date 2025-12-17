using OneOf;

namespace TemplateCompany.TemplateProject.Usecase.LoginUser;

/// <summary>
/// ログインユースケースで発生しうるエラー
/// </summary>
/// <param name="ErrorType">エラータイプ</param>
/// <param name="Message">エラーメッセージ</param>
public record LoginError(
    OneOf<InvalidInput, AuthenticationFailed> ErrorType,
    string Message);

/// <summary>
/// 無効な入力エラー
/// </summary>
public record InvalidInput();

/// <summary>
/// 認証に失敗した場合のエラー
/// </summary>
public record AuthenticationFailed();

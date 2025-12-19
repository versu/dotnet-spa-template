using TemplateCompany.TemplateProject.Common.Results;
using TemplateCompany.TemplateProject.Domain.Role;
using TemplateCompany.TemplateProject.Domain.User;

namespace TemplateCompany.TemplateProject.Usecase.LoginUser;

/// <summary>
/// ログインユースケース
/// </summary>
public class LoginUserUsecase(IUserQueryService userQueryService)
{

    /// <summary>
    /// ログイン処理を実行します
    /// </summary>
    /// <param name="userId">ユーザーID</param>
    /// <param name="password">パスワード</param>
    /// <returns>ログイン結果</returns>
    public async Task<Result<LoginResult, LoginError>> Execute(string userId, string password)
    {
        // 入力検証
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result.Failure<LoginResult, LoginError>(
                new LoginError(
                    ErrorType: new InvalidInput(),
                    Message: "ユーザーIDを入力してください")
                );
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return Result.Failure<LoginResult, LoginError>(
                new LoginError(
                    ErrorType: new InvalidInput(),
                    Message: "パスワードを入力してください")
                );
        }

        // 認証
        var user = userQueryService.Get()
            .SingleOrDefault(u => u.UserId == userId && u.Password == password);

        if (user is null)
        {
            return Result.Failure<LoginResult, LoginError>(
                new LoginError(
                    ErrorType: new AuthenticationFailed(),
                    Message: "ユーザーIDまたはパスワードが正しくありません")
                );
        }

        return await Task.FromResult(
            Result.Success<LoginResult, LoginError>(
                new LoginResult(
                    UserId: user.UserId,
                    UserName: user.UserName,
                    Roles: [.. user.UserRoles.Select(ur => ur.Role)]
                )
            )
        );
    }
}

/// <summary>
/// ログイン結果
/// </summary>
public record LoginResult(
    string UserId,
    string UserName,
    List<RoleEntity> Roles
);

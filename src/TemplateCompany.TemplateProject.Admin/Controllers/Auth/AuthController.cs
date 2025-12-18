using TemplateCompany.TemplateProject.Domain.Role;
using TemplateCompany.TemplateProject.Usecase.LoginUser;
using TemplateCompany.TemplateProject.Admin.Controllers.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TemplateCompany.TemplateProject.Admin.Controllers.Auth;

/// <summary>
/// 認証コントローラー
/// </summary>
[ApiController]
[Route("[controller]")]
public class AuthController(
    LoginUserUsecase loginUserUsecase) : ControllerBase
{
    /// <summary>
    /// ログイン処理
    /// </summary>
    /// <param name="request">ログインリクエスト</param>
    /// <returns>ログイン結果</returns>
    [HttpPost("[action]")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(List<Error>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var result = await loginUserUsecase.Execute(request.UserId, request.Password);

        if (result.IsFailure)
        {
            var errors = new List<Error>
            {
                result.Error.ErrorType.Match(
                    invalidInput => new Error(
                        Code: nameof(InvalidInput),
                        Message: result.Error.Message
                    ),
                    authenticationFailed => new Error(
                        Code: nameof(AuthenticationFailed),
                        Message: result.Error.Message
                    )
                )
            };
            return BadRequest(errors);
        }

        // Claimを作成
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.Value.UserId),
            new(ClaimTypes.Name, result.Value.UserName),
        };
        claims.AddRange(
            result.Value.Roles.Select(role =>
                new Claim(ClaimTypes.Role, role.RoleType.ToString())
            )
        );

        // 第2引数（ClaimsIdentity.AuthenticationType）は「Claim が、どんな方法で認証されたか」を示すラベル
        // これを指定しないと、SignInAsyncでエラーになるので、任意の文字列をラベルとしてセットしておく。
        var identity = new ClaimsIdentity(claims, "Cookie");
        var principal = new ClaimsPrincipal(identity);

        // Claim をCookieに保存
        await HttpContext.SignInAsync(principal);

        return Ok(new LoginResponse(
            UserId: result.Value.UserId,
            UserName: result.Value.UserName,
            Roles: [.. result.Value.Roles.Select(r => r.RoleType)]
        ));
    }

    /// <summary>
    /// ログアウト処理
    /// </summary>
    /// <returns>ログアウト結果</returns>
    [HttpPost("[action]")]
    [Authorize]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        HttpContext.SignOutAsync();
        return Ok(true);
    }

    /// <summary>
    /// 認証済みのユーザー情報を取得します。未認証の場合は401を返します。
    /// </summary>
    /// <returns>現在のユーザー情報</returns>
    [HttpGet("[action]")]
    [Authorize]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public ActionResult<LoginResponse> GetCurrentUser()
    {
        // ClaimsPrincipal からユーザー情報を返す
        var userId = User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;
        var userName = User.Claims.First(c => c.Type == ClaimTypes.Name).Value;
        var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => Enum.Parse<RoleType>(c.Value)).ToList();
        return Ok(new LoginResponse(
            UserId: userId,
            UserName: userName,
            Roles: roles
        ));
    }

    // /// <summary>
    // /// User ロールのみアクセス可能なエンドポイントの例
    // /// </summary>
    // [HttpPost("[action]")]
    // [Authorize(Roles = nameof(RoleType.User))]
    // [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    // public IActionResult UserOnly()
    // {
    //     return Ok(true);
    // }
}

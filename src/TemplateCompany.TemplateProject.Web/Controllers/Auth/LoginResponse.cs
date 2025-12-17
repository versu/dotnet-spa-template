using TemplateCompany.TemplateProject.Domain.Role;

namespace TemplateCompany.TemplateProject.Web.Controllers.Auth;

/// <summary>
/// ログインレスポンス
/// </summary>
public record LoginResponse(
    string UserId,
    string UserName,
    List<RoleType> Roles);

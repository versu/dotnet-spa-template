using TemplateCompany.TemplateProject.Domain.Role;

namespace TemplateCompany.TemplateProject.Admin.Controllers.Auth;

/// <summary>
/// ログインレスポンス
/// </summary>
public record LoginResponse(
    string UserId,
    string UserName,
    List<RoleType> Roles);

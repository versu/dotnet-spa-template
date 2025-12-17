using TemplateCompany.TemplateProject.Domain.Role;

namespace TemplateCompany.TemplateProject.Domain.User;

public class UserRoleEntity
{
    public string UserId { get; set; } = default!;
    public string RoleId { get; set; } = default!;

    public RoleEntity Role { get; set; } = default!;

    public UserRoleEntity(string roleId)
    {
        RoleId = roleId;
    }

    private UserRoleEntity() { }
}

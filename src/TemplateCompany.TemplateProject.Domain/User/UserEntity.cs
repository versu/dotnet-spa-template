using TemplateCompany.TemplateProject.Domain.Role;

namespace TemplateCompany.TemplateProject.Domain.User;

public class UserEntity
{
    public string UserId { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;

    public List<UserRoleEntity> UserRoles { get; set; } = [];

    public UserEntity(
        string userId,
        string userName,
        string password,
        IEnumerable<RoleEntity> roles)
    {
        UserId = userId;
        UserName = userName;
        Password = password;
        UserRoles = [.. roles.Select(role => new UserRoleEntity(role.RoleId))];
    }

    private UserEntity() { }
}

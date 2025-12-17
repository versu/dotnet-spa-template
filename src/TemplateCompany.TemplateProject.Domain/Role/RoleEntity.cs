namespace TemplateCompany.TemplateProject.Domain.Role;

public class RoleEntity
{
    public string RoleId { get; set; } = Guid.CreateVersion7().ToString();
    public RoleType RoleType { get; set; }
    public string RoleName { get; set; } = default!;

    public RoleEntity(
        RoleType roleType,
        string roleName)
    {
        RoleType = roleType;
        RoleName = roleName;
    }

    private RoleEntity() { }
}

public enum RoleType
{
    Admin,
    User
}

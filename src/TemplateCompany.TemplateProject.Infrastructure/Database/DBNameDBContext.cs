using Microsoft.EntityFrameworkCore;
using TemplateCompany.TemplateProject.Domain.Role;
using TemplateCompany.TemplateProject.Domain.User;

namespace TemplateCompany.TemplateProject.Infrastructure.Database;

public partial class DBNameDBContext : DbContext
{
    public DBNameDBContext()
    {
    }

    public DBNameDBContext(DbContextOptions<DBNameDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<UserEntity> Users { get; set; }
    public virtual DbSet<RoleEntity> Roles { get; set; }
    public virtual DbSet<UserRoleEntity> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DBNameDBContext).Assembly);
    }
}

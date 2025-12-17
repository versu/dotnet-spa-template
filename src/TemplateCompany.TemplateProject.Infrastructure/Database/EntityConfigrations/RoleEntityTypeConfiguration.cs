using TemplateCompany.TemplateProject.Domain.Role;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TemplateCompany.TemplateProject.Infrastructure.Database.EntityConfigrations;

public class RoleEntityTypeConfiguration : IEntityTypeConfiguration<RoleEntity>
{
    public void Configure(EntityTypeBuilder<RoleEntity> builder)
    {
        builder.ToTable("roles", b => b.HasComment("ロール"));

        builder.HasKey(e => e.RoleId);

        builder.Property(e => e.RoleId)
            .HasColumnName("role_id")
            .HasComment("ロールID");

        builder.Property(e => e.RoleType)
            .HasColumnName("role_type")
            .HasComment("ロール種別");

        builder.Property(e => e.RoleName)
            .HasColumnName("role_name")
            .HasComment("ロール名");
    }
}

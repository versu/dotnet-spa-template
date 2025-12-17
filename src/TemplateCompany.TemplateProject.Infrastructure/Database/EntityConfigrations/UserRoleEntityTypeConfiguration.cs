using TemplateCompany.TemplateProject.Domain.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TemplateCompany.TemplateProject.Infrastructure.Database.EntityConfigrations;

public class UserRoleEntityTypeConfiguration : IEntityTypeConfiguration<UserRoleEntity>
{
    public void Configure(EntityTypeBuilder<UserRoleEntity> builder)
    {
        builder.ToTable("user_roles", b => b.HasComment("ユーザー毎のロール"));

        builder.HasKey(e => new { e.UserId, e.RoleId });

        builder
            .HasOne(e => e.Role)
            .WithMany()
            .HasForeignKey(e => e.RoleId);

        builder.Property(e => e.UserId)
            .HasColumnName("user_id")
            .HasComment("ユーザーID");

        builder.Property(e => e.RoleId)
            .HasColumnName("role_id")
            .HasComment("ロールID");
    }
}

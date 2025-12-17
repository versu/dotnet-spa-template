using TemplateCompany.TemplateProject.Domain.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TemplateCompany.TemplateProject.Infrastructure.Database.EntityConfigrations;

public class UserEntityTypeConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("users", b => b.HasComment("ユーザー"));

        builder.HasKey(e => e.UserId);

        builder
            .HasMany(e => e.UserRoles)
            .WithOne()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.UserId)
            .HasColumnName("user_id")
            .HasComment("ユーザーID");

        builder.Property(e => e.UserName)
            .HasColumnName("user_name")
            .HasComment("ユーザー名");

        builder.Property(e => e.Password)
            .HasColumnName("password")
            .HasComment("パスワード");
    }
}

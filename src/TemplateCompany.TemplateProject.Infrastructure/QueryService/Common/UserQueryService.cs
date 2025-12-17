using TemplateCompany.TemplateProject.Domain.User;
using TemplateCompany.TemplateProject.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace TemplateCompany.TemplateProject.Infrastructure.QueryService.Common;

/// <summary>
/// ユーザークエリサービス
/// </summary>
/// <param name="dBContext">DBコンテキスト</param>
public class UserQueryService(DBNameDBContext dBContext) : IUserQueryService
{
    /// <inheritdoc />
    public IQueryable<UserEntity> Get()
    {
        return dBContext.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role);
    }
}

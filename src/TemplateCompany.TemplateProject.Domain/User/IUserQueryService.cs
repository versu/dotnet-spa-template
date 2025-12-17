namespace TemplateCompany.TemplateProject.Domain.User;

/// <summary>
/// ユーザークエリサービスのインターフェース
/// </summary>
public interface IUserQueryService
{
    /// <summary>
    /// ユーザーの一覧を取得します
    /// </summary>
    IQueryable<UserEntity> Get();
}

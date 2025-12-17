namespace TemplateCompany.TemplateProject.Domain.Repositories;

/// <summary>
/// アプリケーションがデータベーストランザクションを管理するためのユニットオブワークのインターフェース
/// </summary>
/// <remarks>
/// トランザクションの開始から終了までの一連の処理を「作業単位」（unit of work）と表現し、アプリケーションがデータベーストランザクションを管理するためのインターフェースを提供します
/// ※Unit Of Work は一般的にアプリケーションからトランザクションを隠蔽し、複数のリポジトリ操作を一つのトランザクションとしてまとめるために使用されますが、ここでは柔軟性を持たせるために単純にトランザクションの開始、コミット、ロールバックのメソッドを提供しています
/// </remarks>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// トランザクションを開始します
    /// </summary>
    /// <returns>ユニットオブワークインスタンス</returns>
    IUnitOfWork BeginTransaction();

    /// <summary>
    /// トランザクションをコミットします
    /// </summary>
    void Commit();

    /// <summary>
    /// トランザクションをロールバックします
    /// </summary>
    void Rollback();
}

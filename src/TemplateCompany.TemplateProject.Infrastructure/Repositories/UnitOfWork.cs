using TemplateCompany.TemplateProject.Domain.Repositories;
using TemplateCompany.TemplateProject.Infrastructure.Database;
using Microsoft.EntityFrameworkCore.Storage;

namespace TemplateCompany.TemplateProject.Infrastructure.Repositories;

/// <summary>
/// アプリケーションがデータベーストランザクションを管理するためのユニットオブワーク
/// </summary>
/// <remarks>
/// トランザクションの開始から終了までの一連の処理を「作業単位」（unit of work）と表現し、アプリケーションがデータベーストランザクションを管理するためのインターフェースを提供します
/// ※Unit Of Work は一般的にアプリケーションからトランザクションを隠蔽し、複数のリポジトリ操作を一つのトランザクションとしてまとめるために使用されますが、ここでは柔軟性を持たせるために単純にトランザクションの開始、コミット、ロールバックのメソッドを提供しています
/// </remarks>
public class UnitOfWork(DBNameDBContext dBContext) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;
    /// <summary>
    /// トランザクションを開始します
    /// </summary>
    /// <returns>ユニットオブワークインスタンス</returns>
    public IUnitOfWork BeginTransaction()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("トランザクションは既に開始されています。");
        }

        _transaction = dBContext.Database.BeginTransaction();
        return this;
    }

    /// <summary>
    /// トランザクションをコミットします
    /// </summary>
    public void Commit()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("トランザクションが開始されていません。");
        }

        _transaction.Commit();
    }

    /// <summary>
    /// トランザクションをロールバックします
    /// </summary>
    public void Rollback()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("トランザクションが開始されていません。");
        }

        _transaction.Rollback();
    }

    private bool disposedValue;

    /// <summary>
    /// リソースを解放します
    /// </summary>
    /// <param name="disposing">マネージドリソースを解放するかどうか</param>
    private void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                _transaction?.Dispose();
            }
            disposedValue = true;
        }
    }

    /// <summary>
    /// リソースを解放します
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

namespace TemplateCompany.TemplateProject.Common.NetworkDrive;

/// <summary>
/// ネットワークドライブ接続コネクターインターフェース
/// </summary>
public interface INetworkDriveConnector
{
    /// <summary>
    /// ネットワークドライブに接続します
    /// </summary>
    /// <param name="path">接続先パス</param>
    /// <param name="username">ユーザー名</param>
    /// <param name="password">パスワード</param>
    /// <returns>結果コード</returns>
    int Connect(string path, string username, string password);

    /// <summary>
    /// ネットワークドライブから切断します
    /// </summary>
    /// <returns>結果コード</returns>
    int DisConnect();
}

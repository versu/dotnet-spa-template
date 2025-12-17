using System.Runtime.InteropServices;

namespace TemplateCompany.TemplateProject.Common.NetworkDrive;

/// <summary>
/// ネットワークドライブ接続機能
/// </summary>
public class NetworkDriveConnector : INetworkDriveConnector, IDisposable
{
    /// <summary>
    /// 接続切断するWin32 API を宣言
    /// </summary>
    [DllImport("mpr.dll", EntryPoint = "WNetCancelConnection2", CharSet = CharSet.Unicode)]
    private static extern int WNetCancelConnection2(string lpName, int dwFlags, bool fForce);

    /// <summary>
    /// ネットワークドライブ接続Win32 API を宣言
    /// </summary>
    [DllImport("mpr.dll", EntryPoint = "WNetAddConnection2", CharSet = CharSet.Unicode)]
    private static extern int WNetAddConnection2(
        ref NETRESOURCE lpNetResource, string lpPassword, string lpUsername, int dwFlags);

    /// <summary>
    /// ネットワークリソース情報構造体
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NETRESOURCE
    {
        public int dwScope;
        public int dwType;
        public int dwDisplayType;
        public int dwUsage;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string lpLocalName;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string lpRemoteName;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string lpComment;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string lpProvider;
    }

    private bool _isConnect = false;
    private string connectedPath = "";

    /// <summary>
    /// 共有フォルダへ接続します TODO: パスワード保護共有がない場合に、ユーザ名、パスワードが不要になる場合の対応
    /// </summary>
    /// <param name="path">共有フォルダパス</param>
    /// <param name="username">ユーザ名</param>
    /// <param name="password">パスワード</param>
    /// <returns>Win32 API の戻り値</returns>
    public int Connect(string path, string username, string password)
    {
        var netResource = new NETRESOURCE();
        netResource.dwScope = 0;
        netResource.dwType = 1;
        netResource.dwDisplayType = 0;
        netResource.dwUsage = 0;
        netResource.lpLocalName = "";
        netResource.lpRemoteName = path;
        netResource.lpProvider = "";

        int ret;
        try
        {
            //既に接続してる場合があるので一旦切断する
            ret = WNetCancelConnection2(path, 0, true);

            //共有フォルダに認証情報を使って接続
            ret = WNetAddConnection2(ref netResource, password, username, 0);
        }
        catch
        {
            return -1;
        }

        _isConnect = true;
        connectedPath = path;
        return ret;
    }

    /// <summary>
    /// 共有フォルダを切断します
    /// </summary>
    /// <returns>Win32 API の戻り値</returns>
    public int DisConnect()
    {
        return _isConnect ? WNetCancelConnection2(connectedPath, 0, false) : 0;
    }

    /// <summary>
    /// リソースを解放します
    /// </summary>
    public void Dispose()
    {
        try
        {
            if (_isConnect)
            {
                WNetCancelConnection2(connectedPath, 0, false);
            }
        }
        catch
        {

        }
    }
}

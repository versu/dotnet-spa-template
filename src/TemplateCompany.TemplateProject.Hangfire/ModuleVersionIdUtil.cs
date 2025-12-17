namespace TemplateCompany.TemplateProject.Hangfire;

/// <summary>
/// モジュールバージョンIDユーティリティ
/// </summary>
public static class ModuleVersionIdUtil
{
    /// <summary>
    /// ジョブ型のアセンブリからモジュールバージョンIDを取得します
    /// </summary>
    /// <typeparam name="TJob">ジョブ型</typeparam>
    /// <returns>モジュールバージョンID</returns>
    public static string GetModuleVersionId<TJob>() where TJob : class
    {
        return typeof(TJob).Assembly.ManifestModule.ModuleVersionId.ToString();
    }

    /// <summary>
    /// プロジェクト名からモジュールバージョンIDを取得します
    /// </summary>
    /// <param name="projectName">プロジェクト名</param>
    /// <returns>モジュールバージョンID</returns>
    /// <exception cref="ArgumentException">アセンブリが見つからない場合にスローされます</exception>
    public static string GetModuleVersionId(string projectName)
    {
        var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var assembly = loadedAssemblies.FirstOrDefault(a => a.GetName().Name == projectName);

        if (assembly == null)
        {
            throw new ArgumentException($"Assembly not found: {projectName}");
        }

        return assembly.ManifestModule.ModuleVersionId.ToString();
    }
}

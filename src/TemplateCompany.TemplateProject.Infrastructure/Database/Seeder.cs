using System.Runtime.CompilerServices;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json;
using TemplateCompany.TemplateProject.Domain.Role;
using TemplateCompany.TemplateProject.Domain.User;

namespace TemplateCompany.TemplateProject.Infrastructure.Database;

/// <summary>
/// データベース初期データ投入用シーダークラス
/// </summary>
public class Seeder
{
    /// <summary>
    /// データベースに初期データを投入します
    /// </summary>
    /// <param name="dbContext">データベースコンテキスト</param>
    /// <param name="_">未使用パラメーター</param>
    public static void Seed(DbContext dbContext, bool _)
    {
        Console.WriteLine("Start seeding initial data...");

        ClearDatabase(dbContext);

        // TODO: 初期データの投入処理を実装してください
        // var yamatoSortingCodes = DeserializeFromJsonFile<YamatoSortingCodeEntity>("yamatoSortingCodes.json");
        // dbContext.BulkInsert(yamatoSortingCodes);
        var adminRole = new RoleEntity(roleType: RoleType.Admin, roleName: "管理者");
        var userRole = new RoleEntity(roleType: RoleType.User, roleName: "一般ユーザー");
        var roles = new List<RoleEntity>
        {
            adminRole,
            userRole,
        };
        dbContext.BulkInsert(roles);

        // User
        var users = new List<UserEntity>
        {
            new( userId: "admin", userName: "管理者太郎", password: "Test123!", roles: [ adminRole ] ),
            new( userId: "user", userName: "一般ユーザー太郎", password: "Test123!", roles: [ userRole ] ),
        };
        dbContext.AddRange(users);
        dbContext.SaveChanges();

        dbContext.SaveChanges();

        Console.WriteLine("Seeding initial data completed.");
    }

    private static List<T> DeserializeFromJsonFile<T>(string fileName)
    {
        // TemplateCompany.TemplateProject.Infrastructure.Database プロジェクトのルートパス
        var csprojDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"../../../../TemplateCompany.TemplateProject.Infrastructure");
        var filePath = Path.Combine(csprojDir, $"Database/_seed/{fileName}");
        var json = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<List<T>>(json)!;
    }

    /// <summary>
    /// データベース内の全データを削除します
    /// </summary>
    /// <param name="dbContext">データベースコンテキスト</param>
    // public static void ClearDatabase(DbContext dbContext)
    // {
    //     Console.WriteLine("Clearing all database data...");


    //     // Model から全てのエンティティタイプを取得
    //     var entityTypes = dbContext.Model.GetEntityTypes();

    //     // 依存関係を考慮した削除順序を計算（外部キー参照の逆順）
    //     var sortedEntityTypes = SortEntitiesByDependency(entityTypes);

    //     foreach (var entityType in sortedEntityTypes)
    //     {
    //         var entityClrType = entityType.ClrType;

    //         // DbSet<T> の型を動的に作成
    //         var dbSetType = typeof(DbSet<>).MakeGenericType(entityClrType);

    //         // DbContext から該当する DbSet プロパティを取得
    //         var dbSetProperty = dbContext.GetType().GetProperties()
    //             .FirstOrDefault(p => p.PropertyType == dbSetType);

    //         if (dbSetProperty != null)
    //         {
    //             var dbSet = dbSetProperty.GetValue(dbContext);

    //             // RemoveRange メソッドを呼び出し
    //             var removeRangeMethod = dbSetType
    //                 .GetMethod(
    //                     "RemoveRange",
    //                     [typeof(IEnumerable<>).MakeGenericType(entityClrType)]
    //                 )!;

    //             var toListMethod = typeof(Enumerable).GetMethod("ToList")!.MakeGenericMethod(entityType.ClrType);
    //             var allEntities = toListMethod.Invoke(null, [dbSet]);
    //             removeRangeMethod.Invoke(dbSet, [allEntities]);
    //         }
    //     }

    //     dbContext.SaveChanges();

    //     Console.WriteLine("Database cleared successfully.");
    // }

    /// <summary>
    /// エンティティ間の依存関係を考慮して削除順序にソートします
    /// </summary>
    /// <param name="entityTypes">エンティティタイプのコレクション</param>
    /// <returns>依存関係を考慮したエンティティタイプの列挙</returns>
    private static IEnumerable<IEntityType> SortEntitiesByDependency(IEnumerable<IEntityType> entityTypes)
    {
        var sorted = new List<IEntityType>();
        var remaining = entityTypes.ToList();

        while (remaining.Any())
        {
            // 他に依存していないエンティティを見つける
            var independent = remaining.Where(et =>
                !et.GetForeignKeys().Any(fk =>
                    remaining.Contains(fk.PrincipalEntityType) &&
                    fk.PrincipalEntityType != et)).ToList();

            if (!independent.Any())
            {
                // 循環参照がある場合は残り全てを追加
                sorted.AddRange(remaining);
                break;
            }

            sorted.AddRange(independent);
            foreach (var entity in independent)
            {
                remaining.Remove(entity);
            }
        }

        return sorted.Reverse<IEntityType>(); // 削除は逆順
    }

    /// <summary>
    /// データベース内の全データを削除します
    /// </summary>
    /// <param name="dbContext">データベースコンテキスト</param>
    public static void ClearDatabase(DbContext dbContext)
    {
        Console.WriteLine("Clearing all database data ...");

        // 依存関係を考慮した削除順序を計算（外部キー参照の逆順）
        var entityTypes = dbContext.Model.GetEntityTypes();
        var sortedEntityTypes = SortEntitiesByDependency(entityTypes);

        // 4. 各テーブルをTRUNCATE
        foreach (var entityType in sortedEntityTypes)
        {
            var tableName = entityType.GetTableName();
            Console.WriteLine($"DELETE table: {tableName}");
            dbContext.Database.ExecuteSql(FormattableStringFactory.Create($"DELETE FROM \"{tableName}\""));
        }

        Console.WriteLine("Database cleared successfully");
    }
}

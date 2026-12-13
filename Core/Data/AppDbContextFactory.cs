using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.Data;

/// <summary>
/// Dùng cho lệnh migration (Add-Migration) và để tạo DbContext ở mọi nơi trong ứng dụng.
/// Khai báo phiên bản MySQL cố định để không cần kết nối tới server khi tạo migration.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) => Create(DbConfig.ConnectionString);

    public static AppDbContext Create(string connectionString) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)))
            .Options);
}

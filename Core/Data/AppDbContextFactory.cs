using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.Data;

/// <summary>
/// Creates DbContext instances for the application and EF Core migration commands.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) => Create(DbConfig.ConnectionString);

    public static AppDbContext Create(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        bool isSqlServer =
            DbConfig.Provider == "sqlserver" ||
            connectionString.Contains("Trusted_Connection", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("\\", StringComparison.OrdinalIgnoreCase);

        if (isSqlServer)
        {
            optionsBuilder.UseSqlServer(connectionString);
        }
        else
        {
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}
namespace Core.Data;

public static class DbConfig
{
    public static string Provider =>
        (Environment.GetEnvironmentVariable("QLD_PROVIDER") ?? "sqlserver").Trim().ToLowerInvariant();

    public static string ConnectionString
    {
        get
        {
            if (Provider == "sqlserver")
            {
                return Environment.GetEnvironmentVariable("QLD_SQLSERVER")
                    ?? @"Server=.\MSSQLSERVER01;Database=quanlydiem;Trusted_Connection=True;TrustServerCertificate=True;";
            }

            return Environment.GetEnvironmentVariable("QLD_MYSQL")
                ?? "Server=localhost;Port=3306;Database=quanlydiem;Uid=root;Pwd=;";
        }
    }
}
namespace Core.Data;

public static class DbConfig
{
    public static string Provider
    {
        get
        {
            var provider = (Environment.GetEnvironmentVariable("QLD_PROVIDER") ?? "sqlserver").Trim().ToLowerInvariant();
            if (provider is not ("sqlserver" or "mysql"))
                throw new InvalidOperationException("QLD_PROVIDER must be 'sqlserver' or 'mysql'.");

            return provider;
        }
    }

    public static string ConnectionString
    {
        get
        {
            if (Provider == "sqlserver")
            {
                var sqlServerConnectionString = Environment.GetEnvironmentVariable("QLD_SQLSERVER");
                if (sqlServerConnectionString is null)
                    return @"Server=.\MSSQLSERVER01;Database=quanlydiem;Trusted_Connection=True;TrustServerCertificate=True;";
                if (string.IsNullOrWhiteSpace(sqlServerConnectionString))
                    throw new InvalidOperationException("QLD_SQLSERVER is empty. Set a valid SQL Server connection string or remove the variable to use the default.");

                return sqlServerConnectionString;
            }

            var mySqlConnectionString = Environment.GetEnvironmentVariable("QLD_MYSQL");
            if (string.IsNullOrWhiteSpace(mySqlConnectionString))
                throw new InvalidOperationException("QLD_PROVIDER=mysql requires QLD_MYSQL with a connection string and a dedicated database account.");

            return mySqlConnectionString;
        }
    }
}

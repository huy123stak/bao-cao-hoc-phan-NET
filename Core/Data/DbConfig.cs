namespace Core.Data;

public static class DbConfig
{
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("QLD_MYSQL")
        ?? "server=localhost;port=3306;database=quanlydiem;user=root;password=;";
}

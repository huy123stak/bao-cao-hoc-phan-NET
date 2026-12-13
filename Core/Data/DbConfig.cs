namespace Core.Data;

public static class DbConfig
{
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("QLD_SQLSERVER")
        ?? @"Server=.\MSSQLSERVER01;Database=quanlydiem;Trusted_Connection=True;TrustServerCertificate=True;";
}

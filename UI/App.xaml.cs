using System.Windows;
using Core.Data;
using Microsoft.EntityFrameworkCore;
using UI.Views;

namespace UI;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            using var db = AppDbContextFactory.Create(Core.Data.DbConfig.ConnectionString);
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không kết nối được SQL Server hoặc chưa tạo migration.\n\n" + ex.Message,
                "Lỗi cơ sở dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        new MainWindow().Show();
    }
}

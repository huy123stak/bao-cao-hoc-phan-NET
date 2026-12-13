using System.Windows;
using Core.Data;
using Core.Models;
using Core.Repos;

namespace UI.Views;

public partial class MainWindow : Window
{
    private readonly ISinhVienRepo _svRepo = new SinhVienRepo(DbConfig.ConnectionString);

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e) => await TaiLaiAsync();

    private async void BtnTaiLai_Click(object sender, RoutedEventArgs e) => await TaiLaiAsync();

    private async void BtnThemMau_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _svRepo.AddAsync(new SinhVien
            {
                MaSV = "SV" + DateTime.Now.ToString("HHmmss"),
                HoTen = "Sinh viên mẫu",
                Lop = "CNTT01",
                NgaySinh = new DateTime(2005, 1, 1)
            });
            await TaiLaiAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task TaiLaiAsync()
    {
        try
        {
            dgSinhVien.ItemsSource = await _svRepo.GetAllAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

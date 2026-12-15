using System.Windows;
using Microsoft.Win32;
using UI.ViewModels;

namespace UI.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e) => await TaiLaiAsync();

    private async void BtnTaiLai_Click(object sender, RoutedEventArgs e) => await TaiLaiAsync();

    private async void BtnThemMau_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _viewModel.SinhVienTab.ThemSinhVienMauAsync();
            await TaiLaiAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnNhapCsv_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            Title = "Chọn tệp CSV danh sách sinh viên"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            var result = await _viewModel.SinhVienTab.ImportCsvAsync(dialog.FileName);
            await TaiLaiAsync();

            var msg = $"Đã thêm mới: {result.AddedCount} sinh viên.\n" +
                      $"Bỏ qua do trùng mã trong CSDL: {result.SkippedDuplicateMaSV.Count}.\n" +
                      $"Số dòng lỗi định dạng: {result.Errors.Count}.";

            if (result.SkippedDuplicateMaSV.Count > 0)
                msg += $"\n\nMã trùng đã bỏ qua: {string.Join(", ", result.SkippedDuplicateMaSV.Take(10))}";
            if (result.Errors.Count > 0)
                msg += $"\n\nChi tiết lỗi:\n{string.Join("\n", result.Errors.Take(10))}";

            MessageBox.Show(msg, "Kết quả nhập CSV", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void BtnXuatBangDiemCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var sv = _viewModel.SinhVienTab.SinhVienDangChon;
            if (sv is null)
            {
                ShowError("Vui lòng chọn một sinh viên để xuất bảng điểm.");
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"BangDiem_{sv.MaSV}.csv",
                Title = "Xuất bảng điểm sinh viên"
            };
            if (dialog.ShowDialog() != true) return;

            _viewModel.SinhVienTab.ExportBangDiemCsv(dialog.FileName);
            MessageBox.Show("Xuất bảng điểm CSV thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnThemMonHoc_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _viewModel.ThemMonHocAsync();
            MessageBox.Show("Đã thêm môn học mới.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnLuuDiem_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _viewModel.LuuDiemAsync();
            MessageBox.Show("Đã lưu điểm thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void BtnXuatTongHopCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "BaoCaoKetQuaHocTap.csv",
                Title = "Xuất báo cáo tổng hợp CSV"
            };
            if (dialog.ShowDialog() != true) return;

            _viewModel.ExportTongHopCsv(dialog.FileName);
            MessageBox.Show("Xuất báo cáo tổng hợp CSV thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async Task TaiLaiAsync()
    {
        try
        {
            await _viewModel.TaiLaiTatCaAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
}

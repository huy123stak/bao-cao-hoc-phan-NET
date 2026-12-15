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

    private async void BtnThemSinhVien_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddSinhVienWindow { Owner = this };
        if (dialog.ShowDialog() != true || dialog.SinhVienMoi is null) return;

        try
        {
            await _viewModel.ThemSinhVienAsync(dialog.SinhVienMoi);
            MessageBox.Show("Đã thêm sinh viên thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnSuaSinhVien_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SinhVienTab.SinhVienDangChon;
        if (selected is null)
        {
            ShowError("Vui lòng chọn sinh viên cần sửa.");
            return;
        }

        var dialog = new AddSinhVienWindow(selected) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.SinhVienMoi is null) return;

        try
        {
            await _viewModel.CapNhatSinhVienAsync(dialog.SinhVienMoi);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnXoaSinhVien_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SinhVienTab.SinhVienDangChon;
        if (selected is null)
        {
            ShowError("Vui lòng chọn sinh viên cần xóa.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Xóa sinh viên {selected.MaSV} - {selected.HoTen}? Các điểm của sinh viên cũng sẽ bị xóa.",
            "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _viewModel.XoaSinhVienAsync(selected.MaSV);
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
        var dialog = new MonHocWindow { Owner = this };
        if (dialog.ShowDialog() != true || dialog.MonHocMoi is null) return;

        try
        {
            await _viewModel.ThemMonHocAsync(dialog.MonHocMoi);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnSuaMonHoc_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.MonHocDangChon;
        if (selected is null)
        {
            ShowError("Vui lòng chọn môn học cần sửa.");
            return;
        }

        var dialog = new MonHocWindow(selected) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.MonHocMoi is null) return;

        try
        {
            await _viewModel.CapNhatMonHocAsync(dialog.MonHocMoi);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnXoaMonHoc_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.MonHocDangChon;
        if (selected is null)
        {
            ShowError("Vui lòng chọn môn học cần xóa.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Xóa môn {selected.MaMon} - {selected.TenMon}? Điểm của môn này cũng sẽ bị xóa.",
            "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _viewModel.XoaMonHocAsync(selected.MaMon);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private async void BtnThemDuLieuMau_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var result = await _viewModel.ThemDuLieuMauAsync();
            MessageBox.Show(
                $"Đã tạo bộ dữ liệu mẫu:\n- {result.SinhVienAdded} sinh viên mới\n- {result.MonHocAdded} môn học mới\n- {result.DiemAdded} bộ điểm ở 2 học kỳ\n\nDữ liệu đã có được giữ nguyên; bạn có thể chạy lại để bổ sung phần còn thiếu.",
                "Dữ liệu mẫu", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void LstGoiYSinhVienNhapDiem_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count > 0 && e.AddedItems[0] is SinhVienGoiY sinhVien)
            _viewModel.ChonSinhVienNhapDiem(sinhVien);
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

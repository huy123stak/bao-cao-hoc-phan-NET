using System.Windows;
using Core.Models;

namespace UI.Views;

public partial class AddSinhVienWindow : Window
{
    public SinhVien? SinhVienMoi { get; private set; }

    public AddSinhVienWindow(SinhVien? sinhVien = null)
    {
        InitializeComponent();

        if (sinhVien is not null)
        {
            Title = "Sửa sinh viên";
            txtMaSV.Text = sinhVien.MaSV;
            txtMaSV.IsEnabled = false;
            txtHoTen.Text = sinhVien.HoTen;
            txtLop.Text = sinhVien.Lop;
            dpNgaySinh.SelectedDate = sinhVien.NgaySinh;
        }

        txtMaSV.Focus();
    }

    private void BtnLuu_Click(object sender, RoutedEventArgs e)
    {
        var maSV = txtMaSV.Text.Trim();
        var hoTen = txtHoTen.Text.Trim();
        var lop = txtLop.Text.Trim();

        if (maSV.Length == 0)
        {
            ShowValidationError("Vui lòng nhập mã sinh viên.", txtMaSV);
            return;
        }
        if (hoTen.Length == 0)
        {
            ShowValidationError("Vui lòng nhập họ và tên.", txtHoTen);
            return;
        }
        if (lop.Length == 0)
        {
            ShowValidationError("Vui lòng nhập lớp.", txtLop);
            return;
        }

        SinhVienMoi = new SinhVien
        {
            MaSV = maSV,
            HoTen = hoTen,
            Lop = lop,
            NgaySinh = dpNgaySinh.SelectedDate
        };
        DialogResult = true;
    }

    private void ShowValidationError(string message, System.Windows.Controls.Control control)
    {
        MessageBox.Show(message, "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
        control.Focus();
    }
}

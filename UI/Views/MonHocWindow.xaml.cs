using System.Windows;
using Core.Models;

namespace UI.Views;

public partial class MonHocWindow : Window
{
    public MonHoc? MonHocMoi { get; private set; }

    public MonHocWindow(MonHoc? monHoc = null)
    {
        InitializeComponent();

        if (monHoc is not null)
        {
            Title = "Sửa môn học";
            txtMaMon.Text = monHoc.MaMon;
            txtMaMon.IsEnabled = false;
            txtTenMon.Text = monHoc.TenMon;
            txtSoTinChi.Text = monHoc.SoTinChi.ToString();
        }
        else
        {
            txtSoTinChi.Text = "3";
        }

        txtMaMon.Focus();
    }

    private void BtnLuu_Click(object sender, RoutedEventArgs e)
    {
        var maMon = txtMaMon.Text.Trim();
        var tenMon = txtTenMon.Text.Trim();
        if (maMon.Length == 0)
        {
            ShowValidationError("Vui lòng nhập mã môn.", txtMaMon);
            return;
        }
        if (tenMon.Length == 0)
        {
            ShowValidationError("Vui lòng nhập tên môn.", txtTenMon);
            return;
        }
        if (!int.TryParse(txtSoTinChi.Text.Trim(), out var soTinChi) || soTinChi <= 0)
        {
            ShowValidationError("Số tín chỉ phải là số nguyên dương.", txtSoTinChi);
            return;
        }

        MonHocMoi = new MonHoc { MaMon = maMon, TenMon = tenMon, SoTinChi = soTinChi };
        DialogResult = true;
    }

    private void ShowValidationError(string message, System.Windows.Controls.Control control)
    {
        MessageBox.Show(message, "Thông tin chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
        control.Focus();
    }
}

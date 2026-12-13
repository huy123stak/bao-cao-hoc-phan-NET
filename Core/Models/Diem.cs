using Core.Services;

namespace Core.Models;

public class Diem
{
    public string MaSV { get; set; } = string.Empty;
    public string MaMon { get; set; } = string.Empty;
    public int HocKy { get; set; }
    public decimal DiemQuaTrinh { get; set; }
    public decimal DiemThi { get; set; }

    // Không lưu vào CSDL, tính lại từ điểm thành phần
    public decimal DiemTongKet => DiemCalculator.TinhDiemTongKet(DiemQuaTrinh, DiemThi);
    public string DiemChu => DiemCalculator.DiemChu(DiemTongKet);
}

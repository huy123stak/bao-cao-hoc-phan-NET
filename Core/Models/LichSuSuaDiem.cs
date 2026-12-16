namespace Core.Models;

/// <summary>Ghi nhận lịch sử thay đổi điểm của sinh viên khi cập nhật điểm đã tồn tại.</summary>
public class LichSuSuaDiem
{
    public int Id { get; set; }
    public string MaSV { get; set; } = string.Empty;
    public string MaMon { get; set; } = string.Empty;
    public int HocKy { get; set; }
    public decimal DiemQuaTrinhCu { get; set; }
    public decimal DiemThiCu { get; set; }
    public decimal DiemQuaTrinhMoi { get; set; }
    public decimal DiemThiMoi { get; set; }
    public DateTime ThoiGianSua { get; set; }
    public string NguoiSua { get; set; } = string.Empty;
    public string LyDo { get; set; } = string.Empty;
}

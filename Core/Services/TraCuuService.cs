using Core.Models;

namespace Core.Services;

public static class TraCuuService
{
    public static List<SinhVien> LocSinhVien(
        IEnumerable<SinhVien> danhSach,
        string? tuKhoa,
        string? lop = null)
    {
        ArgumentNullException.ThrowIfNull(danhSach);

        var key = tuKhoa?.Trim();
        var lopLoc = lop?.Trim();

        return danhSach.Where(sv =>
        {
            if (!string.IsNullOrEmpty(lopLoc)
                && !string.Equals(lopLoc, "Tất cả", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(sv.Lop.Trim(), lopLoc, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(key))
            {
                return sv.MaSV.Contains(key, StringComparison.OrdinalIgnoreCase)
                    || sv.HoTen.Contains(key, StringComparison.OrdinalIgnoreCase);
            }

            return true;
        }).ToList();
    }

    public static List<(Diem Diem, MonHoc Mon)> LocBangDiem(
        IEnumerable<(Diem Diem, MonHoc Mon)> danhSach,
        int? hocKy = null,
        string? maMon = null,
        TrangThaiMon trangThai = TrangThaiMon.TatCa)
    {
        ArgumentNullException.ThrowIfNull(danhSach);

        var monLoc = maMon?.Trim();

        return danhSach.Where(item =>
        {
            if (hocKy is > 0 && item.Diem.HocKy != hocKy.Value)
                return false;

            if (!string.IsNullOrEmpty(monLoc)
                && !string.Equals(monLoc, "Tất cả", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(item.Diem.MaMon.Trim(), monLoc, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return trangThai switch
            {
                TrangThaiMon.Dat => item.Diem.DiemChu != "F",
                TrangThaiMon.Truot => item.Diem.DiemChu == "F",
                _ => true
            };
        }).ToList();
    }
}

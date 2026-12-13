using Core.Models;

namespace Core.Services;

public static class GpaCalculator
{
    /// <summary>GPA = Σ(điểm thang 4 × tín chỉ) / Σ tín chỉ</summary>
    public static decimal TinhGPA(IEnumerable<(Diem Diem, MonHoc Mon)> dsDiem)
    {
        var list = dsDiem.ToList();
        if (list.Any(x => x.Mon.SoTinChi <= 0))
            throw new ArgumentOutOfRangeException(nameof(dsDiem), "Số tín chỉ phải lớn hơn 0.");

        var tongTinChi = list.Sum(x => x.Mon.SoTinChi);
        if (tongTinChi == 0) return 0m;

        var tongDiem = list.Sum(x =>
            DiemCalculator.DiemThang4(x.Diem.DiemChu) * x.Mon.SoTinChi);

        return Math.Round(tongDiem / tongTinChi, 2);
    }
}

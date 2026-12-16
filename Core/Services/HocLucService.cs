using Core.Models;

namespace Core.Services;

public static class HocLucService
{
    public static string XepLoai(decimal gpa)
    {
        if (gpa is < 0m or > 4m)
            throw new ArgumentOutOfRangeException(nameof(gpa), "GPA phải nằm trong khoảng từ 0 đến 4.");

        return gpa switch
        {
            >= 3.60m => "Xuất sắc",
            >= 3.20m => "Giỏi",
            >= 2.50m => "Khá",
            >= 2.00m => "Trung bình",
            >= 1.00m => "Yếu",
            _ => "Kém"
        };
    }

    public static KetQuaHocTapSinhVien TinhKetQuaSinhVien(
        SinhVien sv,
        IEnumerable<(Diem Diem, MonHoc Mon)> dsDiem,
        decimal nguongGpaCanhBao = 2.0m,
        int nguongTinChiNoCanhBao = 8)
    {
        ArgumentNullException.ThrowIfNull(sv);
        ArgumentNullException.ThrowIfNull(dsDiem);

        if (nguongGpaCanhBao is < 0m or > 4m)
            throw new ArgumentOutOfRangeException(nameof(nguongGpaCanhBao), "Ngưỡng GPA cảnh báo phải nằm trong khoảng 0 đến 4.");
        if (nguongTinChiNoCanhBao < 0)
            throw new ArgumentOutOfRangeException(nameof(nguongTinChiNoCanhBao), "Ngưỡng tín chỉ nợ không được âm.");

        var list = dsDiem.ToList();
        var gpa = GpaCalculator.TinhGPA(list);
        var lanHocMoiNhatTheoMon = list
            .GroupBy(x => x.Diem.MaMon.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.Diem.HocKy).First())
            .ToList();
        var tongTinChi = lanHocMoiNhatTheoMon.Sum(x => x.Mon.SoTinChi);
        var tinChiNo = lanHocMoiNhatTheoMon
            .Where(x => x.Diem.DiemChu == "F")
            .Sum(x => x.Mon.SoTinChi);
        var tinChiDat = lanHocMoiNhatTheoMon
            .Where(x => x.Diem.DiemChu != "F")
            .Sum(x => x.Mon.SoTinChi);
        var xepLoai = tongTinChi == 0 ? "Chưa có điểm" : XepLoai(gpa);

        var lyDo = new List<string>();
        if (tongTinChi > 0)
        {
            if (gpa < nguongGpaCanhBao)
                lyDo.Add($"GPA {gpa:0.00} < {nguongGpaCanhBao:0.00}");
            if (nguongTinChiNoCanhBao > 0 && tinChiNo >= nguongTinChiNoCanhBao)
                lyDo.Add($"Nợ {tinChiNo} tín chỉ (>= {nguongTinChiNoCanhBao})");
        }

        return new KetQuaHocTapSinhVien(
            sv,
            gpa,
            tongTinChi,
            tinChiDat,
            tinChiNo,
            xepLoai,
            lyDo.Count > 0,
            string.Join("; ", lyDo));
    }

    public static List<ThongKeMonHoc> ThongKeTheoMon(
        IEnumerable<MonHoc> dsMon,
        IEnumerable<Diem> dsDiem)
    {
        ArgumentNullException.ThrowIfNull(dsMon);
        ArgumentNullException.ThrowIfNull(dsDiem);

        var nhomDiem = dsDiem
            .GroupBy(d => d.MaMon.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var ketQua = new List<ThongKeMonHoc>();
        foreach (var mon in dsMon.OrderBy(m => m.MaMon))
        {
            var diems = nhomDiem.TryGetValue(mon.MaMon.Trim(), out var found) ? found : [];
            var tong = diems.Count;
            var soDat = diems.Count(d => d.DiemChu != "F");
            var soTruot = tong - soDat;
            var tyLeDat = tong == 0 ? 0m : Math.Round((decimal)soDat * 100m / tong, 2);
            var diemTB = tong == 0 ? 0m : Math.Round(diems.Average(d => d.DiemTongKet), 2);

            ketQua.Add(new ThongKeMonHoc(
                mon.MaMon,
                mon.TenMon,
                mon.SoTinChi,
                tong,
                soDat,
                soTruot,
                tyLeDat,
                diemTB));
        }

        return ketQua;
    }
}

using System.Globalization;
using System.Text;
using Core.Models;
using Core.Services;

namespace Core.IO;

public static class CsvExporter
{
    private static readonly Encoding Utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

    public static void ExportBangDiemSinhVienCsv(
        string filePath,
        SinhVien sv,
        IEnumerable<(Diem Diem, MonHoc Mon)> dsDiem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(sv);
        ArgumentNullException.ThrowIfNull(dsDiem);

        var list = dsDiem
            .OrderBy(x => x.Diem.HocKy)
            .ThenBy(x => x.Diem.MaMon)
            .ToList();
        var gpa = GpaCalculator.TinhGPA(list);

        var sb = new StringBuilder();
        sb.AppendLine("MaSV,HoTen,Lop,MaMon,TenMon,SoTinChi,HocKy,DiemQuaTrinh,DiemThi,DiemTongKet,DiemChu");

        foreach (var (diem, mon) in list)
        {
            sb.AppendLine(string.Join(",",
                Escape(sv.MaSV),
                Escape(sv.HoTen),
                Escape(sv.Lop),
                Escape(mon.MaMon),
                Escape(mon.TenMon),
                mon.SoTinChi.ToString(CultureInfo.InvariantCulture),
                diem.HocKy.ToString(CultureInfo.InvariantCulture),
                diem.DiemQuaTrinh.ToString("0.00", CultureInfo.InvariantCulture),
                diem.DiemThi.ToString("0.00", CultureInfo.InvariantCulture),
                diem.DiemTongKet.ToString("0.00", CultureInfo.InvariantCulture),
                Escape(diem.DiemChu)));
        }

        sb.AppendLine(string.Join(",",
            Escape(sv.MaSV),
            Escape(sv.HoTen),
            Escape(sv.Lop),
            "",
            Escape("GPA tích lũy"),
            list.Sum(x => x.Mon.SoTinChi).ToString(CultureInfo.InvariantCulture),
            "",
            "",
            "",
            gpa.ToString("0.00", CultureInfo.InvariantCulture),
            Escape(list.Count == 0 ? "Chưa có điểm" : HocLucService.XepLoai(gpa))));

        WriteFile(filePath, sb.ToString());
    }

    public static void ExportTongHopKetQuaCsv(
        string filePath,
        IEnumerable<KetQuaHocTapSinhVien> dsKetQua)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(dsKetQua);

        var sb = new StringBuilder();
        sb.AppendLine("MaSV,HoTen,Lop,TongTinChi,TinChiDat,TinChiNo,GPA,XepLoai,CanhBaoHocVu,LyDoCanhBao");

        foreach (var item in dsKetQua)
        {
            sb.AppendLine(string.Join(",",
                Escape(item.SinhVien.MaSV),
                Escape(item.SinhVien.HoTen),
                Escape(item.SinhVien.Lop),
                item.TongTinChi.ToString(CultureInfo.InvariantCulture),
                item.TinChiDat.ToString(CultureInfo.InvariantCulture),
                item.TinChiNo.ToString(CultureInfo.InvariantCulture),
                item.Gpa.ToString("0.00", CultureInfo.InvariantCulture),
                Escape(item.XepLoai),
                Escape(item.CanhBaoHocVu ? "Có" : "Không"),
                Escape(item.LyDoCanhBao)));
        }

        WriteFile(filePath, sb.ToString());
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\n') && !value.Contains('\r'))
            return value;

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    private static void WriteFile(string filePath, string content)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(filePath, content, Utf8Bom);
    }
}

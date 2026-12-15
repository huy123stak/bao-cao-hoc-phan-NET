using System.Text;
using Core.IO;
using Core.Models;
using Xunit;

namespace Test;

public class CsvExporterTest
{
    [Fact]
    public void ExportBangDiemSinhVienCsv_XuatDungDuLieuVaUtf8Bom()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"bangdiem_{Guid.NewGuid():N}.csv");
        try
        {
            var sv = new SinhVien { MaSV = "SV01", HoTen = "Nguyễn Văn A", Lop = "CNTT01" };
            var ds = new List<(Diem Diem, MonHoc Mon)>
            {
                (
                    new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 8m, DiemThi = 7.5m },
                    new MonHoc { MaMon = "NET1", TenMon = "Lập trình .NET, nâng cao", SoTinChi = 3 }
                )
            };

            CsvExporter.ExportBangDiemSinhVienCsv(filePath, sv, ds);

            var bytes = File.ReadAllBytes(filePath);
            Assert.True(bytes.Length >= 3);
            Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            Assert.Equal(3, lines.Length);
            Assert.StartsWith("MaSV,HoTen,Lop,MaMon,TenMon", lines[0]);
            Assert.Contains("\"Lập trình .NET, nâng cao\"", lines[1]);
            Assert.Contains("7.70", lines[1]);
            Assert.Contains("GPA tích lũy", lines[2]);
        }
        finally
        {
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }

    [Fact]
    public void ExportTongHopKetQuaCsv_XuatDungSoDongVaCanhBao()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"tonghop_{Guid.NewGuid():N}.csv");
        try
        {
            var ds = new List<KetQuaHocTapSinhVien>
            {
                new(
                    new SinhVien { MaSV = "SV01", HoTen = "Lê Thị B", Lop = "CNTT02" },
                    1.50m, 4, 0, 4, "Yếu", true, "GPA 1.50 < 2.00")
            };

            CsvExporter.ExportTongHopKetQuaCsv(filePath, ds);

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            Assert.Equal(2, lines.Length);
            Assert.Contains("SV01,Lê Thị B,CNTT02,4,0,4,1.50,Yếu,Có,GPA 1.50 < 2.00", lines[1]);
        }
        finally
        {
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}

using Core.IO;
using Xunit;

namespace Test;

public class CsvImporterTest
{
    [Fact]
    public void ImportSinhVienCsv_DocDuLieuHopLe()
    {
        var filePath = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filePath,
                "MaSV,HoTen,Lop,NgaySinh\nSV001,Nguyen Van A,CNTT01,01/01/2005\nSV002,Tran Thi B,CNTT02,");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Empty(result.Errors);
            Assert.Equal(2, result.SinhViens.Count);
            Assert.Equal("SV001", result.SinhViens[0].MaSV);
            Assert.Equal("Tran Thi B", result.SinhViens[1].HoTen);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ImportSinhVienCsv_BaoLoiTrungVaNgaySinhKhongHopLe()
    {
        var filePath = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filePath,
                "SV001,Nguyen Van A,CNTT01,01/01/2005\nSV001,Tran Thi B,CNTT02,01/01/2006\nSV002,Le Van C,CNTT03,khong-hop-le");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Single(result.SinhViens);
            Assert.Equal(2, result.Errors.Count);
            Assert.Contains("trùng", result.Errors[0]);
            Assert.Contains("ngày sinh", result.Errors[1]);
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}

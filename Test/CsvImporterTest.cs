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

    [Fact]
    public void ImportSinhVienCsv_DocTruongCoDauPhayVaNgoacKepVoiDauChamPhay()
    {
        var filePath = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filePath,
                "MaSV;HoTen;Lop;NgaySinh\r\nSV001;\"Nguyễn, Văn \"\"An\"\"\";CNTT01;31/12/2004");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Empty(result.Errors);
            var student = Assert.Single(result.SinhViens);
            Assert.Equal("Nguyễn, Văn \"An\"", student.HoTen);
            Assert.Equal(new DateTime(2004, 12, 31), student.NgaySinh);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ImportSinhVienCsv_KhongChonSemicolonTrongNoiDungHeaderLamDelimiter()
    {
        var filePath = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filePath,
                "MaSV,\"HoTen;Ten goi khac\",Lop,NgaySinh\nSV001,Nguyen Van A,CNTT01,2004-12-31");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Empty(result.Errors);
            var student = Assert.Single(result.SinhViens);
            Assert.Equal("CNTT01", student.Lop);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ImportSinhVienCsv_DocTruongCoXuongDong()
    {
        var filePath = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filePath,
                "MaSV,HoTen,Lop,NgaySinh\nSV001,\"Nguyen Van\nA\",CNTT01,2004-12-31");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Empty(result.Errors);
            Assert.Equal("Nguyen Van\nA", Assert.Single(result.SinhViens).HoTen);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ImportSinhVienCsv_DocNgayKhongPhuThuocCultureMay()
    {
        var filePath = Path.GetTempFileName();
        var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            File.WriteAllText(filePath, "SV001,Student,CNTT01,03/04/2004");

            var result = CsvImporter.ImportSinhVienCsv(filePath);

            Assert.Empty(result.Errors);
            Assert.Equal(new DateTime(2004, 4, 3), Assert.Single(result.SinhViens).NgaySinh);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = originalCulture;
            File.Delete(filePath);
        }
    }
}

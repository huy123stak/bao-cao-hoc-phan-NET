using Core.Data;
using Core.Models;
using Core.Repos;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Test;

public class LichSuSuaDiemTest
{
    [Fact]
    public void TaoLichSuNeuThayDoi_KhiDiemThayDoi_TaoBanGhiDayDu()
    {
        var cu = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 7.0m, DiemThi = 6.5m };
        var moi = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 8.0m, DiemThi = 7.5m };
        var thoiGian = new DateTime(2026, 12, 15, 11, 30, 0);

        var log = DiemRepo.TaoLichSuNeuThayDoi(cu, moi, "  Phúc khảo bài thi  ", thoiGian, "DOMAIN\\tester");

        Assert.NotNull(log);
        Assert.Equal("SV01", log.MaSV);
        Assert.Equal("NET1", log.MaMon);
        Assert.Equal(1, log.HocKy);
        Assert.Equal(7.0m, log.DiemQuaTrinhCu);
        Assert.Equal(6.5m, log.DiemThiCu);
        Assert.Equal(8.0m, log.DiemQuaTrinhMoi);
        Assert.Equal(7.5m, log.DiemThiMoi);
        Assert.Equal("Phúc khảo bài thi", log.LyDo);
        Assert.Equal(thoiGian, log.ThoiGianSua);
        Assert.Equal("DOMAIN\\tester", log.NguoiSua);
    }

    [Fact]
    public void TaoLichSuNeuThayDoi_KhiDiemKhongDoi_TraVeNull()
    {
        var cu = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 7.0m, DiemThi = 6.5m };
        var moi = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 7.0m, DiemThi = 6.5m };

        var log = DiemRepo.TaoLichSuNeuThayDoi(cu, moi, "Không đổi");

        Assert.Null(log);
    }

    [Fact]
    public void TaoLichSuNeuThayDoi_KhongNhapLyDo_DungLyDoMacDinh()
    {
        var cu = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 7.0m, DiemThi = 6.5m };
        var moi = new Diem { MaSV = "SV01", MaMon = "NET1", HocKy = 1, DiemQuaTrinh = 7.5m, DiemThi = 6.5m };

        var log = DiemRepo.TaoLichSuNeuThayDoi(cu, moi, "   ");

        Assert.NotNull(log);
        Assert.Equal("Cập nhật điểm", log.LyDo);
        Assert.False(string.IsNullOrWhiteSpace(log.NguoiSua));
    }

    [Fact]
    public void Migration_KhongCoThayDoiModelChuaTaoMigration()
    {
        using var db = AppDbContextFactory.Create("Server=.;Database=QuanLyDiem_Check;Trusted_Connection=True;");
        Assert.False(db.Database.HasPendingModelChanges());
    }
}

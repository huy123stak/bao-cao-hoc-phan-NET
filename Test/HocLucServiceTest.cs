using Core.Models;
using Core.Services;
using Xunit;

namespace Test;

public class HocLucServiceTest
{
    [Theory]
    [InlineData(3.80, "Xuất sắc")]
    [InlineData(3.60, "Xuất sắc")]
    [InlineData(3.20, "Giỏi")]
    [InlineData(2.50, "Khá")]
    [InlineData(2.00, "Trung bình")]
    [InlineData(1.00, "Yếu")]
    [InlineData(0.99, "Kém")]
    public void XepLoai_DungNguong(double gpa, string expected) =>
        Assert.Equal(expected, HocLucService.XepLoai((decimal)gpa));

    [Theory]
    [InlineData(-0.1)]
    [InlineData(4.1)]
    public void XepLoai_NgoaiKhoang_TuChoi(double gpa) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => HocLucService.XepLoai((decimal)gpa));

    [Fact]
    public void TinhKetQuaSinhVien_TinhTinChiDatNoVaCanhBao()
    {
        var sv = new SinhVien { MaSV = "SV01", HoTen = "Nguyen Van A", Lop = "CNTT01" };
        var ds = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { MaSV = "SV01", MaMon = "M1", HocKy = 1, DiemQuaTrinh = 8m, DiemThi = 8m }, new MonHoc { MaMon = "M1", TenMon = "Toan", SoTinChi = 3 }),
            (new Diem { MaSV = "SV01", MaMon = "M2", HocKy = 1, DiemQuaTrinh = 2m, DiemThi = 3m }, new MonHoc { MaMon = "M2", TenMon = "Ly", SoTinChi = 4 }),
            (new Diem { MaSV = "SV01", MaMon = "M3", HocKy = 1, DiemQuaTrinh = 2m, DiemThi = 2m }, new MonHoc { MaMon = "M3", TenMon = "Hoa", SoTinChi = 4 }),
        };

        var kq = HocLucService.TinhKetQuaSinhVien(sv, ds);

        Assert.Equal(11, kq.TongTinChi);
        Assert.Equal(3, kq.TinChiDat);
        Assert.Equal(8, kq.TinChiNo);
        Assert.True(kq.CanhBaoHocVu);
        Assert.Contains("GPA", kq.LyDoCanhBao);
        Assert.Contains("Nợ 8 tín chỉ", kq.LyDoCanhBao);
    }

    [Fact]
    public void TinhKetQuaSinhVien_HocLaiVanTinhCaLanRotVaLanDat()
    {
        var sinhVien = new SinhVien { MaSV = "SV_RETAKE", HoTen = "Student Retake", Lop = "CNTT01" };
        var mon = new MonHoc { MaMon = "M1", TenMon = "Mon hoc", SoTinChi = 3 };
        var attempts = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { MaSV = sinhVien.MaSV, MaMon = mon.MaMon, HocKy = 1, DiemQuaTrinh = 2m, DiemThi = 2m }, mon),
            (new Diem { MaSV = sinhVien.MaSV, MaMon = mon.MaMon, HocKy = 2, DiemQuaTrinh = 10m, DiemThi = 10m }, mon)
        };

        var result = HocLucService.TinhKetQuaSinhVien(sinhVien, attempts);

        Assert.Equal(3, result.TongTinChi);
        Assert.Equal(3, result.TinChiDat);
        Assert.Equal(0, result.TinChiNo);
        Assert.Equal(2m, result.Gpa);
    }

    [Fact]
    public void TinhKetQuaSinhVien_HocLaiLanGanNhatVanRot_TinhTinChiNoMotLan()
    {
        var sinhVien = new SinhVien { MaSV = "SV_RETAKE", HoTen = "Student Retake", Lop = "CNTT01" };
        var mon = new MonHoc { MaMon = "M1", TenMon = "Mon hoc", SoTinChi = 3 };
        var attempts = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { MaSV = sinhVien.MaSV, MaMon = mon.MaMon, HocKy = 1, DiemQuaTrinh = 10m, DiemThi = 10m }, mon),
            (new Diem { MaSV = sinhVien.MaSV, MaMon = mon.MaMon, HocKy = 2, DiemQuaTrinh = 2m, DiemThi = 2m }, mon)
        };

        var result = HocLucService.TinhKetQuaSinhVien(sinhVien, attempts);

        Assert.Equal(3, result.TongTinChi);
        Assert.Equal(0, result.TinChiDat);
        Assert.Equal(3, result.TinChiNo);
        Assert.Equal(2m, result.Gpa);
    }

    [Fact]
    public void TinhKetQuaSinhVien_KhongCoDiem_KhongCanhBao()
    {
        var sv = new SinhVien { MaSV = "SV02", HoTen = "Tran Thi B", Lop = "CNTT01" };
        var kq = HocLucService.TinhKetQuaSinhVien(sv, []);

        Assert.Equal(0m, kq.Gpa);
        Assert.Equal("Chưa có điểm", kq.XepLoai);
        Assert.False(kq.CanhBaoHocVu);
    }

    [Fact]
    public void ThongKeTheoMon_TinhTyLeDatVaDiemTB()
    {
        var mons = new List<MonHoc>
        {
            new() { MaMon = "CS01", TenMon = "Lap trinh C#", SoTinChi = 3 }
        };
        var diems = new List<Diem>
        {
            new() { MaSV = "SV01", MaMon = "CS01", HocKy = 1, DiemQuaTrinh = 8m, DiemThi = 8m },
            new() { MaSV = "SV02", MaMon = "CS01", HocKy = 1, DiemQuaTrinh = 3m, DiemThi = 3m }
        };

        var stats = HocLucService.ThongKeTheoMon(mons, diems);

        Assert.Single(stats);
        Assert.Equal(2, stats[0].TongLuotHoc);
        Assert.Equal(1, stats[0].SoDat);
        Assert.Equal(1, stats[0].SoTruot);
        Assert.Equal(50.00m, stats[0].TyLeDat);
        Assert.Equal(5.50m, stats[0].DiemTongKetTrungBinh);
    }
}

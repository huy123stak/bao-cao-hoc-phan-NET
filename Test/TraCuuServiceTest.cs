using Core.Models;
using Core.Services;
using Xunit;

namespace Test;

public class TraCuuServiceTest
{
    [Fact]
    public void LocSinhVien_TheoTuKhoaVaLop_KhongPhanBietHoaThuong()
    {
        var ds = new List<SinhVien>
        {
            new() { MaSV = "SV001", HoTen = "Nguyễn Văn An", Lop = "CNTT01" },
            new() { MaSV = "SV002", HoTen = "Trần Thị Bình", Lop = "CNTT02" },
            new() { MaSV = "SV003", HoTen = "Lê Văn An", Lop = "CNTT02" }
        };

        var kq = TraCuuService.LocSinhVien(ds, " an ", "cntt02");

        Assert.Single(kq);
        Assert.Equal("SV003", kq[0].MaSV);
    }

    [Fact]
    public void LocBangDiem_TheoHocKyVaTrangThaiDatTruot()
    {
        var ds = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { MaSV = "SV01", MaMon = "M1", HocKy = 1, DiemQuaTrinh = 8m, DiemThi = 8m }, new MonHoc { MaMon = "M1", TenMon = "Toan", SoTinChi = 3 }),
            (new Diem { MaSV = "SV01", MaMon = "M2", HocKy = 1, DiemQuaTrinh = 2m, DiemThi = 3m }, new MonHoc { MaMon = "M2", TenMon = "Ly", SoTinChi = 2 }),
            (new Diem { MaSV = "SV01", MaMon = "M3", HocKy = 2, DiemQuaTrinh = 7m, DiemThi = 7m }, new MonHoc { MaMon = "M3", TenMon = "Hoa", SoTinChi = 3 })
        };

        var truotHk1 = TraCuuService.LocBangDiem(ds, hocKy: 1, maMon: null, TrangThaiMon.Truot);
        var datTatCa = TraCuuService.LocBangDiem(ds, hocKy: null, maMon: "Tất cả", TrangThaiMon.Dat);

        Assert.Single(truotHk1);
        Assert.Equal("M2", truotHk1[0].Mon.MaMon);
        Assert.Equal(2, datTatCa.Count);
    }
}

using Core.Models;
using Core.Services;
using Xunit;

namespace Test;

public class GpaTest
{
    [Fact]
    public void GPA_TheoTinChi()
    {
        var ds = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { DiemQuaTrinh = 10, DiemThi = 10 }, new MonHoc { SoTinChi = 3 }), // A+ = 4.0
            (new Diem { DiemQuaTrinh = 5,  DiemThi = 5 },  new MonHoc { SoTinChi = 1 }), // D+ = 1.5
        };
        // (4.0*3 + 1.5*1) / 4 = 3.375 -> 3.38
        Assert.Equal(3.38m, GpaCalculator.TinhGPA(ds));
    }

    [Fact]
    public void GPA_KhongCoMon_TraVe0() =>
        Assert.Equal(0m, GpaCalculator.TinhGPA(new List<(Diem Diem, MonHoc Mon)>()));

    [Fact]
    public void GPA_TinChiKhongHopLe_TuChoi()
    {
        var ds = new List<(Diem Diem, MonHoc Mon)>
        {
            (new Diem { DiemQuaTrinh = 8, DiemThi = 8 }, new MonHoc { SoTinChi = 0 })
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => GpaCalculator.TinhGPA(ds));
    }
}

using Core.Services;
using Xunit;

namespace Test;

public class DiemTest
{
    [Fact]
    public void TongKet_DungCongThuc40_60()
    {
        // TC01 trong báo cáo: QT 8.0, thi 7.5 -> 7.7
        Assert.Equal(7.7m, DiemCalculator.TinhDiemTongKet(8.0m, 7.5m));
    }

    [Theory]
    [InlineData(9.0, "A+")]
    [InlineData(8.5, "A")]
    [InlineData(7.0, "B")]
    [InlineData(6.5, "C+")]
    [InlineData(5.5, "C")]
    [InlineData(4.0, "D")]
    [InlineData(3.99, "F")]
    public void DiemChu_DungNguong(double tk, string kq) =>
        Assert.Equal(kq, DiemCalculator.DiemChu((decimal)tk));

    [Fact]
    public void DiemChu_KhongCoKhoangTrong()
    {
        Assert.Equal("C", DiemCalculator.DiemChu(6.45m));
        Assert.Equal("A", DiemCalculator.DiemChu(8.95m));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(10.1)]
    public void TongKet_DiemNgoaiKhoang_TuChoi(double diem)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DiemCalculator.TinhDiemTongKet((decimal)diem, 7m));
    }
}

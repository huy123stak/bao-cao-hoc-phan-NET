namespace Core.Services;

/// <summary>Công thức trong báo cáo: 40% quá trình + 60% thi.</summary>
public static class DiemCalculator
{
    public const decimal TyLeQuaTrinh = 0.4m;
    public const decimal TyLeThi = 0.6m;

    public static decimal TinhDiemTongKet(decimal qt, decimal thi)
    {
        ValidateDiem(qt, nameof(qt));
        ValidateDiem(thi, nameof(thi));
        return Math.Round(qt * TyLeQuaTrinh + thi * TyLeThi, 2);
    }

    public static string DiemChu(decimal tk) => tk switch
    {
        >= 9.0m => "A+",
        >= 8.5m => "A",
        >= 8.0m => "B+",
        >= 7.0m => "B",
        >= 6.5m => "C+",
        >= 5.5m => "C",
        >= 5.0m => "D+",
        >= 4.0m => "D",
        _ => "F"
    };

    public static decimal DiemThang4(string diemChu) => diemChu switch
    {
        "A+" => 4.0m,
        "A" => 3.7m,
        "B+" => 3.5m,
        "B" => 3.0m,
        "C+" => 2.5m,
        "C" => 2.0m,
        "D+" => 1.5m,
        "D" => 1.0m,
        _ => 0.0m
    };

    private static void ValidateDiem(decimal diem, string paramName)
    {
        if (diem is < 0m or > 10m)
            throw new ArgumentOutOfRangeException(paramName, "Điểm phải nằm trong khoảng từ 0 đến 10.");
    }
}

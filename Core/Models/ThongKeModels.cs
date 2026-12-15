namespace Core.Models;

public enum TrangThaiMon
{
    TatCa = 0,
    Dat = 1,
    Truot = 2
}

public sealed record KetQuaHocTapSinhVien(
    SinhVien SinhVien,
    decimal Gpa,
    int TongTinChi,
    int TinChiDat,
    int TinChiNo,
    string XepLoai,
    bool CanhBaoHocVu,
    string LyDoCanhBao);

public sealed record ThongKeMonHoc(
    string MaMon,
    string TenMon,
    int SoTinChi,
    int TongLuotHoc,
    int SoDat,
    int SoTruot,
    decimal TyLeDat,
    decimal DiemTongKetTrungBinh);

public sealed record ImportDbResult(
    int AddedCount,
    IReadOnlyList<string> SkippedDuplicateMaSV,
    IReadOnlyList<string> Errors);

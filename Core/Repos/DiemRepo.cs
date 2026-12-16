using Core.Data;
using Core.Models;
using Core.Services;
using Microsoft.EntityFrameworkCore;

namespace Core.Repos;

public class DiemRepo : IDiemRepo
{
    private readonly string _connectionString;

    public DiemRepo(string connectionString) => _connectionString = connectionString;

    public async Task<List<Diem>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.Diems.AsNoTracking()
            .OrderBy(x => x.MaSV).ThenBy(x => x.MaMon).ThenBy(x => x.HocKy)
            .ToListAsync(ct);
    }

    public async Task<Diem?> GetByIdAsync(string maSV, string maMon, int hocKy, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.Diems.AsNoTracking().FirstOrDefaultAsync(x =>
            x.MaSV == maSV.Trim() && x.MaMon == maMon.Trim() && x.HocKy == hocKy, ct);
    }

    public async Task<List<Diem>> GetBySinhVienAsync(string maSV, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.Diems.AsNoTracking()
            .Where(x => x.MaSV == maSV.Trim())
            .OrderBy(x => x.HocKy).ThenBy(x => x.MaMon)
            .ToListAsync(ct);
    }

    public Task UpsertAsync(Diem diem, CancellationToken ct = default) =>
        UpsertWithAuditAsync(diem, lyDo: null, ct);

    public async Task UpsertWithAuditAsync(Diem diem, string? lyDo = null, CancellationToken ct = default)
    {
        Validate(diem);

        await using var db = AppDbContextFactory.Create(_connectionString);
        if (!await db.SinhViens.AnyAsync(x => x.MaSV == diem.MaSV, ct))
            throw new InvalidOperationException($"Không tìm thấy sinh viên: {diem.MaSV}");
        if (!await db.MonHocs.AnyAsync(x => x.MaMon == diem.MaMon, ct))
            throw new InvalidOperationException($"Không tìm thấy môn học: {diem.MaMon}");

        var existing = await db.Diems.FindAsync([diem.MaSV, diem.MaMon, diem.HocKy], ct);
        if (existing is null)
            db.Diems.Add(diem);
        else
        {
            var lichSu = TaoLichSuNeuThayDoi(existing, diem, lyDo);
            if (lichSu is not null)
                db.LichSuSuaDiems.Add(lichSu);

            existing.DiemQuaTrinh = diem.DiemQuaTrinh;
            existing.DiemThi = diem.DiemThi;
        }

        await db.SaveChangesAsync(ct);
    }

    /// <summary>Tạo bản ghi nhật ký nếu điểm quá trình hoặc điểm thi thực sự thay đổi.</summary>
    public static LichSuSuaDiem? TaoLichSuNeuThayDoi(
        Diem cu,
        Diem moi,
        string? lyDo = null,
        DateTime? thoiGianSua = null,
        string? nguoiSua = null)
    {
        ArgumentNullException.ThrowIfNull(cu);
        ArgumentNullException.ThrowIfNull(moi);

        if (cu.DiemQuaTrinh == moi.DiemQuaTrinh && cu.DiemThi == moi.DiemThi)
            return null;

        var lyDoChuan = string.IsNullOrWhiteSpace(lyDo) ? "Cập nhật điểm" : lyDo.Trim();
        if (lyDoChuan.Length > 250)
            lyDoChuan = lyDoChuan[..250];

        var nguoiSuaChuan = nguoiSua ?? $"{Environment.UserDomainName}\\{Environment.UserName}";
        if (string.IsNullOrWhiteSpace(nguoiSuaChuan))
            throw new InvalidOperationException("Không xác định được tài khoản Windows đang sửa điểm.");
        nguoiSuaChuan = nguoiSuaChuan.Trim();
        if (nguoiSuaChuan.Length > 256)
            throw new ArgumentOutOfRangeException(nameof(nguoiSua), "Tên người sửa không được vượt quá 256 ký tự.");

        return new LichSuSuaDiem
        {
            MaSV = cu.MaSV,
            MaMon = cu.MaMon,
            HocKy = cu.HocKy,
            DiemQuaTrinhCu = cu.DiemQuaTrinh,
            DiemThiCu = cu.DiemThi,
            DiemQuaTrinhMoi = moi.DiemQuaTrinh,
            DiemThiMoi = moi.DiemThi,
            ThoiGianSua = thoiGianSua ?? DateTime.Now,
            NguoiSua = nguoiSuaChuan,
            LyDo = lyDoChuan
        };
    }

    public async Task DeleteAsync(string maSV, string maMon, int hocKy, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        var diem = await db.Diems.FindAsync([maSV.Trim(), maMon.Trim(), hocKy], ct);
        if (diem is null) return;

        db.Diems.Remove(diem);
        await db.SaveChangesAsync(ct);
    }

    private static void Validate(Diem diem)
    {
        ArgumentNullException.ThrowIfNull(diem);
        diem.MaSV = diem.MaSV.Trim();
        diem.MaMon = diem.MaMon.Trim();

        if (diem.MaSV.Length == 0)
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(diem));
        if (diem.MaMon.Length == 0)
            throw new ArgumentException("Mã môn học không được để trống.", nameof(diem));
        if (diem.HocKy <= 0)
            throw new ArgumentOutOfRangeException(nameof(diem), "Học kỳ phải lớn hơn 0.");

        DiemCalculator.TinhDiemTongKet(diem.DiemQuaTrinh, diem.DiemThi);
    }
}

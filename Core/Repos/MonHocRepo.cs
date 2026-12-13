using Core.Data;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Repos;

public class MonHocRepo : IMonHocRepo
{
    private readonly string _connectionString;

    public MonHocRepo(string connectionString) => _connectionString = connectionString;

    public async Task<List<MonHoc>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.MonHocs.AsNoTracking().OrderBy(x => x.MaMon).ToListAsync(ct);
    }

    public async Task<MonHoc?> GetByIdAsync(string maMon, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.MonHocs.AsNoTracking().FirstOrDefaultAsync(x => x.MaMon == maMon.Trim(), ct);
    }

    public async Task AddAsync(MonHoc monHoc, CancellationToken ct = default)
    {
        Validate(monHoc);

        await using var db = AppDbContextFactory.Create(_connectionString);
        if (await db.MonHocs.AnyAsync(x => x.MaMon == monHoc.MaMon, ct))
            throw new InvalidOperationException($"Mã môn học đã tồn tại: {monHoc.MaMon}");

        db.MonHocs.Add(monHoc);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(MonHoc monHoc, CancellationToken ct = default)
    {
        Validate(monHoc);

        await using var db = AppDbContextFactory.Create(_connectionString);
        var existing = await db.MonHocs.FindAsync([monHoc.MaMon], ct);
        if (existing is null)
            throw new InvalidOperationException($"Không tìm thấy môn học: {monHoc.MaMon}");

        existing.TenMon = monHoc.TenMon;
        existing.SoTinChi = monHoc.SoTinChi;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(string maMon, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(maMon))
            throw new ArgumentException("Mã môn học không được để trống.", nameof(maMon));

        await using var db = AppDbContextFactory.Create(_connectionString);
        var monHoc = await db.MonHocs.FindAsync([maMon.Trim()], ct);
        if (monHoc is null) return;

        db.MonHocs.Remove(monHoc);
        await db.SaveChangesAsync(ct);
    }

    private static void Validate(MonHoc monHoc)
    {
        ArgumentNullException.ThrowIfNull(monHoc);
        monHoc.MaMon = monHoc.MaMon.Trim();
        monHoc.TenMon = monHoc.TenMon.Trim();

        if (monHoc.MaMon.Length == 0)
            throw new ArgumentException("Mã môn học không được để trống.", nameof(monHoc));
        if (monHoc.TenMon.Length == 0)
            throw new ArgumentException("Tên môn học không được để trống.", nameof(monHoc));
        if (monHoc.SoTinChi <= 0)
            throw new ArgumentOutOfRangeException(nameof(monHoc), "Số tín chỉ phải lớn hơn 0.");
    }
}

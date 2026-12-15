using Core.Data;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Repos;

/// <summary>Mỗi thao tác mở một DbContext ngắn, dùng xong đóng ngay.</summary>
public class SinhVienRepo : ISinhVienRepo
{
    private readonly string _connectionString;

    public SinhVienRepo(string connectionString) => _connectionString = connectionString;

    public async Task<List<SinhVien>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.SinhViens.AsNoTracking().OrderBy(x => x.MaSV).ToListAsync(ct);
    }

    public async Task<SinhVien?> GetByIdAsync(string maSV, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.SinhViens.AsNoTracking().FirstOrDefaultAsync(x => x.MaSV == maSV, ct);
    }

    public async Task AddAsync(SinhVien sv, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(sv);
        sv.MaSV = sv.MaSV.Trim();
        sv.HoTen = sv.HoTen.Trim();
        sv.Lop = sv.Lop.Trim();

        await using var db = AppDbContextFactory.Create(_connectionString);
        if (await db.SinhViens.AnyAsync(x => x.MaSV == sv.MaSV, ct))
            throw new InvalidOperationException($"Mã SV '{sv.MaSV}' đã tồn tại. Vui lòng nhập mã khác.");

        db.SinhViens.Add(sv);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            throw new InvalidOperationException($"Mã SV '{sv.MaSV}' vừa được thêm ở nơi khác. Vui lòng dùng mã khác.", ex);
        }
    }

    private static bool IsDuplicateKey(DbUpdateException exception)
    {
        var error = exception.InnerException;
        if (error is Microsoft.Data.SqlClient.SqlException sqlException)
            return sqlException.Number is 2601 or 2627;
        if (error is MySqlConnector.MySqlException mySqlException)
            return mySqlException.Number == 1062;
        return false;
    }

    public async Task AddRangeAsync(IEnumerable<SinhVien> sinhViens, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(sinhViens);
        var list = sinhViens.ToList();
        if (list.Count == 0) return;

        await using var db = AppDbContextFactory.Create(_connectionString);
        await db.SinhViens.AddRangeAsync(list, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(SinhVien sv, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        db.SinhViens.Update(sv);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(string maSV, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        var sv = await db.SinhViens.FindAsync([maSV], ct);
        if (sv is null) return;
        db.SinhViens.Remove(sv);
        await db.SaveChangesAsync(ct);
    }
}

using Core.Data;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Repos;

public class LichSuSuaDiemRepo : ILichSuSuaDiemRepo
{
    private readonly string _connectionString;

    public LichSuSuaDiemRepo(string connectionString) => _connectionString = connectionString;

    public async Task<List<LichSuSuaDiem>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.LichSuSuaDiems.AsNoTracking()
            .OrderByDescending(x => x.ThoiGianSua)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<List<LichSuSuaDiem>> GetBySinhVienAsync(string maSV, CancellationToken ct = default)
    {
        await using var db = AppDbContextFactory.Create(_connectionString);
        return await db.LichSuSuaDiems.AsNoTracking()
            .Where(x => x.MaSV == maSV.Trim())
            .OrderByDescending(x => x.ThoiGianSua)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);
    }
}

using Core.Models;

namespace Core.Repos;

public interface IDiemRepo
{
    Task<List<Diem>> GetAllAsync(CancellationToken ct = default);
    Task<Diem?> GetByIdAsync(string maSV, string maMon, int hocKy, CancellationToken ct = default);
    Task<List<Diem>> GetBySinhVienAsync(string maSV, CancellationToken ct = default);
    Task UpsertAsync(Diem diem, CancellationToken ct = default);
    Task UpsertWithAuditAsync(Diem diem, string? lyDo = null, CancellationToken ct = default);
    Task DeleteAsync(string maSV, string maMon, int hocKy, CancellationToken ct = default);
}

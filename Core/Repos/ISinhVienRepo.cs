using Core.Models;

namespace Core.Repos;

public interface ISinhVienRepo
{
    Task<List<SinhVien>> GetAllAsync(CancellationToken ct = default);
    Task<SinhVien?> GetByIdAsync(string maSV, CancellationToken ct = default);
    Task AddAsync(SinhVien sv, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<SinhVien> sinhViens, CancellationToken ct = default);
    Task UpdateAsync(SinhVien sv, CancellationToken ct = default);
    Task DeleteAsync(string maSV, CancellationToken ct = default);
}

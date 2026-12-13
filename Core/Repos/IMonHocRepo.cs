using Core.Models;

namespace Core.Repos;

public interface IMonHocRepo
{
    Task<List<MonHoc>> GetAllAsync(CancellationToken ct = default);
    Task<MonHoc?> GetByIdAsync(string maMon, CancellationToken ct = default);
    Task AddAsync(MonHoc monHoc, CancellationToken ct = default);
    Task UpdateAsync(MonHoc monHoc, CancellationToken ct = default);
    Task DeleteAsync(string maMon, CancellationToken ct = default);
}

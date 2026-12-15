using Core.Models;

namespace Core.Repos;

public interface ILichSuSuaDiemRepo
{
    Task<List<LichSuSuaDiem>> GetAllAsync(CancellationToken ct = default);
    Task<List<LichSuSuaDiem>> GetBySinhVienAsync(string maSV, CancellationToken ct = default);
}

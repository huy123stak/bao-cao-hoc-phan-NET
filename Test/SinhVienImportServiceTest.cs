using Core.Models;
using Core.Repos;
using Core.Services;
using Xunit;

namespace Test;

public class SinhVienImportServiceTest
{
    private sealed class FakeSinhVienRepo : ISinhVienRepo
    {
        public List<SinhVien> Data { get; } = [];

        public Task<List<SinhVien>> GetAllAsync(CancellationToken ct = default) =>
            Task.FromResult(Data.ToList());

        public Task<SinhVien?> GetByIdAsync(string maSV, CancellationToken ct = default) =>
            Task.FromResult(Data.FirstOrDefault(x => x.MaSV == maSV));

        public Task AddAsync(SinhVien sv, CancellationToken ct = default)
        {
            Data.Add(sv);
            return Task.CompletedTask;
        }

        public Task AddRangeAsync(IEnumerable<SinhVien> sinhViens, CancellationToken ct = default)
        {
            Data.AddRange(sinhViens);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(SinhVien sv, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeleteAsync(string maSV, CancellationToken ct = default) => Task.CompletedTask;
    }

    [Fact]
    public async Task ImportVaLuuAsync_BoQuaMaTrungDbVaLuuSinhVienMoi()
    {
        var repo = new FakeSinhVienRepo();
        repo.Data.Add(new SinhVien { MaSV = "SV001", HoTen = "Đã tồn tại", Lop = "CNTT01" });

        var filePath = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(filePath,
                "MaSV,HoTen,Lop,NgaySinh\nSV001,Nguyen Van A,CNTT01,01/01/2005\nSV002,Tran Thi B,CNTT02,02/02/2005\nSV003,Le Van C,CNTT03,khong-hop-le");

            var result = await SinhVienImportService.ImportVaLuuAsync(filePath, repo);

            Assert.Equal(1, result.AddedCount);
            Assert.Single(result.SkippedDuplicateMaSV);
            Assert.Equal("SV001", result.SkippedDuplicateMaSV[0]);
            Assert.Single(result.Errors);
            Assert.Equal(2, repo.Data.Count);
            Assert.Contains(repo.Data, x => x.MaSV == "SV002");
        }
        finally
        {
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}

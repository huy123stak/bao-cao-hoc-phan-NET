using Core.IO;
using Core.Models;
using Core.Repos;

namespace Core.Services;

public static class SinhVienImportService
{
    public static async Task<ImportDbResult> ImportVaLuuAsync(
        string filePath,
        ISinhVienRepo svRepo,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(svRepo);

        var csvResult = CsvImporter.ImportSinhVienCsv(filePath);
        if (csvResult.SinhViens.Count == 0)
            return new ImportDbResult(0, Array.Empty<string>(), csvResult.Errors);

        var existing = await svRepo.GetAllAsync(ct);
        var existingIds = new HashSet<string>(
            existing.Select(x => x.MaSV.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var toAdd = new List<SinhVien>();
        var skipped = new List<string>();

        foreach (var sv in csvResult.SinhViens)
        {
            if (existingIds.Add(sv.MaSV.Trim()))
                toAdd.Add(sv);
            else
                skipped.Add(sv.MaSV);
        }

        if (toAdd.Count > 0)
            await svRepo.AddRangeAsync(toAdd, ct);

        return new ImportDbResult(toAdd.Count, skipped, csvResult.Errors);
    }
}

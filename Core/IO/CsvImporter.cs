using System.Globalization;
using System.Text;
using Core.Models;

namespace Core.IO;

public sealed record CsvImportResult(IReadOnlyList<SinhVien> SinhViens, IReadOnlyList<string> Errors);

public static class CsvImporter
{
    public static CsvImportResult ImportSinhVienCsv(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var sinhViens = new List<SinhVien>();
        var errors = new List<string>();
        var maDaNhap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(filePath))
        {
            errors.Add("Kh\u00F4ng t\u00ECm th\u1EA5y t\u1EC7p CSV.");
            return new CsvImportResult(sinhViens, errors);
        }

        var lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            errors.Add("T\u1EC7p CSV kh\u00F4ng c\u00F3 d\u1EEF li\u1EC7u.");
            return new CsvImportResult(sinhViens, errors);
        }

        var separator = lines[0].Contains(';') ? ';' : ',';
        var startLine = IsHeader(lines[0]) ? 1 : 0;

        for (var i = startLine; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            var columns = line.Split(separator);
            if (columns.Length < 3)
            {
                errors.Add($"D\u00F2ng {i + 1}: thi\u1EBFu c\u1ED9t d\u1EEF li\u1EC7u.");
                continue;
            }

            var maSV = columns[0].Trim();
            var hoTen = columns[1].Trim();
            var lop = columns[2].Trim();

            if (maSV.Length == 0 || hoTen.Length == 0)
            {
                errors.Add($"D\u00F2ng {i + 1}: m\u00E3 SV v\u00E0 h\u1ECD t\u00EAn kh\u00F4ng \u0111\u01B0\u1EE3c \u0111\u1EC3 tr\u1ED1ng.");
                continue;
            }

            if (!maDaNhap.Add(maSV))
            {
                errors.Add($"D\u00F2ng {i + 1}: m\u00E3 SV {maSV} b\u1ECB tr\u00F9ng trong t\u1EC7p.");
                continue;
            }

            DateTime? ngaySinh = null;
            if (columns.Length >= 4 && !string.IsNullOrWhiteSpace(columns[3]))
            {
                if (!DateTime.TryParse(columns[3].Trim(), out var parsed))
                {
                    errors.Add($"D\u00F2ng {i + 1}: ng\u00E0y sinh kh\u00F4ng h\u1EE3p l\u1EC7.");
                    continue;
                }
                ngaySinh = parsed;
            }

            sinhViens.Add(new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                Lop = lop,
                NgaySinh = ngaySinh
            });
        }

        return new CsvImportResult(sinhViens, errors);
    }

    private static bool IsHeader(string firstLine)
    {
        var normalized = firstLine.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);
        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                builder.Append(character);
        }

        var text = builder.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        return text.Contains("masv") || text.Contains("ma sv") || text.Contains("ho ten");
    }
}

using System.Globalization;
using System.Text;
using Core.Models;

namespace Core.IO;

public sealed record CsvImportResult(IReadOnlyList<SinhVien> SinhViens, IReadOnlyList<string> Errors);

public static class CsvImporter
{
    private sealed record CsvRecord(IReadOnlyList<string> Columns, int LineNumber, string? Error);

    private static readonly string[] DateFormats = ["d/M/yyyy", "dd/MM/yyyy", "yyyy-MM-dd", "d-M-yyyy", "dd-MM-yyyy"];

    public static CsvImportResult ImportSinhVienCsv(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var sinhViens = new List<SinhVien>();
        var errors = new List<string>();
        var maDaNhap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(filePath))
        {
            errors.Add("Không tìm thấy tệp CSV.");
            return new CsvImportResult(sinhViens, errors);
        }

        var content = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(content))
        {
            errors.Add("Tệp CSV không có dữ liệu.");
            return new CsvImportResult(sinhViens, errors);
        }

        var separator = DetectSeparator(content);
        var records = ParseRecords(content, separator);
        var startRecord = records.Count > 0 && records[0].Error is null && IsHeader(records[0].Columns) ? 1 : 0;

        for (var i = startRecord; i < records.Count; i++)
        {
            var record = records[i];
            if (record.Error is not null)
            {
                errors.Add($"Dòng {record.LineNumber}: {record.Error}");
                continue;
            }

            var columns = record.Columns;
            if (columns.Count < 3)
            {
                errors.Add($"Dòng {record.LineNumber}: thiếu cột dữ liệu.");
                continue;
            }

            var maSV = columns[0].Trim();
            var hoTen = columns[1].Trim();
            var lop = columns[2].Trim();

            if (maSV.Length == 0 || hoTen.Length == 0)
            {
                errors.Add($"Dòng {record.LineNumber}: mã SV và họ tên không được để trống.");
                continue;
            }

            if (!maDaNhap.Add(maSV))
            {
                errors.Add($"Dòng {record.LineNumber}: mã SV {maSV} bị trùng trong tệp.");
                continue;
            }

            DateTime? ngaySinh = null;
            if (columns.Count >= 4 && !string.IsNullOrWhiteSpace(columns[3]))
            {
                if (!DateTime.TryParseExact(columns[3].Trim(), DateFormats, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var parsed))
                {
                    errors.Add($"Dòng {record.LineNumber}: ngày sinh không hợp lệ; dùng dd/MM/yyyy hoặc yyyy-MM-dd.");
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

    private static char DetectSeparator(string content)
    {
        var commaCount = 0;
        var semicolonCount = 0;
        var inQuotes = false;

        for (var i = 0; i < content.Length; i++)
        {
            var character = content[i];
            if (character == '"')
            {
                if (inQuotes && i + 1 < content.Length && content[i + 1] == '"')
                {
                    i++;
                    continue;
                }
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && (character == '\r' || character == '\n'))
                break;
            if (inQuotes)
                continue;

            if (character == ',') commaCount++;
            if (character == ';') semicolonCount++;
        }

        return semicolonCount > commaCount ? ';' : ',';
    }

    private static List<CsvRecord> ParseRecords(string content, char separator)
    {
        var records = new List<CsvRecord>();
        var columns = new List<string>();
        var field = new StringBuilder();
        var lineNumber = 1;
        var recordStartLine = 1;
        var inQuotes = false;
        var afterClosingQuote = false;
        var hasRecordContent = false;
        string? recordError = null;

        void CompleteRecord()
        {
            columns.Add(field.ToString());
            if (hasRecordContent || columns.Any(x => x.Length > 0))
                records.Add(new CsvRecord(columns.ToArray(), recordStartLine, recordError));
            columns.Clear();
            field.Clear();
            recordError = null;
            hasRecordContent = false;
            afterClosingQuote = false;
        }

        for (var i = 0; i < content.Length; i++)
        {
            var character = content[i];
            if (inQuotes)
            {
                if (character == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                        afterClosingQuote = true;
                    }
                }
                else if (character == '\r' || character == '\n')
                {
                    field.Append('\n');
                    if (character == '\r' && i + 1 < content.Length && content[i + 1] == '\n') i++;
                    lineNumber++;
                }
                else
                {
                    field.Append(character);
                }
                continue;
            }

            if (afterClosingQuote)
            {
                if (character == separator)
                {
                    columns.Add(field.ToString());
                    field.Clear();
                    afterClosingQuote = false;
                    hasRecordContent = true;
                    continue;
                }
                if (character == '\r' || character == '\n')
                {
                    CompleteRecord();
                    if (character == '\r' && i + 1 < content.Length && content[i + 1] == '\n') i++;
                    lineNumber++;
                    recordStartLine = lineNumber;
                    continue;
                }
                if (char.IsWhiteSpace(character)) continue;

                recordError ??= "có ký tự không hợp lệ sau dấu ngoặc kép đóng.";
                afterClosingQuote = false;
                field.Append(character);
                continue;
            }

            if (character == '"')
            {
                if (field.Length == 0)
                {
                    inQuotes = true;
                    hasRecordContent = true;
                }
                else
                {
                    recordError ??= "dấu ngoặc kép không hợp lệ trong trường dữ liệu.";
                    field.Append(character);
                }
                continue;
            }

            if (character == separator)
            {
                columns.Add(field.ToString());
                field.Clear();
                hasRecordContent = true;
                continue;
            }

            if (character == '\r' || character == '\n')
            {
                CompleteRecord();
                if (character == '\r' && i + 1 < content.Length && content[i + 1] == '\n') i++;
                lineNumber++;
                recordStartLine = lineNumber;
                continue;
            }

            field.Append(character);
            hasRecordContent |= !char.IsWhiteSpace(character);
        }

        if (inQuotes)
            recordError ??= "trường CSV có dấu ngoặc kép chưa đóng.";

        if (hasRecordContent || columns.Count > 0 || field.Length > 0 || afterClosingQuote)
            CompleteRecord();

        return records;
    }

    private static bool IsHeader(IEnumerable<string> columns)
    {
        var firstLine = string.Join(" ", columns);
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

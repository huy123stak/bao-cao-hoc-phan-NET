using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.IO;
using Core.Models;
using Core.Repos;
using Core.Services;

namespace UI.ViewModels;

public sealed record DiemChiTietItem(
    string MaMon,
    string TenMon,
    int SoTinChi,
    int HocKy,
    decimal DiemQuaTrinh,
    decimal DiemThi,
    decimal DiemTongKet,
    string DiemChu);

public sealed record SinhVienDanhSachItem(SinhVien SinhVien, decimal Gpa);

public partial class SinhVienViewModel : ObservableObject
{
    private readonly ISinhVienRepo _svRepo;
    private List<SinhVien> _allSinhViens = [];
    private List<MonHoc> _allMonHocs = [];
    private List<Diem> _allDiems = [];

    [ObservableProperty] private string _tuKhoaTimKiem = string.Empty;
    [ObservableProperty] private string _lopDangChon = "Tất cả";
    [ObservableProperty] private string _gpaTu = string.Empty;
    [ObservableProperty] private string _gpaDen = string.Empty;
    [ObservableProperty] private string _loiLocGpa = string.Empty;
    [ObservableProperty] private SinhVienDanhSachItem? _sinhVienDanhSachDangChon;
    [ObservableProperty] private string _hocKyLoc = "Tất cả";
    [ObservableProperty] private string _monLoc = "Tất cả";
    [ObservableProperty] private TrangThaiMon _trangThaiLoc = TrangThaiMon.TatCa;
    [ObservableProperty] private string _tomTatHocTap = "Chọn một sinh viên để xem bảng điểm và GPA.";

    public SinhVien? SinhVienDangChon => SinhVienDanhSachDangChon?.SinhVien;

    public ObservableCollection<string> DanhSachLop { get; } = ["Tất cả"];
    public ObservableCollection<string> DanhSachHocKyLoc { get; } = ["Tất cả"];
    public ObservableCollection<string> DanhSachMonLoc { get; } = ["Tất cả"];
    public ObservableCollection<SinhVienDanhSachItem> DanhSachSinhVien { get; } = [];
    public ObservableCollection<DiemChiTietItem> BangDiemChiTiet { get; } = [];

    public IReadOnlyList<TrangThaiMon> DanhSachTrangThai { get; } =
        [TrangThaiMon.TatCa, TrangThaiMon.Dat, TrangThaiMon.Truot];

    public SinhVienViewModel(ISinhVienRepo svRepo) => _svRepo = svRepo;

    partial void OnTuKhoaTimKiemChanged(string value) => ApDungLocSinhVien();
    partial void OnLopDangChonChanged(string value) => ApDungLocSinhVien();
    partial void OnGpaTuChanged(string value) => ApDungLocSinhVien();
    partial void OnGpaDenChanged(string value) => ApDungLocSinhVien();
    partial void OnSinhVienDanhSachDangChonChanged(SinhVienDanhSachItem? value) => CapNhatBangDiemChiTiet();
    partial void OnHocKyLocChanged(string value) => CapNhatBangDiemChiTiet();
    partial void OnMonLocChanged(string value) => CapNhatBangDiemChiTiet();
    partial void OnTrangThaiLocChanged(TrangThaiMon value) => CapNhatBangDiemChiTiet();

    public void CapNhatNguonDuLieu(List<SinhVien> sinhViens, List<MonHoc> monHocs, List<Diem> diems)
    {
        var selectedMaSv = SinhVienDangChon?.MaSV;

        _allSinhViens = sinhViens;
        _allMonHocs = monHocs;
        _allDiems = diems;

        CapNhatDanhSachBoLoc();
        ApDungLocSinhVien();

        if (!string.IsNullOrEmpty(selectedMaSv))
            SinhVienDanhSachDangChon = DanhSachSinhVien.FirstOrDefault(x => x.SinhVien.MaSV == selectedMaSv);

        if (SinhVienDanhSachDangChon is null && DanhSachSinhVien.Count > 0)
            SinhVienDanhSachDangChon = DanhSachSinhVien[0];
        else
            CapNhatBangDiemChiTiet();
    }

    public async Task ThemSinhVienMauAsync()
    {
        await _svRepo.AddAsync(new SinhVien
        {
            MaSV = "SV" + Guid.NewGuid().ToString("N")[..18].ToUpperInvariant(),
            HoTen = "Sinh viên mẫu",
            Lop = "CNTT01",
            NgaySinh = new DateTime(2005, 1, 1)
        });
    }

    public Task<ImportDbResult> ImportCsvAsync(string filePath) =>
        SinhVienImportService.ImportVaLuuAsync(filePath, _svRepo);

    public void ExportBangDiemCsv(string filePath)
    {
        if (SinhVienDangChon is null)
            throw new InvalidOperationException("Vui lòng chọn sinh viên cần xuất bảng điểm.");

        var dsGhep = LayDiemGhepCuaSinhVien(SinhVienDangChon.MaSV);
        CsvExporter.ExportBangDiemSinhVienCsv(filePath, SinhVienDangChon, dsGhep);
    }

    private void CapNhatDanhSachBoLoc()
    {
        var currentLop = LopDangChon;
        DanhSachLop.Clear();
        DanhSachLop.Add("Tất cả");
        foreach (var lop in _allSinhViens
                     .Select(x => x.Lop.Trim())
                     .Where(x => x.Length > 0)
                     .Distinct(StringComparer.OrdinalIgnoreCase)
                     .OrderBy(x => x))
        {
            DanhSachLop.Add(lop);
        }
        LopDangChon = DanhSachLop.Contains(currentLop) ? currentLop : "Tất cả";

        var currentHk = HocKyLoc;
        DanhSachHocKyLoc.Clear();
        DanhSachHocKyLoc.Add("Tất cả");
        foreach (var hk in _allDiems.Select(x => x.HocKy).Distinct().OrderBy(x => x))
            DanhSachHocKyLoc.Add(hk.ToString());
        HocKyLoc = DanhSachHocKyLoc.Contains(currentHk) ? currentHk : "Tất cả";

        var currentMon = MonLoc;
        DanhSachMonLoc.Clear();
        DanhSachMonLoc.Add("Tất cả");
        foreach (var maMon in _allMonHocs.Select(x => x.MaMon).OrderBy(x => x))
            DanhSachMonLoc.Add(maMon);
        MonLoc = DanhSachMonLoc.Contains(currentMon) ? currentMon : "Tất cả";
    }

    private void ApDungLocSinhVien()
    {
        var selectedMaSV = SinhVienDangChon?.MaSV;
        if (!TryParseGpaFilter(GpaTu, out var gpaTu) || !TryParseGpaFilter(GpaDen, out var gpaDen) ||
            gpaTu is < 0m or > 4m || gpaDen is < 0m or > 4m ||
            (gpaTu.HasValue && gpaDen.HasValue && gpaTu.Value > gpaDen.Value))
        {
            LoiLocGpa = "GPA lọc phải trong khoảng 0–4 và mức từ không lớn hơn mức đến.";
            DanhSachSinhVien.Clear();
            SinhVienDanhSachDangChon = null;
            CapNhatBangDiemChiTiet();
            return;
        }

        LoiLocGpa = string.Empty;
        var monMap = _allMonHocs.ToDictionary(x => x.MaMon, StringComparer.OrdinalIgnoreCase);
        var filtered = TraCuuService.LocSinhVien(_allSinhViens, TuKhoaTimKiem, LopDangChon)
            .Select(sv => new SinhVienDanhSachItem(
                sv,
                HocLucService.TinhKetQuaSinhVien(sv, _allDiems
                    .Where(d => string.Equals(d.MaSV, sv.MaSV, StringComparison.OrdinalIgnoreCase))
                    .Where(d => monMap.ContainsKey(d.MaMon))
                    .Select(d => (d, monMap[d.MaMon]))).Gpa))
            .Where(item => !gpaTu.HasValue || item.Gpa >= gpaTu.Value)
            .Where(item => !gpaDen.HasValue || item.Gpa <= gpaDen.Value)
            .ToList();

        DanhSachSinhVien.Clear();
        foreach (var item in filtered)
            DanhSachSinhVien.Add(item);

        SinhVienDanhSachDangChon = filtered.FirstOrDefault(x => x.SinhVien.MaSV == selectedMaSV)
            ?? filtered.FirstOrDefault();
    }

    private static bool TryParseGpaFilter(string text, out decimal? value)
    {
        var normalized = text.Trim().Replace(',', '.');
        if (normalized.Length == 0)
        {
            value = null;
            return true;
        }

        if (decimal.TryParse(normalized, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var parsed))
        {
            value = parsed;
            return true;
        }

        value = null;
        return false;
    }

    private void CapNhatBangDiemChiTiet()
    {
        BangDiemChiTiet.Clear();
        if (SinhVienDangChon is null)
        {
            TomTatHocTap = "Chọn một sinh viên để xem bảng điểm và GPA.";
            return;
        }

        var dsGhep = LayDiemGhepCuaSinhVien(SinhVienDangChon.MaSV);
        var kq = HocLucService.TinhKetQuaSinhVien(SinhVienDangChon, dsGhep);
        TomTatHocTap = kq.CanhBaoHocVu
            ? $"GPA: {kq.Gpa:0.00} | Tín chỉ đạt/nợ: {kq.TinChiDat}/{kq.TinChiNo} | Xếp loại: {kq.XepLoai} | CẢNH BÁO: {kq.LyDoCanhBao}"
            : $"GPA: {kq.Gpa:0.00} | Tín chỉ đạt/nợ: {kq.TinChiDat}/{kq.TinChiNo} | Xếp loại: {kq.XepLoai}";

        int? hocKyFilter = int.TryParse(HocKyLoc, out var hk) ? hk : null;
        var filtered = TraCuuService.LocBangDiem(dsGhep, hocKyFilter, MonLoc, TrangThaiLoc);

        foreach (var (diem, mon) in filtered)
        {
            BangDiemChiTiet.Add(new DiemChiTietItem(
                mon.MaMon,
                mon.TenMon,
                mon.SoTinChi,
                diem.HocKy,
                diem.DiemQuaTrinh,
                diem.DiemThi,
                diem.DiemTongKet,
                diem.DiemChu));
        }
    }

    private List<(Diem Diem, MonHoc Mon)> LayDiemGhepCuaSinhVien(string maSV)
    {
        var monMap = _allMonHocs.ToDictionary(m => m.MaMon, StringComparer.OrdinalIgnoreCase);
        return _allDiems
            .Where(d => string.Equals(d.MaSV, maSV, StringComparison.OrdinalIgnoreCase))
            .Where(d => monMap.ContainsKey(d.MaMon))
            .Select(d => (d, monMap[d.MaMon]))
            .ToList();
    }
}

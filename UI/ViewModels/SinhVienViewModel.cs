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

public partial class SinhVienViewModel : ObservableObject
{
    private readonly ISinhVienRepo _svRepo;
    private List<SinhVien> _allSinhViens = [];
    private List<MonHoc> _allMonHocs = [];
    private List<Diem> _allDiems = [];

    [ObservableProperty] private string _tuKhoaTimKiem = string.Empty;
    [ObservableProperty] private string _lopDangChon = "Tất cả";
    [ObservableProperty] private SinhVien? _sinhVienDangChon;
    [ObservableProperty] private string _hocKyLoc = "Tất cả";
    [ObservableProperty] private string _monLoc = "Tất cả";
    [ObservableProperty] private TrangThaiMon _trangThaiLoc = TrangThaiMon.TatCa;
    [ObservableProperty] private string _tomTatHocTap = "Chọn một sinh viên để xem bảng điểm và GPA.";

    public ObservableCollection<string> DanhSachLop { get; } = ["Tất cả"];
    public ObservableCollection<string> DanhSachHocKyLoc { get; } = ["Tất cả"];
    public ObservableCollection<string> DanhSachMonLoc { get; } = ["Tất cả"];
    public ObservableCollection<SinhVien> DanhSachSinhVien { get; } = [];
    public ObservableCollection<DiemChiTietItem> BangDiemChiTiet { get; } = [];

    public IReadOnlyList<TrangThaiMon> DanhSachTrangThai { get; } =
        [TrangThaiMon.TatCa, TrangThaiMon.Dat, TrangThaiMon.Truot];

    public SinhVienViewModel(ISinhVienRepo svRepo) => _svRepo = svRepo;

    partial void OnTuKhoaTimKiemChanged(string value) => ApDungLocSinhVien();
    partial void OnLopDangChonChanged(string value) => ApDungLocSinhVien();
    partial void OnSinhVienDangChonChanged(SinhVien? value) => CapNhatBangDiemChiTiet();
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
            SinhVienDangChon = DanhSachSinhVien.FirstOrDefault(x => x.MaSV == selectedMaSv);

        if (SinhVienDangChon is null && DanhSachSinhVien.Count > 0)
            SinhVienDangChon = DanhSachSinhVien[0];
        else
            CapNhatBangDiemChiTiet();
    }

    public async Task ThemSinhVienMauAsync()
    {
        await _svRepo.AddAsync(new SinhVien
        {
            MaSV = "SV" + DateTime.Now.ToString("HHmmss"),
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
        var filtered = TraCuuService.LocSinhVien(_allSinhViens, TuKhoaTimKiem, LopDangChon);
        DanhSachSinhVien.Clear();
        foreach (var sv in filtered)
            DanhSachSinhVien.Add(sv);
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

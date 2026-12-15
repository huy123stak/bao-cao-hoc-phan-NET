using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Data;
using Core.IO;
using Core.Models;
using Core.Repos;
using Core.Services;

namespace UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISinhVienRepo _svRepo;
    private readonly IMonHocRepo _monRepo;
    private readonly IDiemRepo _diemRepo;
    private readonly ILichSuSuaDiemRepo _lichSuRepo;

    private List<SinhVien> _allSinhViens = [];
    private List<MonHoc> _allMonHocs = [];
    private List<Diem> _allDiems = [];
    private List<LichSuSuaDiem> _allLichSu = [];

    public SinhVienViewModel SinhVienTab { get; }

    [ObservableProperty] private string _maMonMoi = string.Empty;
    [ObservableProperty] private string _tenMonMoi = string.Empty;
    [ObservableProperty] private string _soTinChiMoi = "3";

    [ObservableProperty] private SinhVien? _sinhVienNhapDiem;
    [ObservableProperty] private MonHoc? _monHocNhapDiem;
    [ObservableProperty] private string _hocKyNhapDiem = "1";
    [ObservableProperty] private string _diemQuaTrinhNhap = string.Empty;
    [ObservableProperty] private string _diemThiNhap = string.Empty;
    [ObservableProperty] private string _lyDoSuaDiem = string.Empty;
    [ObservableProperty] private string _tuKhoaLichSu = string.Empty;

    public ObservableCollection<SinhVien> DanhSachSinhVienNguon { get; } = [];
    public ObservableCollection<MonHoc> DanhSachMonHocNguon { get; } = [];
    public ObservableCollection<LichSuSuaDiem> DanhSachLichSu { get; } = [];

    [ObservableProperty] private string _lopThongKe = "Tất cả";
    [ObservableProperty] private bool _chiHienCanhBao;
    [ObservableProperty] private string _nguongGpaCanhBao = "2.0";
    [ObservableProperty] private string _nguongTinChiNoCanhBao = "8";
    [ObservableProperty] private string _tomTatThongKe = string.Empty;

    public ObservableCollection<string> DanhSachLopThongKe { get; } = ["Tất cả"];
    public ObservableCollection<KetQuaHocTapSinhVien> DanhSachKetQua { get; } = [];
    public ObservableCollection<ThongKeMonHoc> DanhSachThongKeMon { get; } = [];

    public MainViewModel()
        : this(
            new SinhVienRepo(DbConfig.ConnectionString),
            new MonHocRepo(DbConfig.ConnectionString),
            new DiemRepo(DbConfig.ConnectionString),
            new LichSuSuaDiemRepo(DbConfig.ConnectionString))
    {
    }

    public MainViewModel(
        ISinhVienRepo svRepo,
        IMonHocRepo monRepo,
        IDiemRepo diemRepo,
        ILichSuSuaDiemRepo lichSuRepo)
    {
        _svRepo = svRepo;
        _monRepo = monRepo;
        _diemRepo = diemRepo;
        _lichSuRepo = lichSuRepo;
        SinhVienTab = new SinhVienViewModel(_svRepo);
    }

    partial void OnSinhVienNhapDiemChanged(SinhVien? value) => NapDiemHienTaiChoForm();
    partial void OnMonHocNhapDiemChanged(MonHoc? value) => NapDiemHienTaiChoForm();
    partial void OnHocKyNhapDiemChanged(string value) => NapDiemHienTaiChoForm();
    partial void OnTuKhoaLichSuChanged(string value) => ApDungLocLichSu();
    partial void OnLopThongKeChanged(string value) => CapNhatThongKe();
    partial void OnChiHienCanhBaoChanged(bool value) => CapNhatThongKe();
    partial void OnNguongGpaCanhBaoChanged(string value) => CapNhatThongKe();
    partial void OnNguongTinChiNoCanhBaoChanged(string value) => CapNhatThongKe();

    public async Task TaiLaiTatCaAsync()
    {
        _allSinhViens = await _svRepo.GetAllAsync();
        _allMonHocs = await _monRepo.GetAllAsync();
        _allDiems = await _diemRepo.GetAllAsync();
        _allLichSu = await _lichSuRepo.GetAllAsync();

        SinhVienTab.CapNhatNguonDuLieu(_allSinhViens, _allMonHocs, _allDiems);

        CapNhatDanhSachNhapDiem();
        ApDungLocLichSu();
        CapNhatDanhSachLopThongKe();
        CapNhatThongKe();
    }

    public async Task ThemMonHocAsync()
    {
        if (!int.TryParse(SoTinChiMoi?.Trim(), out var tinChi) || tinChi <= 0)
            throw new ArgumentException("Số tín chỉ phải là số nguyên dương.");

        await _monRepo.AddAsync(new MonHoc
        {
            MaMon = (MaMonMoi ?? string.Empty).Trim(),
            TenMon = (TenMonMoi ?? string.Empty).Trim(),
            SoTinChi = tinChi
        });

        MaMonMoi = string.Empty;
        TenMonMoi = string.Empty;
        SoTinChiMoi = "3";
        await TaiLaiTatCaAsync();
    }

    public async Task LuuDiemAsync()
    {
        if (SinhVienNhapDiem is null)
            throw new InvalidOperationException("Vui lòng chọn sinh viên.");
        if (MonHocNhapDiem is null)
            throw new InvalidOperationException("Vui lòng chọn môn học.");
        if (!int.TryParse(HocKyNhapDiem?.Trim(), out var hocKy) || hocKy <= 0)
            throw new ArgumentException("Học kỳ phải là số nguyên dương.");
        if (!TryParseDecimal(DiemQuaTrinhNhap, out var diemQt))
            throw new ArgumentException("Điểm quá trình không hợp lệ.");
        if (!TryParseDecimal(DiemThiNhap, out var diemThi))
            throw new ArgumentException("Điểm thi không hợp lệ.");

        await _diemRepo.UpsertWithAuditAsync(new Diem
        {
            MaSV = SinhVienNhapDiem.MaSV,
            MaMon = MonHocNhapDiem.MaMon,
            HocKy = hocKy,
            DiemQuaTrinh = diemQt,
            DiemThi = diemThi
        }, LyDoSuaDiem);

        LyDoSuaDiem = string.Empty;
        await TaiLaiTatCaAsync();
    }

    public void ExportTongHopCsv(string filePath) =>
        CsvExporter.ExportTongHopKetQuaCsv(filePath, DanhSachKetQua);

    private void CapNhatDanhSachNhapDiem()
    {
        var selectedSv = SinhVienNhapDiem?.MaSV;
        var selectedMon = MonHocNhapDiem?.MaMon;

        DanhSachSinhVienNguon.Clear();
        foreach (var sv in _allSinhViens)
            DanhSachSinhVienNguon.Add(sv);

        DanhSachMonHocNguon.Clear();
        foreach (var mon in _allMonHocs)
            DanhSachMonHocNguon.Add(mon);

        SinhVienNhapDiem = DanhSachSinhVienNguon.FirstOrDefault(x => x.MaSV == selectedSv)
            ?? DanhSachSinhVienNguon.FirstOrDefault();
        MonHocNhapDiem = DanhSachMonHocNguon.FirstOrDefault(x => x.MaMon == selectedMon)
            ?? DanhSachMonHocNguon.FirstOrDefault();
    }

    private void NapDiemHienTaiChoForm()
    {
        if (SinhVienNhapDiem is null || MonHocNhapDiem is null || !int.TryParse(HocKyNhapDiem?.Trim(), out var hk))
        {
            DiemQuaTrinhNhap = string.Empty;
            DiemThiNhap = string.Empty;
            return;
        }

        var existing = _allDiems.FirstOrDefault(d =>
            d.MaSV == SinhVienNhapDiem.MaSV &&
            d.MaMon == MonHocNhapDiem.MaMon &&
            d.HocKy == hk);

        if (existing is null)
        {
            DiemQuaTrinhNhap = string.Empty;
            DiemThiNhap = string.Empty;
            return;
        }

        DiemQuaTrinhNhap = existing.DiemQuaTrinh.ToString("0.##", CultureInfo.InvariantCulture);
        DiemThiNhap = existing.DiemThi.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void ApDungLocLichSu()
    {
        var key = (TuKhoaLichSu ?? string.Empty).Trim();
        DanhSachLichSu.Clear();
        foreach (var item in _allLichSu)
        {
            if (key.Length == 0 ||
                item.MaSV.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                item.MaMon.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                item.LyDo.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                DanhSachLichSu.Add(item);
            }
        }
    }

    private void CapNhatDanhSachLopThongKe()
    {
        var current = LopThongKe;
        DanhSachLopThongKe.Clear();
        DanhSachLopThongKe.Add("Tất cả");
        foreach (var lop in _allSinhViens
                     .Select(x => x.Lop.Trim())
                     .Where(x => x.Length > 0)
                     .Distinct(StringComparer.OrdinalIgnoreCase)
                     .OrderBy(x => x))
        {
            DanhSachLopThongKe.Add(lop);
        }
        LopThongKe = DanhSachLopThongKe.Contains(current) ? current : "Tất cả";
    }

    private void CapNhatThongKe()
    {
        var nguongGpa = TryParseDecimal(NguongGpaCanhBao, out var g) && g is >= 0m and <= 4m ? g : 2.0m;
        var nguongTinChi = int.TryParse(NguongTinChiNoCanhBao?.Trim(), out var tc) && tc >= 0 ? tc : 8;

        var monMap = _allMonHocs.ToDictionary(m => m.MaMon, StringComparer.OrdinalIgnoreCase);
        var dsSvLoc = TraCuuService.LocSinhVien(_allSinhViens, tuKhoa: null, LopThongKe);

        var ketQuas = new List<KetQuaHocTapSinhVien>();
        foreach (var sv in dsSvLoc)
        {
            var diemCuaSv = _allDiems
                .Where(d => string.Equals(d.MaSV, sv.MaSV, StringComparison.OrdinalIgnoreCase))
                .Where(d => monMap.ContainsKey(d.MaMon))
                .Select(d => (d, monMap[d.MaMon]));

            var kq = HocLucService.TinhKetQuaSinhVien(sv, diemCuaSv, nguongGpa, nguongTinChi);
            if (!ChiHienCanhBao || kq.CanhBaoHocVu)
                ketQuas.Add(kq);
        }

        DanhSachKetQua.Clear();
        foreach (var kq in ketQuas)
            DanhSachKetQua.Add(kq);

        var diemTheoLop = _allDiems
            .Where(d => dsSvLoc.Any(sv => string.Equals(sv.MaSV, d.MaSV, StringComparison.OrdinalIgnoreCase)));
        var thongKeMons = HocLucService.ThongKeTheoMon(_allMonHocs, diemTheoLop);

        DanhSachThongKeMon.Clear();
        foreach (var tk in thongKeMons)
            DanhSachThongKeMon.Add(tk);

        var soCanhBao = ketQuas.Count(x => x.CanhBaoHocVu);
        TomTatThongKe = $"Tổng SV hiển thị: {ketQuas.Count} | Diện cảnh báo học vụ: {soCanhBao}";
    }

    private static bool TryParseDecimal(string? text, out decimal value)
    {
        var normalized = (text ?? string.Empty).Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}

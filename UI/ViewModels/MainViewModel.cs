using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Data;
using Core.IO;
using Core.Models;
using Core.Repos;
using Core.Services;

namespace UI.ViewModels;

public sealed record SinhVienGoiY(string MaSV, string HoTen, string Lop);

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

    [ObservableProperty] private MonHoc? _monHocDangChon;

    [ObservableProperty] private SinhVien? _sinhVienNhapDiem;
    [ObservableProperty] private MonHoc? _monHocNhapDiem;
    [ObservableProperty] private string _hocKyNhapDiem = "1";
    [ObservableProperty] private string _diemQuaTrinhNhap = string.Empty;
    [ObservableProperty] private string _diemThiNhap = string.Empty;
    [ObservableProperty] private string _lyDoSuaDiem = string.Empty;
    [ObservableProperty] private string _tuKhoaSinhVienNhapDiem = string.Empty;
    [ObservableProperty] private string _tuKhoaLichSu = string.Empty;
    private bool _dangCapNhatSinhVienNhapDiem;

    public ObservableCollection<SinhVienGoiY> GoiYSinhVienNhapDiem { get; } = [];
    public bool HienThiGoiYSinhVienNhapDiem =>
        SinhVienNhapDiem is null && !string.IsNullOrWhiteSpace(TuKhoaSinhVienNhapDiem) && GoiYSinhVienNhapDiem.Count > 0;

    public ObservableCollection<SinhVien> DanhSachSinhVienNguon { get; } = [];
    public ObservableCollection<MonHoc> DanhSachMonHocNguon { get; } = [];
    public ObservableCollection<MonHoc> DanhSachMonHoc { get; } = [];
    public ObservableCollection<LichSuSuaDiem> DanhSachLichSu { get; } = [];

    [ObservableProperty] private string _lopThongKe = "Tất cả";
    [ObservableProperty] private bool _chiHienCanhBao;
    [ObservableProperty] private string _nguongGpaCanhBao = "2.0";
    [ObservableProperty] private string _nguongTinChiNoCanhBao = "8";
    [ObservableProperty] private string _loiNguongThongKe = string.Empty;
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

    partial void OnSinhVienNhapDiemChanged(SinhVien? value)
    {
        NapDiemHienTaiChoForm();
        OnPropertyChanged(nameof(HienThiGoiYSinhVienNhapDiem));
    }
    partial void OnMonHocNhapDiemChanged(MonHoc? value) => NapDiemHienTaiChoForm();
    partial void OnHocKyNhapDiemChanged(string value) => NapDiemHienTaiChoForm();
    partial void OnTuKhoaSinhVienNhapDiemChanged(string value)
    {
        if (!_dangCapNhatSinhVienNhapDiem && SinhVienNhapDiem is not null &&
            !string.Equals(value, DinhDangSinhVien(SinhVienNhapDiem), StringComparison.OrdinalIgnoreCase))
        {
            SinhVienNhapDiem = null;
        }

        CapNhatGoiYSinhVienNhapDiem();
    }
    partial void OnTuKhoaLichSuChanged(string value) => ApDungLocLichSu();
    partial void OnLopThongKeChanged(string value) => CapNhatThongKe();
    partial void OnChiHienCanhBaoChanged(bool value) => CapNhatThongKe();
    partial void OnNguongGpaCanhBaoChanged(string value) => CapNhatThongKe();
    partial void OnNguongTinChiNoCanhBaoChanged(string value) => CapNhatThongKe();

    public async Task TaiLaiTatCaAsync()
    {
        var selectedMaMon = MonHocDangChon?.MaMon;
        _allSinhViens = await _svRepo.GetAllAsync();
        _allMonHocs = await _monRepo.GetAllAsync();
        _allDiems = await _diemRepo.GetAllAsync();
        _allLichSu = await _lichSuRepo.GetAllAsync();

        DanhSachMonHoc.Clear();
        foreach (var mon in _allMonHocs)
            DanhSachMonHoc.Add(mon);
        MonHocDangChon = DanhSachMonHoc.FirstOrDefault(x => x.MaMon == selectedMaMon)
            ?? DanhSachMonHoc.FirstOrDefault();

        SinhVienTab.CapNhatNguonDuLieu(_allSinhViens, _allMonHocs, _allDiems);

        CapNhatDanhSachNhapDiem();
        ApDungLocLichSu();
        CapNhatDanhSachLopThongKe();
        CapNhatThongKe();
    }

    public async Task ThemSinhVienAsync(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        sinhVien.MaSV = sinhVien.MaSV.Trim();
        sinhVien.HoTen = sinhVien.HoTen.Trim();
        sinhVien.Lop = sinhVien.Lop.Trim();

        if (sinhVien.MaSV.Length == 0)
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(sinhVien));
        if (sinhVien.MaSV.Length > 20)
            throw new ArgumentException("Mã sinh viên không được vượt quá 20 ký tự.", nameof(sinhVien));
        if (sinhVien.HoTen.Length == 0)
            throw new ArgumentException("Họ tên không được để trống.", nameof(sinhVien));
        if (sinhVien.HoTen.Length > 100)
            throw new ArgumentException("Họ tên không được vượt quá 100 ký tự.", nameof(sinhVien));
        if (sinhVien.Lop.Length == 0)
            throw new ArgumentException("Lớp không được để trống.", nameof(sinhVien));
        if (sinhVien.Lop.Length > 20)
            throw new ArgumentException("Tên lớp không được vượt quá 20 ký tự.", nameof(sinhVien));

        await _svRepo.AddAsync(sinhVien);
        await TaiLaiTatCaAsync();
    }

    public async Task CapNhatSinhVienAsync(SinhVien sinhVien)
    {
        ValidateSinhVien(sinhVien);
        await _svRepo.UpdateAsync(sinhVien);
        await TaiLaiTatCaAsync();
    }

    public async Task XoaSinhVienAsync(string maSV)
    {
        if (string.IsNullOrWhiteSpace(maSV))
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(maSV));

        await _svRepo.DeleteAsync(maSV.Trim());
        await TaiLaiTatCaAsync();
    }

    private static void ValidateSinhVien(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);
        sinhVien.MaSV = sinhVien.MaSV.Trim();
        sinhVien.HoTen = sinhVien.HoTen.Trim();
        sinhVien.Lop = sinhVien.Lop.Trim();

        if (sinhVien.MaSV.Length == 0 || sinhVien.MaSV.Length > 20)
            throw new ArgumentException("Mã sinh viên phải có từ 1 đến 20 ký tự.", nameof(sinhVien));
        if (sinhVien.HoTen.Length == 0 || sinhVien.HoTen.Length > 100)
            throw new ArgumentException("Họ tên phải có từ 1 đến 100 ký tự.", nameof(sinhVien));
        if (sinhVien.Lop.Length == 0 || sinhVien.Lop.Length > 20)
            throw new ArgumentException("Lớp phải có từ 1 đến 20 ký tự.", nameof(sinhVien));
    }

    public async Task<(int SinhVienAdded, int MonHocAdded, int DiemAdded)> ThemDuLieuMauAsync()
    {
        var sinhVienMau = new[]
        {
            new SinhVien { MaSV = "DEMO001", HoTen = "Nguyễn Minh Anh", Lop = "CNTT01", NgaySinh = new DateTime(2004, 3, 12) },
            new SinhVien { MaSV = "DEMO002", HoTen = "Trần Quốc Bảo", Lop = "CNTT01", NgaySinh = new DateTime(2004, 7, 24) },
            new SinhVien { MaSV = "DEMO003", HoTen = "Lê Ngọc Chi", Lop = "CNTT01", NgaySinh = new DateTime(2005, 1, 8) },
            new SinhVien { MaSV = "DEMO004", HoTen = "Phạm Hoàng Duy", Lop = "CNTT02", NgaySinh = new DateTime(2004, 11, 3) },
            new SinhVien { MaSV = "DEMO005", HoTen = "Võ Khánh Hà", Lop = "CNTT02", NgaySinh = new DateTime(2005, 5, 17) },
            new SinhVien { MaSV = "DEMO006", HoTen = "Đặng Gia Huy", Lop = "CNTT02", NgaySinh = new DateTime(2004, 9, 29) },
            new SinhVien { MaSV = "DEMO007", HoTen = "Bùi Thảo Linh", Lop = "KTPM01", NgaySinh = new DateTime(2005, 2, 14) },
            new SinhVien { MaSV = "DEMO008", HoTen = "Đỗ Thành Nam", Lop = "KTPM01", NgaySinh = new DateTime(2004, 6, 6) },
            new SinhVien { MaSV = "DEMO009", HoTen = "Hồ Phương Oanh", Lop = "KTPM01", NgaySinh = new DateTime(2005, 8, 21) },
            new SinhVien { MaSV = "DEMO010", HoTen = "Ngô Tuấn Phong", Lop = "QTKD01", NgaySinh = new DateTime(2004, 4, 2) },
            new SinhVien { MaSV = "DEMO011", HoTen = "Dương Mỹ Quyên", Lop = "QTKD01", NgaySinh = new DateTime(2005, 10, 11) },
            new SinhVien { MaSV = "DEMO012", HoTen = "Vũ Anh Thư", Lop = "QTKD01", NgaySinh = new DateTime(2004, 12, 19) }
        };

        var monHocMau = new[]
        {
            new MonHoc { MaMon = "MH_MAU_01", TenMon = "Lập trình C#", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_02", TenMon = "Cơ sở dữ liệu", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_03", TenMon = "Mạng máy tính", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_04", TenMon = "Toán rời rạc", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_05", TenMon = "Phân tích thiết kế hệ thống", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_06", TenMon = "Lập trình hướng đối tượng", SoTinChi = 4 },
            new MonHoc { MaMon = "MH_MAU_07", TenMon = "Hệ điều hành", SoTinChi = 3 },
            new MonHoc { MaMon = "MH_MAU_08", TenMon = "Tiếng Anh chuyên ngành", SoTinChi = 2 }
        };

        var diemMau = new (decimal DiemQt, decimal DiemThi)[][]
        {
            [(9.0m, 9.5m), (8.5m, 9.0m), (8.0m, 8.5m), (9.0m, 9.0m), (8.5m, 9.0m), (9.5m, 9.0m), (8.0m, 8.5m), (9.0m, 9.5m)],
            [(7.5m, 8.0m), (8.0m, 7.5m), (7.0m, 7.5m), (6.5m, 7.0m), (8.0m, 7.5m), (7.5m, 8.0m), (7.0m, 6.5m), (8.0m, 8.5m)],
            [(6.0m, 5.5m), (7.0m, 6.0m), (5.5m, 4.5m), (6.5m, 5.0m), (7.0m, 6.5m), (6.0m, 5.0m), (5.5m, 4.0m), (7.0m, 6.0m)],
            [(8.0m, 4.0m), (5.0m, 3.5m), (7.0m, 5.0m), (6.0m, 4.0m), (8.5m, 7.5m), (6.5m, 5.5m), (7.0m, 6.0m), (8.0m, 7.0m)],
            [(4.0m, 2.5m), (5.0m, 3.0m), (4.5m, 2.0m), (5.5m, 3.5m), (4.0m, 2.5m), (6.0m, 4.0m), (5.0m, 3.0m), (6.0m, 4.0m)],
            [(9.0m, 8.5m), (8.5m, 8.0m), (9.5m, 9.0m), (8.0m, 8.5m), (9.0m, 9.5m), (8.5m, 9.0m), (9.0m, 8.5m), (8.5m, 9.0m)],
            [(7.0m, 6.5m), (6.5m, 7.0m), (8.0m, 7.5m), (7.5m, 6.0m), (6.0m, 5.5m), (7.0m, 6.5m), (8.0m, 7.0m), (7.5m, 8.0m)],
            [(5.0m, 4.0m), (6.0m, 5.0m), (7.0m, 6.0m), (5.5m, 4.5m), (6.5m, 5.5m), (7.0m, 6.5m), (5.0m, 4.0m), (6.0m, 5.0m)],
            [(8.0m, 7.0m), (7.5m, 8.0m), (6.0m, 5.0m), (8.5m, 8.0m), (7.0m, 6.5m), (8.0m, 7.5m), (6.5m, 5.5m), (7.5m, 7.0m)],
            [(6.0m, 7.0m), (5.5m, 6.0m), (7.0m, 8.0m), (6.5m, 7.5m), (5.0m, 6.0m), (7.5m, 8.5m), (6.0m, 7.0m), (8.0m, 8.5m)],
            [(3.5m, 2.0m), (4.0m, 3.0m), (5.0m, 3.5m), (4.5m, 2.5m), (5.0m, 4.0m), (4.0m, 2.0m), (5.5m, 4.0m), (6.0m, 4.5m)],
            [(8.5m, 9.0m), (9.0m, 8.5m), (8.0m, 9.5m), (9.5m, 9.0m), (8.5m, 8.0m), (9.0m, 9.5m), (8.0m, 8.5m), (9.0m, 9.0m)]
        };

        var danhSachSinhVien = await _svRepo.GetAllAsync();
        var maSinhVienHienCo = danhSachSinhVien.Select(x => x.MaSV).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var sinhVienAdded = 0;
        foreach (var sinhVien in sinhVienMau)
        {
            if (!maSinhVienHienCo.Add(sinhVien.MaSV))
                continue;

            await _svRepo.AddAsync(sinhVien);
            danhSachSinhVien.Add(sinhVien);
            sinhVienAdded++;
        }

        var danhSachMon = await _monRepo.GetAllAsync();
        var maMonHienCo = danhSachMon.Select(x => x.MaMon).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var monHocAdded = 0;
        foreach (var mon in monHocMau)
        {
            if (!maMonHienCo.Add(mon.MaMon))
                continue;

            await _monRepo.AddAsync(mon);
            danhSachMon.Add(mon);
            monHocAdded++;
        }

        var diemAdded = 0;
        for (var i = 0; i < sinhVienMau.Length; i++)
        {
            var diemHienCo = await _diemRepo.GetBySinhVienAsync(sinhVienMau[i].MaSV);
            var khoaDiemHienCo = diemHienCo
                .Select(x => $"{x.MaMon}|{x.HocKy}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            for (var j = 0; j < monHocMau.Length; j++)
            {
                var hocKy = j < 4 ? 1 : 2;
                if (!khoaDiemHienCo.Add($"{monHocMau[j].MaMon}|{hocKy}"))
                    continue;

                await _diemRepo.UpsertAsync(new Diem
                {
                    MaSV = sinhVienMau[i].MaSV,
                    MaMon = monHocMau[j].MaMon,
                    HocKy = hocKy,
                    DiemQuaTrinh = diemMau[i][j].DiemQt,
                    DiemThi = diemMau[i][j].DiemThi
                });
                diemAdded++;
            }
        }

        await TaiLaiTatCaAsync();
        return (sinhVienAdded, monHocAdded, diemAdded);
    }

    public async Task ThemMonHocAsync(MonHoc monHoc)
    {
        ValidateMonHoc(monHoc);
        await _monRepo.AddAsync(monHoc);
        await TaiLaiTatCaAsync();
    }

    public async Task CapNhatMonHocAsync(MonHoc monHoc)
    {
        ValidateMonHoc(monHoc);
        await _monRepo.UpdateAsync(monHoc);
        await TaiLaiTatCaAsync();
    }

    public async Task XoaMonHocAsync(string maMon)
    {
        if (string.IsNullOrWhiteSpace(maMon))
            throw new ArgumentException("Mã môn học không được để trống.", nameof(maMon));

        await _monRepo.DeleteAsync(maMon.Trim());
        await TaiLaiTatCaAsync();
    }

    private static void ValidateMonHoc(MonHoc monHoc)
    {
        ArgumentNullException.ThrowIfNull(monHoc);
        monHoc.MaMon = monHoc.MaMon.Trim();
        monHoc.TenMon = monHoc.TenMon.Trim();

        if (monHoc.MaMon.Length == 0 || monHoc.MaMon.Length > 20)
            throw new ArgumentException("Mã môn phải có từ 1 đến 20 ký tự.", nameof(monHoc));
        if (monHoc.TenMon.Length == 0 || monHoc.TenMon.Length > 100)
            throw new ArgumentException("Tên môn phải có từ 1 đến 100 ký tự.", nameof(monHoc));
        if (monHoc.SoTinChi <= 0)
            throw new ArgumentOutOfRangeException(nameof(monHoc), "Số tín chỉ phải lớn hơn 0.");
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
        _dangCapNhatSinhVienNhapDiem = true;
        TuKhoaSinhVienNhapDiem = SinhVienNhapDiem is null ? string.Empty : DinhDangSinhVien(SinhVienNhapDiem);
        _dangCapNhatSinhVienNhapDiem = false;
        CapNhatGoiYSinhVienNhapDiem();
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

    public void ChonSinhVienNhapDiem(SinhVienGoiY goiY)
    {
        ArgumentNullException.ThrowIfNull(goiY);
        var sinhVien = DanhSachSinhVienNguon.FirstOrDefault(x =>
            string.Equals(x.MaSV, goiY.MaSV, StringComparison.OrdinalIgnoreCase));
        if (sinhVien is null)
            return;

        _dangCapNhatSinhVienNhapDiem = true;
        SinhVienNhapDiem = sinhVien;
        TuKhoaSinhVienNhapDiem = DinhDangSinhVien(sinhVien);
        _dangCapNhatSinhVienNhapDiem = false;
        GoiYSinhVienNhapDiem.Clear();
        OnPropertyChanged(nameof(HienThiGoiYSinhVienNhapDiem));
    }

    private void CapNhatGoiYSinhVienNhapDiem()
    {
        var key = (TuKhoaSinhVienNhapDiem ?? string.Empty).Trim();
        GoiYSinhVienNhapDiem.Clear();
        if (key.Length > 0 && SinhVienNhapDiem is null)
        {
            foreach (var sinhVien in _allSinhViens
                         .Where(x => x.MaSV.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                                     x.HoTen.Contains(key, StringComparison.OrdinalIgnoreCase))
                         .OrderBy(x => x.MaSV, StringComparer.OrdinalIgnoreCase)
                         .Take(10))
            {
                GoiYSinhVienNhapDiem.Add(new SinhVienGoiY(sinhVien.MaSV, sinhVien.HoTen, sinhVien.Lop));
            }
        }

        OnPropertyChanged(nameof(HienThiGoiYSinhVienNhapDiem));
    }

    private static string DinhDangSinhVien(SinhVien sinhVien) => $"{sinhVien.MaSV} - {sinhVien.HoTen}";

    private void ApDungLocLichSu()
    {
        var key = (TuKhoaLichSu ?? string.Empty).Trim();
        DanhSachLichSu.Clear();
        foreach (var item in _allLichSu)
        {
            if (key.Length == 0 ||
                item.MaSV.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                item.MaMon.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                item.NguoiSua.Contains(key, StringComparison.OrdinalIgnoreCase) ||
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
        if (!TryParseDecimal(NguongGpaCanhBao, out var nguongGpa) || nguongGpa is < 0m or > 4m)
        {
            LoiNguongThongKe = "Ngưỡng GPA phải là số từ 0 đến 4. Chưa cập nhật thống kê.";
            XoaThongKeHienTai();
            return;
        }

        if (!int.TryParse(NguongTinChiNoCanhBao?.Trim(), out var nguongTinChi) || nguongTinChi < 0)
        {
            LoiNguongThongKe = "Ngưỡng tín chỉ nợ phải là số nguyên không âm. Chưa cập nhật thống kê.";
            XoaThongKeHienTai();
            return;
        }

        LoiNguongThongKe = string.Empty;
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

    private void XoaThongKeHienTai()
    {
        DanhSachKetQua.Clear();
        DanhSachThongKeMon.Clear();
        TomTatThongKe = "Thống kê chưa được cập nhật do ngưỡng không hợp lệ.";
    }

    private static bool TryParseDecimal(string? text, out decimal value)
    {
        var normalized = (text ?? string.Empty).Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}

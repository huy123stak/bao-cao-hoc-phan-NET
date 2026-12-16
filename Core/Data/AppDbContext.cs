using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<MonHoc> MonHocs => Set<MonHoc>();
    public DbSet<Diem> Diems => Set<Diem>();
    public DbSet<LichSuSuaDiem> LichSuSuaDiems => Set<LichSuSuaDiem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<SinhVien>(e =>
        {
            e.ToTable("SinhVien");
            e.HasKey(x => x.MaSV);
            e.Property(x => x.MaSV).HasMaxLength(20);
            e.Property(x => x.HoTen).HasColumnName("ho_ten").HasMaxLength(100).IsRequired();
            e.Property(x => x.NgaySinh).HasColumnName("ngay_sinh");
            e.Property(x => x.Lop).HasMaxLength(20);
        });

        mb.Entity<MonHoc>(e =>
        {
            e.ToTable("MonHoc");
            e.HasKey(x => x.MaMon);
            e.Property(x => x.MaMon).HasMaxLength(20);
            e.Property(x => x.TenMon).HasColumnName("ten_mon").HasMaxLength(100).IsRequired();
            e.Property(x => x.SoTinChi).HasColumnName("so_tin_chi");
            e.ToTable(t => t.HasCheckConstraint("CK_MonHoc_TinChi", "so_tin_chi > 0"));
        });

        mb.Entity<Diem>(e =>
        {
            e.ToTable("Diem");
            e.HasKey(x => new { x.MaSV, x.MaMon, x.HocKy });
            e.Property(x => x.MaSV).HasMaxLength(20);
            e.Property(x => x.MaMon).HasMaxLength(20);
            e.Property(x => x.HocKy).HasColumnName("hoc_ky");
            e.Property(x => x.DiemQuaTrinh).HasColumnName("diem_qua_trinh").HasPrecision(4, 2);
            e.Property(x => x.DiemThi).HasColumnName("diem_thi").HasPrecision(4, 2);
            e.Ignore(x => x.DiemTongKet);
            e.Ignore(x => x.DiemChu);

            e.HasOne<SinhVien>().WithMany()
             .HasForeignKey(x => x.MaSV).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<MonHoc>().WithMany()
             .HasForeignKey(x => x.MaMon).OnDelete(DeleteBehavior.Cascade);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Diem_QT", "diem_qua_trinh BETWEEN 0 AND 10");
                t.HasCheckConstraint("CK_Diem_Thi", "diem_thi BETWEEN 0 AND 10");
            });
        });

        mb.Entity<LichSuSuaDiem>(e =>
        {
            e.ToTable("LichSuSuaDiem");
            e.HasKey(x => x.Id);
            e.Property(x => x.MaSV).HasMaxLength(20).IsRequired();
            e.Property(x => x.MaMon).HasMaxLength(20).IsRequired();
            e.Property(x => x.HocKy).HasColumnName("hoc_ky");
            e.Property(x => x.DiemQuaTrinhCu).HasColumnName("diem_qua_trinh_cu").HasPrecision(4, 2);
            e.Property(x => x.DiemThiCu).HasColumnName("diem_thi_cu").HasPrecision(4, 2);
            e.Property(x => x.DiemQuaTrinhMoi).HasColumnName("diem_qua_trinh_moi").HasPrecision(4, 2);
            e.Property(x => x.DiemThiMoi).HasColumnName("diem_thi_moi").HasPrecision(4, 2);
            e.Property(x => x.ThoiGianSua).HasColumnName("thoi_gian_sua");
            e.Property(x => x.NguoiSua).HasColumnName("nguoi_sua").HasMaxLength(256).IsRequired();
            e.Property(x => x.LyDo).HasColumnName("ly_do").HasMaxLength(250).IsRequired();
            e.HasIndex(x => new { x.MaSV, x.MaMon, x.HocKy });
        });
    }
}

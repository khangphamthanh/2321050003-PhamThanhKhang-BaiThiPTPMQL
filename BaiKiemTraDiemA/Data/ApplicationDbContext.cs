using BaiKiemTraDiemA.Models;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTraDiemA.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Student> SinhViens => Set<Student>();
    public DbSet<Certificate> ChungChis => Set<Certificate>();
    public DbSet<ScoreConversion> BangQuyDois => Set<ScoreConversion>();
    public DbSet<OutputStandard> ChuanDauRas => Set<OutputStandard>();
    public DbSet<UserAccount> TaiKhoans => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().ToTable("SinhVien");
        modelBuilder.Entity<Certificate>().ToTable("ChungChi");
        modelBuilder.Entity<ScoreConversion>().ToTable("BangQuyDoi")
            .HasKey(x => new { x.LoaiChungChi, x.DiemTu });
        modelBuilder.Entity<OutputStandard>().ToTable("ChuanDauRa")
            .HasKey(x => new { x.Nganh, x.KhoaHoc });
        modelBuilder.Entity<UserAccount>().ToTable("TaiKhoan")
            .HasIndex(x => x.Username).IsUnique();

        modelBuilder.Entity<Certificate>()
            .HasOne(x => x.SinhVien)
            .WithMany()
            .HasForeignKey(x => x.MaSV)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

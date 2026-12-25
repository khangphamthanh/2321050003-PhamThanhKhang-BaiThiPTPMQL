using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class Certificate
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string MaSV { get; set; } = "";

    [Required, StringLength(30)]
    public string LoaiChungChi { get; set; } = "";

    [Range(0, 990)]
    public decimal Diem { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayCap { get; set; }

    [StringLength(255)]
    public string? FileMinhChung { get; set; }

    [Required, StringLength(20)]
    public string TrangThai { get; set; } = CertificateStatuses.ChoDuyet;

    [StringLength(100)]
    public string? NguoiXuLy { get; set; }

    public DateTime? ThoiGianXuLy { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [StringLength(20)]
    public string? KetQua { get; set; }

    public Student? SinhVien { get; set; }
}

public static class CertificateStatuses
{
    public const string ChoDuyet = "ChoDuyet";
    public const string DaDuyet = "DaDuyet";
    public const string TuChoi = "TuChoi";

    public static readonly string[] All = [ChoDuyet, DaDuyet, TuChoi];
}

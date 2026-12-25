using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class CertificateReviewViewModel
{
    public int Id { get; set; }

    [Required]
    public string TrangThai { get; set; } = CertificateStatuses.DaDuyet;

    public string? KetQua { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

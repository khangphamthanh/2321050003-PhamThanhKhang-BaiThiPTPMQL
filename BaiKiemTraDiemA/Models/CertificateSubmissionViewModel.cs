using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class CertificateSubmissionViewModel
{
    [Required]
    public string LoaiChungChi { get; set; } = "";

    [Range(0, 990)]
    public decimal Diem { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime NgayCap { get; set; } = DateTime.Today;

    [Required]
    public IFormFile? FileMinhChung { get; set; }
}

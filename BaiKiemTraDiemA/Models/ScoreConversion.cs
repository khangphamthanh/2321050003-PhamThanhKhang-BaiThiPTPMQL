using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class ScoreConversion
{
    [StringLength(30)]
    public string LoaiChungChi { get; set; } = "";

    public decimal DiemTu { get; set; }

    public decimal DiemDen { get; set; }

    [Required, StringLength(10)]
    public string BacNangLuc { get; set; } = "";
}

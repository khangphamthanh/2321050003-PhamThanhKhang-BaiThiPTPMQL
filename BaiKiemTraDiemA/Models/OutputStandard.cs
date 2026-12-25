using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class OutputStandard
{
    [StringLength(120)]
    public string Nganh { get; set; } = "";

    [StringLength(20)]
    public string KhoaHoc { get; set; } = "";

    [Required, StringLength(10)]
    public string BacYeuCau { get; set; } = "";
}

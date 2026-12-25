using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class Student
{
    [Key, StringLength(20)]
    public string MaSV { get; set; } = "";

    [Required, StringLength(120)]
    public string HoTen { get; set; } = "";

    [Required, StringLength(80)]
    public string Lop { get; set; } = "";

    [Required, StringLength(100)]
    public string Khoa { get; set; } = "";

    [Required, StringLength(20)]
    public string KhoaHoc { get; set; } = "";

    [Required, StringLength(120)]
    public string Nganh { get; set; } = "";

    [Required, StringLength(80)]
    public string HeDaoTao { get; set; } = "";
}

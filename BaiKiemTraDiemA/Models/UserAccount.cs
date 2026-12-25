using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class UserAccount
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Username { get; set; } = "";

    [Required, StringLength(120)]
    public string DisplayName { get; set; } = "";

    [Required, StringLength(30)]
    public string Role { get; set; } = "";

    [Required, StringLength(500)]
    public string PasswordHash { get; set; } = "";
}

public static class UserRoles
{
    public const string SinhVien = "SinhVien";
    public const string CanBo = "CanBo";
    public const string GiangVien = "GiangVien";
    public const string QuanTri = "QuanTri";

    public static readonly string[] All = [SinhVien, CanBo, GiangVien, QuanTri];
}

using System.ComponentModel.DataAnnotations;

namespace BaiKiemTraDiemA.Models;

public class LoginViewModel
{
    [Required, StringLength(60)]
    public string Username { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

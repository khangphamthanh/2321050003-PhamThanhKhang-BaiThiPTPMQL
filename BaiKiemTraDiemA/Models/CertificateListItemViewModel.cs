namespace BaiKiemTraDiemA.Models;

public class CertificateListItemViewModel
{
    public Certificate Certificate { get; set; } = new();
    public bool ConHan { get; set; }
    public string? BacNangLuc { get; set; }
    public string? BacYeuCau { get; set; }
}

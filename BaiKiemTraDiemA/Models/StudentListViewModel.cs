namespace BaiKiemTraDiemA.Models;

public class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; set; } = [];
    public string? Search { get; set; }
    public string? Khoa { get; set; }
    public string? KhoaHoc { get; set; }
    public string? Nganh { get; set; }
    public IReadOnlyList<string> Khoas { get; set; } = [];
    public IReadOnlyList<string> KhoaHocs { get; set; } = [];
    public IReadOnlyList<string> Nganhs { get; set; } = [];
}

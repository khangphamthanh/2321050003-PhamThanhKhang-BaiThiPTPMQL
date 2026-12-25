namespace BaiKiemTraDiemA.Models;

public class AdminViewModel
{
    public IReadOnlyList<UserAccount> Accounts { get; set; } = [];
    public IReadOnlyList<ScoreConversion> Conversions { get; set; } = [];
    public IReadOnlyList<OutputStandard> Standards { get; set; } = [];
    public IReadOnlyList<string> Majors { get; set; } = [];
}

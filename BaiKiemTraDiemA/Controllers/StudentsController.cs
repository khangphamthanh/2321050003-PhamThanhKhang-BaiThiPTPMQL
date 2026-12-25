using BaiKiemTraDiemA.Data;
using BaiKiemTraDiemA.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BaiKiemTraDiemA.Controllers;

[Authorize]
public class StudentsController(ApplicationDbContext db, ILogger<StudentsController> logger) : Controller
{
    [Authorize(Roles = UserRoles.CanBo + "," + UserRoles.GiangVien + "," + UserRoles.QuanTri)]
    public async Task<IActionResult> Index(string? search, string? khoa, string? khoaHoc, string? nganh)
    {
        var query = db.SinhViens.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.MaSV.Contains(term) || x.HoTen.Contains(term) || x.Lop.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(khoa)) query = query.Where(x => x.Khoa == khoa);
        if (!string.IsNullOrWhiteSpace(khoaHoc)) query = query.Where(x => x.KhoaHoc == khoaHoc);
        if (!string.IsNullOrWhiteSpace(nganh)) query = query.Where(x => x.Nganh == nganh);

        var model = new StudentListViewModel
        {
            Students = await query.OrderBy(x => x.MaSV).ToListAsync(),
            Search = search,
            Khoa = khoa,
            KhoaHoc = khoaHoc,
            Nganh = nganh,
            Khoas = await db.SinhViens.Select(x => x.Khoa).Distinct().OrderBy(x => x).ToListAsync(),
            KhoaHocs = await db.SinhViens.Select(x => x.KhoaHoc).Distinct().OrderBy(x => x).ToListAsync(),
            Nganhs = await db.SinhViens.Select(x => x.Nganh).Distinct().OrderBy(x => x).ToListAsync()
        };
        return View(model);
    }

    [Authorize(Roles = UserRoles.SinhVien)]
    public async Task<IActionResult> MyProfile()
    {
        var student = await db.SinhViens.AsNoTracking().SingleOrDefaultAsync(x => x.MaSV == User.Identity!.Name);
        return student is null ? NotFound("Tài khoản chưa được liên kết với hồ sơ sinh viên.") : View(student);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.CanBo + "," + UserRoles.QuanTri)]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_500_000)]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        if (file is null || file.Length == 0 || !Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Chọn một tệp Excel .xlsx hợp lệ để import.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheets.FirstOrDefault();
            if (sheet is null || sheet.LastRowUsed()?.RowNumber() is not int lastRow || lastRow < 2)
            {
                TempData["Error"] = "File Excel không có dữ liệu. Dòng đầu tiên phải chứa tiêu đề cột.";
                return RedirectToAction(nameof(Index));
            }

            var headers = sheet.Row(1).CellsUsed()
                .ToDictionary(x => x.GetString().Trim(), x => x.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);
            var required = new[] { "MaSV", "HoTen", "Lop", "Khoa", "KhoaHoc", "Nganh", "HeDaoTao" };
            if (required.Any(x => !headers.ContainsKey(x)))
            {
                TempData["Error"] = "Thiếu tiêu đề bắt buộc: MaSV, HoTen, Lop, Khoa, KhoaHoc, Nganh, HeDaoTao.";
                return RedirectToAction(nameof(Index));
            }

            var imported = new List<Student>();
            for (var rowNumber = 2; rowNumber <= lastRow; rowNumber++)
            {
                var row = sheet.Row(rowNumber);
                var id = row.Cell(headers["MaSV"]).GetString().Trim();
                if (string.IsNullOrWhiteSpace(id)) continue;
                imported.Add(new Student
                {
                    MaSV = id,
                    HoTen = row.Cell(headers["HoTen"]).GetString().Trim(),
                    Lop = row.Cell(headers["Lop"]).GetString().Trim(),
                    Khoa = row.Cell(headers["Khoa"]).GetString().Trim(),
                    KhoaHoc = row.Cell(headers["KhoaHoc"]).GetString().Trim(),
                    Nganh = row.Cell(headers["Nganh"]).GetString().Trim(),
                    HeDaoTao = row.Cell(headers["HeDaoTao"]).GetString().Trim()
                });
            }

            if (imported.Any(x => string.IsNullOrWhiteSpace(x.HoTen) || string.IsNullOrWhiteSpace(x.Lop) ||
                                  string.IsNullOrWhiteSpace(x.Khoa) || string.IsNullOrWhiteSpace(x.KhoaHoc) ||
                                  string.IsNullOrWhiteSpace(x.Nganh) || string.IsNullOrWhiteSpace(x.HeDaoTao)))
            {
                TempData["Error"] = "Có dòng thiếu thông tin bắt buộc; không có dữ liệu nào được import.";
                return RedirectToAction(nameof(Index));
            }

            var duplicateIds = imported.GroupBy(x => x.MaSV).Where(x => x.Count() > 1).Select(x => x.Key).ToHashSet();
            var existingIds = await db.SinhViens.Where(x => imported.Select(s => s.MaSV).Contains(x.MaSV))
                .Select(x => x.MaSV).ToListAsync();
            if (duplicateIds.Count > 0 || existingIds.Count > 0)
            {
                TempData["Error"] = $"Mã sinh viên bị trùng trong file hoặc đã tồn tại: {string.Join(", ", duplicateIds.Concat(existingIds).Distinct())}.";
                return RedirectToAction(nameof(Index));
            }

            db.SinhViens.AddRange(imported);
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã import {imported.Count} sinh viên.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to import student workbook {FileName}", file.FileName);
            TempData["Error"] = "Không thể đọc hoặc lưu file Excel. Kiểm tra định dạng file, dữ liệu và thử lại.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.CanBo + "," + UserRoles.QuanTri)]
    public IActionResult Template()
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("SinhVien");
        var headers = new[] { "MaSV", "HoTen", "Lop", "Khoa", "KhoaHoc", "Nganh", "HeDaoTao" };
        for (var i = 0; i < headers.Length; i++) sheet.Cell(1, i + 1).Value = headers[i];
        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MauImportSinhVien.xlsx");
    }
}

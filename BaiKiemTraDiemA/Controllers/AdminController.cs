using BaiKiemTraDiemA.Data;
using BaiKiemTraDiemA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTraDiemA.Controllers;

[Authorize(Roles = UserRoles.QuanTri)]
public class AdminController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await BuildViewModelAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAccount(int? id, string username, string displayName, string role, string? password)
    {
        username = username.Trim();
        displayName = displayName.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(displayName) || !UserRoles.All.Contains(role))
        {
            TempData["Error"] = "Tên đăng nhập, họ tên hoặc vai trò không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }
        if (id is null && string.IsNullOrWhiteSpace(password))
        {
            TempData["Error"] = "Tài khoản mới cần có mật khẩu.";
            return RedirectToAction(nameof(Index));
        }
        if (!string.IsNullOrWhiteSpace(password) && password.Length < 8)
        {
            TempData["Error"] = "Mật khẩu phải có ít nhất 8 ký tự.";
            return RedirectToAction(nameof(Index));
        }

        var account = id is null ? null : await db.TaiKhoans.FindAsync(id.Value);
        if (id is not null && account is null) return NotFound();
        if (await db.TaiKhoans.AnyAsync(x => x.Username == username && x.Id != (id ?? 0)))
        {
            TempData["Error"] = "Tên đăng nhập đã tồn tại.";
            return RedirectToAction(nameof(Index));
        }

        if (account is null)
        {
            account = new UserAccount { Username = username };
            db.TaiKhoans.Add(account);
        }
        account.Username = username;
        account.DisplayName = displayName;
        account.Role = role;
        if (!string.IsNullOrWhiteSpace(password))
            account.PasswordHash = new PasswordHasher<UserAccount>().HashPassword(account, password);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã lưu tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        var account = await db.TaiKhoans.FindAsync(id);
        if (account is null) return NotFound();
        if (account.Username == User.Identity!.Name)
        {
            TempData["Error"] = "Không thể xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }
        db.TaiKhoans.Remove(account);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveConversion(string loaiChungChi, decimal diemTu, decimal diemDen, string bacNangLuc)
    {
        if (!new[] { "IELTS", "TOEIC", "VSTEP", "TOEFL" }.Contains(loaiChungChi) ||
            diemTu < 0 || diemDen < diemTu || !new[] { "B1", "B2" }.Contains(bacNangLuc))
        {
            TempData["Error"] = "Thông tin quy đổi không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }
        var overlaps = await db.BangQuyDois.AnyAsync(x => x.LoaiChungChi == loaiChungChi &&
            x.DiemTu <= diemDen && x.DiemDen >= diemTu);
        if (overlaps)
        {
            TempData["Error"] = "Khoảng điểm bị trùng với mức quy đổi hiện có của loại chứng chỉ.";
            return RedirectToAction(nameof(Index));
        }
        db.BangQuyDois.Add(new ScoreConversion
        {
            LoaiChungChi = loaiChungChi, DiemTu = diemTu, DiemDen = diemDen, BacNangLuc = bacNangLuc
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm mức quy đổi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConversion(string loaiChungChi, decimal diemTu)
    {
        var item = await db.BangQuyDois.FindAsync(loaiChungChi, diemTu);
        if (item is null) return NotFound();
        db.BangQuyDois.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa mức quy đổi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveStandard(string nganh, string khoaHoc, string bacYeuCau)
    {
        if (string.IsNullOrWhiteSpace(nganh) || string.IsNullOrWhiteSpace(khoaHoc) ||
            !new[] { "B1", "B2" }.Contains(bacYeuCau))
        {
            TempData["Error"] = "Thông tin chuẩn đầu ra không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }
        var item = await db.ChuanDauRas.FindAsync(nganh.Trim(), khoaHoc.Trim());
        if (item is null)
        {
            item = new OutputStandard { Nganh = nganh.Trim(), KhoaHoc = khoaHoc.Trim() };
            db.ChuanDauRas.Add(item);
        }
        item.BacYeuCau = bacYeuCau;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã lưu chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStandard(string nganh, string khoaHoc)
    {
        var item = await db.ChuanDauRas.FindAsync(nganh, khoaHoc);
        if (item is null) return NotFound();
        db.ChuanDauRas.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminViewModel> BuildViewModelAsync() => new()
    {
        Accounts = await db.TaiKhoans.AsNoTracking().OrderBy(x => x.Username).ToListAsync(),
        Conversions = await db.BangQuyDois.AsNoTracking().OrderBy(x => x.LoaiChungChi).ThenBy(x => x.DiemTu).ToListAsync(),
        Standards = await db.ChuanDauRas.AsNoTracking().OrderBy(x => x.Nganh).ThenBy(x => x.KhoaHoc).ToListAsync(),
        Majors = await db.SinhViens.Select(x => x.Nganh).Distinct().OrderBy(x => x).ToListAsync()
    };
}

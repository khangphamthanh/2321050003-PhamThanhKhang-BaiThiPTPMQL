using System.Diagnostics;
using BaiKiemTraDiemA.Data;
using BaiKiemTraDiemA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTraDiemA.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Auth");
        }

        ViewBag.StudentCount = await db.SinhViens.CountAsync();
        if (User.IsInRole(UserRoles.SinhVien))
        {
            ViewBag.PendingCount = await db.ChungChis.CountAsync(x =>
                x.MaSV == User.Identity!.Name && x.TrangThai == CertificateStatuses.ChoDuyet);
        }
        else if (!User.IsInRole(UserRoles.GiangVien))
        {
            ViewBag.CertificateCount = await db.ChungChis.CountAsync();
            ViewBag.PendingCount = await db.ChungChis.CountAsync(x => x.TrangThai == CertificateStatuses.ChoDuyet);
            ViewBag.RecentCertificates = await db.ChungChis.Include(x => x.SinhVien)
                .OrderByDescending(x => x.Id).Take(5).ToListAsync();
        }
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}


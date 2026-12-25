using BaiKiemTraDiemA.Data;
using BaiKiemTraDiemA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTraDiemA.Controllers;

[Authorize(Roles = UserRoles.SinhVien + "," + UserRoles.CanBo + "," + UserRoles.QuanTri)]
public class CertificatesController(ApplicationDbContext db, IWebHostEnvironment environment) : Controller
{
    private static readonly string[] AllowedTypes = ["IELTS", "TOEIC", "VSTEP", "TOEFL"];
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    public async Task<IActionResult> Index()
    {
        var query = db.ChungChis.AsNoTracking().Include(x => x.SinhVien).AsQueryable();
        if (User.IsInRole(UserRoles.SinhVien))
        {
            query = query.Where(x => x.MaSV == User.Identity!.Name);
        }

        var certificates = await query.OrderByDescending(x => x.Id).ToListAsync();
        var conversions = await db.BangQuyDois.AsNoTracking().ToListAsync();
        var standards = await db.ChuanDauRas.AsNoTracking().ToListAsync();
        var model = certificates.Select(certificate =>
        {
            var conversion = conversions.FirstOrDefault(x => x.LoaiChungChi == certificate.LoaiChungChi &&
                certificate.Diem >= x.DiemTu && certificate.Diem <= x.DiemDen);
            var standard = standards.FirstOrDefault(x => x.Nganh == certificate.SinhVien!.Nganh &&
                x.KhoaHoc == certificate.SinhVien.KhoaHoc);
            return new CertificateListItemViewModel
            {
                Certificate = certificate,
                ConHan = certificate.NgayCap.Date.AddMonths(60) >= DateTime.Today,
                BacNangLuc = conversion?.BacNangLuc,
                BacYeuCau = standard?.BacYeuCau
            };
        }).ToList();
        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.SinhVien)]
    public IActionResult Submit()
    {
        ViewBag.AllowedTypes = AllowedTypes;
        return View(new CertificateSubmissionViewModel());
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.SinhVien)]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_500_000)]
    public async Task<IActionResult> Submit(CertificateSubmissionViewModel model)
    {
        ViewBag.AllowedTypes = AllowedTypes;
        if (!AllowedTypes.Contains(model.LoaiChungChi))
        {
            ModelState.AddModelError(nameof(model.LoaiChungChi), "Loại chứng chỉ không được hỗ trợ.");
        }
        if (model.NgayCap.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.NgayCap), "Ngày cấp không được ở tương lai.");
        }
        else if (model.NgayCap.Date.AddMonths(60) < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.NgayCap), "Chứng chỉ đã hết hạn theo quy định 60 tháng.");
        }
        if (model.FileMinhChung is null || model.FileMinhChung.Length == 0)
        {
            ModelState.AddModelError(nameof(model.FileMinhChung), "Vui lòng đính kèm minh chứng.");
        }
        else
        {
            var extension = Path.GetExtension(model.FileMinhChung.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                ModelState.AddModelError(nameof(model.FileMinhChung), "Chỉ nhận file PDF, JPG, JPEG hoặc PNG.");
            if (model.FileMinhChung.Length > 10 * 1024 * 1024)
                ModelState.AddModelError(nameof(model.FileMinhChung), "Kích thước file tối đa là 10 MB.");
        }
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var student = await db.SinhViens.FindAsync(User.Identity!.Name);
        if (student is null)
        {
            return NotFound("Tài khoản sinh viên chưa được liên kết với hồ sơ sinh viên.");
        }

        var file = model.FileMinhChung!;
        var uploadDirectory = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadDirectory);
        var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var filePath = Path.Combine(uploadDirectory, storedFileName);
        await using (var stream = new FileStream(filePath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        db.ChungChis.Add(new Certificate
        {
            MaSV = student.MaSV,
            LoaiChungChi = model.LoaiChungChi,
            Diem = model.Diem,
            NgayCap = model.NgayCap.Date,
            FileMinhChung = $"/uploads/{storedFileName}",
            TrangThai = CertificateStatuses.ChoDuyet
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã nộp chứng chỉ, hồ sơ đang chờ xét duyệt.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.CanBo)]
    public async Task<IActionResult> Review(int id)
    {
        var certificate = await db.ChungChis.Include(x => x.SinhVien).SingleOrDefaultAsync(x => x.Id == id);
        if (certificate is null) return NotFound();
        ViewBag.Conversion = await FindConversionAsync(certificate);
        ViewBag.Standard = await db.ChuanDauRas.SingleOrDefaultAsync(x =>
            x.Nganh == certificate.SinhVien!.Nganh && x.KhoaHoc == certificate.SinhVien.KhoaHoc);
        ViewBag.ConHan = certificate.NgayCap.Date.AddMonths(60) >= DateTime.Today;
        return View(certificate);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.CanBo)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(CertificateReviewViewModel model)
    {
        if (!new[] { CertificateStatuses.DaDuyet, CertificateStatuses.TuChoi }.Contains(model.TrangThai))
            ModelState.AddModelError(nameof(model.TrangThai), "Trạng thái xử lý không hợp lệ.");

        var certificate = await db.ChungChis.Include(x => x.SinhVien).SingleOrDefaultAsync(x => x.Id == model.Id);
        if (certificate is null) return NotFound();
        if (certificate.TrangThai != CertificateStatuses.ChoDuyet)
        {
            TempData["Error"] = "Hồ sơ này đã được xử lý trước đó.";
            return RedirectToAction(nameof(Index));
        }

        if (model.TrangThai == CertificateStatuses.DaDuyet)
        {
            var valid = certificate.NgayCap.Date.AddMonths(60) >= DateTime.Today;
            var conversion = await FindConversionAsync(certificate);
            var standard = await db.ChuanDauRas.SingleOrDefaultAsync(x =>
                x.Nganh == certificate.SinhVien!.Nganh && x.KhoaHoc == certificate.SinhVien.KhoaHoc);
            if (!valid) ModelState.AddModelError("", "Không thể duyệt chứng chỉ đã hết hạn (quá 60 tháng).");
            if (conversion is null) ModelState.AddModelError("", "Điểm không nằm trong bảng quy đổi; không thể xác định bậc năng lực.");
            if (standard is null) ModelState.AddModelError("", "Chưa cấu hình chuẩn đầu ra cho ngành và khóa của sinh viên.");
            if (valid && conversion is not null && standard is not null)
            {
                certificate.KetQua = LevelRank(conversion.BacNangLuc) >= LevelRank(standard.BacYeuCau) ? "Dat" : "KhongDat";
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Conversion = await FindConversionAsync(certificate);
            ViewBag.Standard = await db.ChuanDauRas.SingleOrDefaultAsync(x =>
                x.Nganh == certificate.SinhVien!.Nganh && x.KhoaHoc == certificate.SinhVien.KhoaHoc);
            ViewBag.ConHan = certificate.NgayCap.Date.AddMonths(60) >= DateTime.Today;
            return View(certificate);
        }

        certificate.TrangThai = model.TrangThai;
        certificate.NguoiXuLy = User.Identity!.Name;
        certificate.ThoiGianXuLy = DateTime.Now;
        certificate.GhiChu = model.GhiChu?.Trim();
        if (model.TrangThai == CertificateStatuses.TuChoi) certificate.KetQua = null;
        await db.SaveChangesAsync();
        TempData["Success"] = model.TrangThai == CertificateStatuses.DaDuyet
            ? $"Đã duyệt chứng chỉ. Kết quả chuẩn đầu ra: {certificate.KetQua}."
            : "Đã từ chối chứng chỉ.";
        return RedirectToAction(nameof(Index));
    }

    private Task<ScoreConversion?> FindConversionAsync(Certificate certificate) =>
        db.BangQuyDois.AsNoTracking().FirstOrDefaultAsync(x => x.LoaiChungChi == certificate.LoaiChungChi &&
            certificate.Diem >= x.DiemTu && certificate.Diem <= x.DiemDen);

    private static int LevelRank(string level) => level switch
    {
        "B1" => 1,
        "B2" => 2,
        _ => 0
    };
}

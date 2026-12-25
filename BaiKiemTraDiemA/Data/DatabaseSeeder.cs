using BaiKiemTraDiemA.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTraDiemA.Data;

public static class DatabaseSeeder
{
    public static async Task SeedData(ApplicationDbContext db)
    {
        if (!await db.SinhViens.AnyAsync())
        {
            db.SinhViens.AddRange(
                new Student { MaSV = "220001", HoTen = "Nguyễn Minh Anh", Lop = "DCCTCT66_01", Khoa = "Công nghệ thông tin", KhoaHoc = "66", Nganh = "Công nghệ thông tin", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "220002", HoTen = "Trần Quốc Bảo", Lop = "DCCTCT66_02", Khoa = "Công nghệ thông tin", KhoaHoc = "66", Nganh = "Công nghệ thông tin", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "220003", HoTen = "Lê Thu Hà", Lop = "DCCTKT66_01", Khoa = "Kinh tế", KhoaHoc = "66", Nganh = "Kinh tế", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "220004", HoTen = "Phạm Đức Long", Lop = "DCCTDT66_01", Khoa = "Điện - Điện tử", KhoaHoc = "66", Nganh = "Kỹ thuật điện", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "230001", HoTen = "Vũ Ngọc Mai", Lop = "DCCTCT67_01", Khoa = "Công nghệ thông tin", KhoaHoc = "67", Nganh = "Công nghệ thông tin", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "230002", HoTen = "Đỗ Thành Nam", Lop = "DCCTCT67_02", Khoa = "Công nghệ thông tin", KhoaHoc = "67", Nganh = "Khoa học dữ liệu", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "230003", HoTen = "Hoàng Yến Nhi", Lop = "DCCTKT67_01", Khoa = "Kinh tế", KhoaHoc = "67", Nganh = "Kinh tế", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "230004", HoTen = "Bùi Hải Phong", Lop = "DCCTMO67_01", Khoa = "Mỏ", KhoaHoc = "67", Nganh = "Kỹ thuật mỏ", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "240001", HoTen = "Đặng Quỳnh Trang", Lop = "DCCTCT68_01", Khoa = "Công nghệ thông tin", KhoaHoc = "68", Nganh = "Công nghệ thông tin", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "240002", HoTen = "Ngô Anh Tuấn", Lop = "DCCTMT68_01", Khoa = "Môi trường", KhoaHoc = "68", Nganh = "Kỹ thuật môi trường", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "240003", HoTen = "Dương Khánh Linh", Lop = "DCCTKT68_01", Khoa = "Kinh tế", KhoaHoc = "68", Nganh = "Kinh tế", HeDaoTao = "Đại học chính quy" },
                new Student { MaSV = "240004", HoTen = "Mai Hoàng Sơn", Lop = "DCCTDT68_01", Khoa = "Điện - Điện tử", KhoaHoc = "68", Nganh = "Kỹ thuật điện", HeDaoTao = "Đại học chính quy" });
            await db.SaveChangesAsync();
        }

        if (!await db.BangQuyDois.AnyAsync())
        {
            db.BangQuyDois.AddRange(
                new ScoreConversion { LoaiChungChi = "IELTS", DiemTu = 4.0m, DiemDen = 5.0m, BacNangLuc = "B1" },
                new ScoreConversion { LoaiChungChi = "IELTS", DiemTu = 5.5m, DiemDen = 9.0m, BacNangLuc = "B2" },
                new ScoreConversion { LoaiChungChi = "TOEIC", DiemTu = 450m, DiemDen = 650m, BacNangLuc = "B1" },
                new ScoreConversion { LoaiChungChi = "TOEIC", DiemTu = 651m, DiemDen = 990m, BacNangLuc = "B2" },
                new ScoreConversion { LoaiChungChi = "VSTEP", DiemTu = 4m, DiemDen = 5.5m, BacNangLuc = "B1" },
                new ScoreConversion { LoaiChungChi = "VSTEP", DiemTu = 6m, DiemDen = 10m, BacNangLuc = "B2" },
                new ScoreConversion { LoaiChungChi = "TOEFL", DiemTu = 42m, DiemDen = 71m, BacNangLuc = "B1" },
                new ScoreConversion { LoaiChungChi = "TOEFL", DiemTu = 72m, DiemDen = 120m, BacNangLuc = "B2" });
            await db.SaveChangesAsync();
        }

        if (!await db.ChuanDauRas.AnyAsync())
        {
            var majors = new[] { "Công nghệ thông tin", "Kinh tế", "Kỹ thuật điện", "Khoa học dữ liệu", "Kỹ thuật mỏ", "Kỹ thuật môi trường" };
            foreach (var major in majors)
            {
                foreach (var cohort in new[] { "66", "67", "68" })
                {
                    db.ChuanDauRas.Add(new OutputStandard
                    {
                        Nganh = major,
                        KhoaHoc = cohort,
                        BacYeuCau = cohort == "68" ? "B2" : "B1"
                    });
                }
            }
            await db.SaveChangesAsync();
        }

        var hasAccounts = await db.TaiKhoans.AnyAsync();
        if (!hasAccounts)
        {
            var hasher = new PasswordHasher<UserAccount>();
            var accounts = new[]
            {
                new UserAccount { Username = "220001", DisplayName = "Nguyễn Minh Anh", Role = UserRoles.SinhVien },
                new UserAccount { Username = "canbo", DisplayName = "Cán bộ đào tạo", Role = UserRoles.CanBo },
                new UserAccount { Username = "giangvien", DisplayName = "Giảng viên HUMG", Role = UserRoles.GiangVien },
                new UserAccount { Username = "admin", DisplayName = "Quản trị hệ thống", Role = UserRoles.QuanTri }
            };
            foreach (var account in accounts)
            {
                account.PasswordHash = hasher.HashPassword(account, "HUMG@123");
            }
            db.TaiKhoans.AddRange(accounts);
            await db.SaveChangesAsync();
        }

        if (!await db.ChungChis.AnyAsync())
        {
            db.ChungChis.AddRange(
                new Certificate { MaSV = "220001", LoaiChungChi = "IELTS", Diem = 6.5m, NgayCap = DateTime.Today.AddMonths(-12), TrangThai = CertificateStatuses.DaDuyet, NguoiXuLy = "canbo", ThoiGianXuLy = DateTime.Now.AddDays(-4), KetQua = "Dat" },
                new Certificate { MaSV = "220002", LoaiChungChi = "TOEIC", Diem = 520m, NgayCap = DateTime.Today.AddMonths(-6), TrangThai = CertificateStatuses.ChoDuyet },
                new Certificate { MaSV = "220003", LoaiChungChi = "VSTEP", Diem = 7m, NgayCap = DateTime.Today.AddMonths(-18), TrangThai = CertificateStatuses.DaDuyet, NguoiXuLy = "canbo", ThoiGianXuLy = DateTime.Now.AddDays(-12), KetQua = "Dat" },
                new Certificate { MaSV = "220004", LoaiChungChi = "TOEFL", Diem = 65m, NgayCap = DateTime.Today.AddMonths(-8), TrangThai = CertificateStatuses.TuChoi, NguoiXuLy = "canbo", ThoiGianXuLy = DateTime.Now.AddDays(-2), GhiChu = "Ảnh minh chứng chưa rõ nét." },
                new Certificate { MaSV = "230001", LoaiChungChi = "IELTS", Diem = 5m, NgayCap = DateTime.Today.AddMonths(-3), TrangThai = CertificateStatuses.ChoDuyet },
                new Certificate { MaSV = "230002", LoaiChungChi = "TOEIC", Diem = 720m, NgayCap = DateTime.Today.AddMonths(-10), TrangThai = CertificateStatuses.DaDuyet, NguoiXuLy = "canbo", ThoiGianXuLy = DateTime.Now.AddDays(-10), KetQua = "Dat" },
                new Certificate { MaSV = "230003", LoaiChungChi = "VSTEP", Diem = 5m, NgayCap = DateTime.Today.AddMonths(-9), TrangThai = CertificateStatuses.DaDuyet, NguoiXuLy = "canbo", ThoiGianXuLy = DateTime.Now.AddDays(-8), KetQua = "KhongDat" },
                new Certificate { MaSV = "240001", LoaiChungChi = "IELTS", Diem = 4.5m, NgayCap = DateTime.Today.AddMonths(-64), TrangThai = CertificateStatuses.ChoDuyet });
            await db.SaveChangesAsync();
        }
    }
}

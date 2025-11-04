using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Helpers;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly MyDbContext _context;

        public AuthController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Nếu đã đăng nhập thì chuyển đến trang sản phẩm
            if (SessionHelper.IsLoggedIn(HttpContext.Session))
            {
                return RedirectToAction("Index", "SanPham");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            var nguoiDung = await _context.NguoiDungs
                .Include(n => n.ChucVu)
                .FirstOrDefaultAsync(n => n.TenDangNhap == tenDangNhap && n.MatKhau == matKhau);

            if (nguoiDung == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng";
                return View();
            }

            // Kiểm tra trạng thái tài khoản
            if (nguoiDung.TrangThai != "hoatdong")
            {
                ViewBag.Error = "Tài khoản của bạn đã bị khóa";
                return View();
            }

            // Lưu thông tin vào session (chuyển đổi tên chức vụ từ DB sang display format)
            var tenCV = nguoiDung.ChucVu?.TenCV ?? "";
            var tenCVDisplay = StatusHelper.GetChucVuDisplay(tenCV);
            SessionHelper.SetUserSession(HttpContext.Session, nguoiDung.MaND, 
                nguoiDung.TenDangNhap, nguoiDung.HoTen, 
                nguoiDung.MaCV, tenCVDisplay);

            // Chuyển đến trang quản lý sản phẩm
            return RedirectToAction("Index", "SanPham");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            SessionHelper.ClearSession(HttpContext.Session);
            return RedirectToAction("Login");
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;

namespace QuanLyCaPheMVC.Controllers
{
    public class ThongKeController : BaseController
    {
        private readonly MyDbContext _context;

        public ThongKeController(MyDbContext context)
        {
            _context = context;
        }

        // GET: ThongKe
        public async Task<IActionResult> Index(DateTime? ngayBatDau, DateTime? ngayKetThuc)
        {
            // Chỉ Admin và Thu ngân được xem thống kê
            var notAuthorized = RedirectIfNotAuthorized("Admin", "Thu ngân");
            if (notAuthorized != null) return notAuthorized;

            var query = _context.HoaDons
                .Where(h => h.TrangThai == "dathanhtoan")
                .AsQueryable();

            // Nếu có ngày bắt đầu và kết thúc
            if (ngayBatDau.HasValue)
            {
                query = query.Where(h => h.NgayLap >= ngayBatDau.Value.Date);
            }

            if (ngayKetThuc.HasValue)
            {
                query = query.Where(h => h.NgayLap <= ngayKetThuc.Value.Date.AddDays(1).AddSeconds(-1));
            }

            // Thống kê theo ngày
            var thongKeNgay = await query
                .GroupBy(h => h.NgayLap.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    SoHoaDon = g.Count(),
                    TongTien = g.Sum(h => h.TongTien)
                })
                .OrderBy(x => x.Ngay)
                .ToListAsync();

            // Thống kê theo tháng
            var thongKeThang = await query
                .GroupBy(h => new { h.NgayLap.Year, h.NgayLap.Month })
                .Select(g => new
                {
                    Nam = g.Key.Year,
                    Thang = g.Key.Month,
                    SoHoaDon = g.Count(),
                    TongTien = g.Sum(h => h.TongTien)
                })
                .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
                .ToListAsync();

            // Thống kê theo nhân viên
            var thongKeNhanVien = await query
                .Include(h => h.NguoiDung)
                .GroupBy(h => new { h.MaND, h.NguoiDung.HoTen })
                .Select(g => new
                {
                    MaND = g.Key.MaND,
                    TenNhanVien = g.Key.HoTen,
                    SoHoaDon = g.Count(),
                    TongTien = g.Sum(h => h.TongTien)
                })
                .OrderByDescending(x => x.TongTien)
                .ToListAsync();

            // Tổng hợp
            var tongSoHoaDon = await query.CountAsync();
            var tongTien = await query.SumAsync(h => h.TongTien);

            ViewBag.ThongKeNgay = thongKeNgay;
            ViewBag.ThongKeThang = thongKeThang;
            ViewBag.ThongKeNhanVien = thongKeNhanVien;
            ViewBag.TongSoHoaDon = tongSoHoaDon;
            ViewBag.TongTien = tongTien;
            ViewBag.NgayBatDau = ngayBatDau?.ToString("yyyy-MM-dd");
            ViewBag.NgayKetThuc = ngayKetThuc?.ToString("yyyy-MM-dd");

            SetViewBagUserInfo();
            return View();
        }
    }
}


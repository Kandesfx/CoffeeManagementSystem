using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class PhaCheController : BaseController
    {
        private readonly MyDbContext _context;

        public PhaCheController(MyDbContext context)
        {
            _context = context;
        }

        // GET: PhaChe
        public async Task<IActionResult> Index()
        {
            // Chỉ Pha chế và Admin được xem
            var notAuthorized = RedirectIfNotAuthorized("Pha chế", "Admin");
            if (notAuthorized != null) return notAuthorized;

            // Lấy tất cả chi tiết hóa đơn từ các hóa đơn chưa thanh toán và ĐÃ XÁC NHẬN
            // Chỉ hiển thị món đang chờ (dangcho) và đang pha (dangpha)
            var chiTietHDs = await _context.ChiTietHDs
                .Include(c => c.HoaDon)
                    .ThenInclude(h => h.Ban)
                .Include(c => c.SanPham)
                    .ThenInclude(s => s.DanhMuc)
                .Where(c => c.HoaDon != null &&
                           c.HoaDon.TrangThai == "chuathanhtoan" && 
                           c.HoaDon.Daxacnhan == true && // Chỉ nhận món từ đơn đã xác nhận
                           (c.TrangThai == "dangcho" || c.TrangThai == "dangpha"))
                .OrderBy(c => c.HoaDon!.NgayLap)
                .ThenBy(c => c.HoaDon!.MaBan)
                .ThenBy(c => c.TrangThai == "dangcho" ? 0 : 1) // Ưu tiên món đang chờ
                .ToListAsync();

            // Nhóm theo sản phẩm, bàn và trạng thái
            // Lọc bỏ các chi tiết không có SanPham hoặc Ban
            var danhSachMon = chiTietHDs
                .Where(c => c.SanPham != null && c.HoaDon != null && c.HoaDon.Ban != null)
                .GroupBy(c => new { 
                    c.MaSP, 
                    TenSP = c.SanPham!.TenSP, 
                    MaBan = c.HoaDon!.MaBan, 
                    TenBan = c.HoaDon!.Ban!.TenBan, 
                    c.TrangThai 
                })
                .Select(g => new PhaCheViewModel
                {
                    SanPham = g.Key.TenSP,
                    MaSP = g.Key.MaSP,
                    TenBan = g.Key.TenBan,
                    MaBan = g.Key.MaBan,
                    TrangThai = g.Key.TrangThai ?? "dangcho", // Default nếu null
                    TongSoLuong = g.Sum(x => x.SoLuong),
                    ChiTiets = g.ToList()
                })
                .ToList();

            ViewBag.DanhSachMon = danhSachMon;
            SetViewBagUserInfo();
            return View(chiTietHDs);
        }

        // POST: PhaChe/CapNhatTrangThai - Cập nhật trạng thái món (dangcho -> dangpha -> daxong)
        [HttpPost]
        public async Task<IActionResult> CapNhatTrangThai(int maHD, int maSP, string trangThaiMoi)
        {
            // Chỉ Pha chế và Admin được cập nhật trạng thái
            var notAuthorized = RedirectIfNotAuthorized("Pha chế", "Admin");
            if (notAuthorized != null) return Json(new { success = false, message = "Không có quyền" });

            // Validate trạng thái mới
            if (trangThaiMoi != "dangpha" && trangThaiMoi != "daxong")
            {
                return Json(new { success = false, message = "Trạng thái không hợp lệ" });
            }

            var chiTiet = await _context.ChiTietHDs
                .Include(c => c.HoaDon)
                .FirstOrDefaultAsync(c => c.MaHD == maHD && c.MaSP == maSP);

            if (chiTiet == null || chiTiet.HoaDon?.TrangThai != "chuathanhtoan")
            {
                return Json(new { success = false, message = "Chi tiết không hợp lệ" });
            }

            // Kiểm tra logic chuyển trạng thái
            if (trangThaiMoi == "dangpha" && chiTiet.TrangThai != "dangcho")
            {
                return Json(new { success = false, message = "Chỉ có thể bắt đầu pha món đang chờ" });
            }

            if (trangThaiMoi == "daxong" && chiTiet.TrangThai != "dangpha")
            {
                return Json(new { success = false, message = "Chỉ có thể hoàn thành món đang pha" });
            }

            chiTiet.TrangThai = trangThaiMoi;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
        }

        // POST: PhaChe/HuyPhaChe - Hủy pha chế (xóa món khỏi hóa đơn)
        [HttpPost]
        public async Task<IActionResult> HuyPhaChe(int maHD, int maSP)
        {
            // Chỉ Pha chế và Admin được hủy pha chế
            var notAuthorized = RedirectIfNotAuthorized("Pha chế", "Admin");
            if (notAuthorized != null) return Json(new { success = false, message = "Không có quyền" });

            var chiTiet = await _context.ChiTietHDs
                .Include(c => c.HoaDon)
                .Include(c => c.SanPham)
                .FirstOrDefaultAsync(c => c.MaHD == maHD && c.MaSP == maSP);

            if (chiTiet == null || chiTiet.HoaDon == null)
            {
                return Json(new { success = false, message = "Chi tiết không tồn tại" });
            }

            // Chỉ cho phép hủy món đang chờ hoặc đang pha (không cho hủy món đã xong)
            if (chiTiet.TrangThai == "daxong")
            {
                return Json(new { success = false, message = "Không thể hủy món đã hoàn thành" });
            }

            // Chỉ cho phép hủy món từ hóa đơn chưa thanh toán
            if (chiTiet.HoaDon.TrangThai != "chuathanhtoan")
            {
                return Json(new { success = false, message = "Không thể hủy món từ hóa đơn đã thanh toán" });
            }

            try
            {
                var tenSanPham = chiTiet.SanPham?.TenSP ?? "món này";
                var hoaDon = chiTiet.HoaDon;

                // Xóa chi tiết khỏi hóa đơn
                _context.ChiTietHDs.Remove(chiTiet);
                await _context.SaveChangesAsync();

                // Reload hóa đơn để có dữ liệu mới nhất
                await _context.Entry(hoaDon).ReloadAsync();
                await _context.Entry(hoaDon)
                    .Collection(h => h.ChiTietHDs)
                    .LoadAsync();

                // Tính lại tổng tiền
                hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(c => c.SoLuong * c.DonGia);

                // Nếu đơn đã xác nhận và hết món, reset về chưa xác nhận
                if (hoaDon.Daxacnhan && !hoaDon.ChiTietHDs.Any())
                {
                    hoaDon.Daxacnhan = false;
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Đã hủy pha chế {tenSanPham}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }
    }
}


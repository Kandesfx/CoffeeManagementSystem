using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Helpers;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class HoaDonController : BaseController
    {
        private readonly MyDbContext _context;

        public HoaDonController(MyDbContext context)
        {
            _context = context;
        }

        // Helper method: Đồng bộ trạng thái bàn với thực tế hóa đơn
        private async Task SyncBanTrangThai()
        {
            var allBans = await _context.Bans.ToListAsync();
            var hoaDonsChuaThanhToan = await _context.HoaDons
                .Where(h => h.TrangThai == "chuathanhtoan")
                .GroupBy(h => h.MaBan)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());

            bool hasChanges = false;
            foreach (var ban in allBans)
            {
                var coHoaDonChuaThanhToan = hoaDonsChuaThanhToan.ContainsKey(ban.MaBan) && 
                                            hoaDonsChuaThanhToan[ban.MaBan].Any();
                
                string trangThaiMoi = coHoaDonChuaThanhToan ? "dangphucvu" : "trong";
                
                if (ban.TrangThai != trangThaiMoi)
                {
                    ban.TrangThai = trangThaiMoi;
                    _context.Update(ban);
                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        // GET: HoaDon
        public async Task<IActionResult> Index()
        {
            // Admin và Thu ngân được xem danh sách hóa đơn
            var notAuthorized = RedirectIfNotAuthorized("Admin", "Thu ngân");
            if (notAuthorized != null) return notAuthorized;

            // Đồng bộ trạng thái bàn trước khi hiển thị
            await SyncBanTrangThai();

            var hoaDons = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.NguoiDung)
                .Include(h => h.ChiTietHDs)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
            SetViewBagUserInfo();
            return View(hoaDons);
        }

        // GET: HoaDon/Create - Chọn bàn
        public async Task<IActionResult> Create()
        {
            // Chỉ Admin được tạo hóa đơn từ đây (Order dùng ChonBan)
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var banTrong = await _context.Bans
                .Where(b => b.TrangThai == "trong")
                .ToListAsync();
            ViewData["MaBan"] = new SelectList(banTrong, "MaBan", "TenBan");
            SetViewBagUserInfo();
            return View();
        }

        // POST: HoaDon/Create - Tạo hóa đơn mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int maBan)
        {
            // Chỉ Admin được tạo hóa đơn từ đây
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var maND = SessionHelper.GetMaND(HttpContext.Session);
            if (maND == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var ban = await _context.Bans.FindAsync(maBan);
            if (ban == null || ban.TrangThai != "trong")
            {
                TempData["Error"] = "Bàn không hợp lệ hoặc đang được sử dụng";
                return RedirectToAction("Create");
            }

            var hoaDon = new HoaDon
            {
                MaBan = maBan,
                MaND = maND.Value,
                NgayLap = DateTime.Now,
                TongTien = 0,
                TrangThai = "chuathanhtoan",
                Daxacnhan = false
            };

            _context.Add(hoaDon);
            
            // Cập nhật trạng thái bàn
            ban.TrangThai = "dangphucvu";
            _context.Update(ban);

            await _context.SaveChangesAsync();

            return RedirectToAction("GoiMon", new { id = hoaDon.MaHD });
        }

        // GET: HoaDon/GoiMon/5 - Gọi món vào hóa đơn
        public async Task<IActionResult> GoiMon(int? id)
        {
            // Order, Admin và Thu ngân được xem trang gọi món (Thu ngân chỉ xem để thanh toán)
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin", "Thu ngân");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.ChiTietHDs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(c => c.SoLuong * c.DonGia);
            await _context.SaveChangesAsync();

            var sanPhams = await _context.SanPhams
                .Where(s => s.TrangThai == "conhang")
                .Include(s => s.DanhMuc)
                .ToListAsync();

            ViewBag.SanPhams = sanPhams;
            ViewBag.HoaDon = hoaDon;
            SetViewBagUserInfo();
            return View();
        }

        // POST: HoaDon/ThemMon - Thêm món vào chi tiết hóa đơn
        [HttpPost]
        public async Task<IActionResult> ThemMonVaoHD(int maHD, int maSP, int soLuong)
        {
            // Chỉ Order và Admin được thêm món
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return Json(new { success = false, message = "Không có quyền" });

            var hoaDon = await _context.HoaDons
                .Include(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(h => h.MaHD == maHD);
            if (hoaDon == null || hoaDon.TrangThai != "chuathanhtoan")
            {
                return Json(new { success = false, message = "Hóa đơn không hợp lệ" });
            }

            var sanPham = await _context.SanPhams.FindAsync(maSP);
            if (sanPham == null)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại" });
            }
            if (sanPham.TrangThai != "conhang")
            {
                return Json(new { success = false, message = "Sản phẩm đã hết hàng. Không thể thêm vào hóa đơn." });
            }

            // Kiểm tra xem đã có sản phẩm này trong hóa đơn chưa
            var chiTiet = await _context.ChiTietHDs
                .FirstOrDefaultAsync(c => c.MaHD == maHD && c.MaSP == maSP);

            if (chiTiet != null)
            {
                // Kiểm tra lại trạng thái sản phẩm trước khi cập nhật số lượng
                // (Trường hợp admin đổi trạng thái sản phẩm thành hết hàng sau khi đã có trong hóa đơn)
                if (sanPham.TrangThai != "conhang")
                {
                    return Json(new { success = false, message = "Sản phẩm đã hết hàng. Không thể thêm số lượng." });
                }

                // Cập nhật số lượng
                chiTiet.SoLuong += soLuong;
                // Nếu đơn đã xác nhận, món mới thêm sẽ có trạng thái "dangcho" để pha chế nhận
                // Nếu đơn chưa xác nhận, để trạng thái "dangcho" luôn
                chiTiet.TrangThai = "dangcho";
            }
            else
            {
                // Tạo mới - luôn bắt đầu với "dangcho"
                chiTiet = new ChiTietHD
                {
                    MaHD = maHD,
                    MaSP = maSP,
                    SoLuong = soLuong,
                    DonGia = sanPham.Gia,
                    TrangThai = "dangcho"
                };
                _context.ChiTietHDs.Add(chiTiet);
            }

            // Nếu đơn đã xác nhận, reset về chưa xác nhận để Order phải xác nhận lại
            if (hoaDon.Daxacnhan)
            {
                hoaDon.Daxacnhan = false;
            }

            await _context.SaveChangesAsync();

            // Tính lại tổng tiền
            hoaDon.TongTien = await _context.ChiTietHDs
                .Where(c => c.MaHD == maHD)
                .SumAsync(c => c.SoLuong * c.DonGia);
            await _context.SaveChangesAsync();

            return Json(new { success = true, tongTien = hoaDon.TongTien, daxacnhan = hoaDon.Daxacnhan });
        }

        // POST: HoaDon/XoaChiTiet - Xóa chi tiết hóa đơn
        [HttpPost]
        public async Task<IActionResult> XoaChiTiet(int maHD, int maSP)
        {
            // Chỉ Order và Admin được xóa chi tiết
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return Json(new { success = false, message = "Không có quyền" });

            var chiTiet = await _context.ChiTietHDs
                .Include(c => c.HoaDon)
                .FirstOrDefaultAsync(c => c.MaHD == maHD && c.MaSP == maSP);

            if (chiTiet == null || chiTiet.HoaDon?.TrangThai != "chuathanhtoan")
            {
                return Json(new { success = false, message = "Không thể xóa" });
            }

            // Kiểm tra: Không thể xóa món nếu pha chế đã tiếp nhận (đang pha hoặc đã xong)
            if (chiTiet.TrangThai == "dangpha" || chiTiet.TrangThai == "daxong")
            {
                return Json(new { success = false, message = "Không thể xóa món này. Pha chế đã tiếp nhận và đang thực hiện." });
            }

            // Lấy hóa đơn trước khi xóa
            var hoaDon = await _context.HoaDons.FindAsync(maHD);
            if (hoaDon == null)
            {
                return Json(new { success = false, message = "Hóa đơn không tồn tại" });
            }

            bool wasConfirmed = hoaDon.Daxacnhan;

            _context.ChiTietHDs.Remove(chiTiet);
            await _context.SaveChangesAsync();

            // Nếu đơn đã xác nhận, reset về chưa xác nhận để Order phải xác nhận lại
            if (wasConfirmed)
            {
                hoaDon.Daxacnhan = false;
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = await _context.ChiTietHDs
                .Where(c => c.MaHD == maHD)
                .SumAsync(c => c.SoLuong * c.DonGia);
            await _context.SaveChangesAsync();

            return Json(new { success = true, tongTien = hoaDon.TongTien, daxacnhan = hoaDon.Daxacnhan });
        }

        // POST: HoaDon/XacNhanDon - Xác nhận đơn để pha chế nhận làm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanDon(int maHD)
        {
            // Chỉ Order và Admin được xác nhận đơn
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            var hoaDon = await _context.HoaDons
                .Include(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(h => h.MaHD == maHD);

            if (hoaDon == null || hoaDon.TrangThai != "chuathanhtoan")
            {
                TempData["Error"] = "Hóa đơn không hợp lệ";
                return RedirectToAction("GoiMon", new { id = maHD });
            }

            // Kiểm tra có món nào trong đơn không
            if (!hoaDon.ChiTietHDs.Any())
            {
                TempData["Error"] = "Không thể xác nhận đơn trống";
                return RedirectToAction("GoiMon", new { id = maHD });
            }

            hoaDon.Daxacnhan = true;
            
            // Reload ChiTietHDs để đảm bảo có dữ liệu mới nhất
            await _context.Entry(hoaDon)
                .Collection(h => h.ChiTietHDs)
                .LoadAsync();
            
            // Đặt tất cả món chưa pha hoặc chưa xong về "dangcho" để pha chế nhận
            // Chỉ giữ nguyên trạng thái nếu đang pha hoặc đã xong
            foreach (var ct in hoaDon.ChiTietHDs)
            {
                // Nếu trạng thái là null hoặc rỗng, hoặc không phải dangpha/daxong, đặt về dangcho
                if (string.IsNullOrEmpty(ct.TrangThai) || 
                    (ct.TrangThai != "dangpha" && ct.TrangThai != "daxong"))
                {
                    ct.TrangThai = "dangcho";
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xác nhận đơn. Pha chế có thể nhận làm.";
            return RedirectToAction("GoiMon", new { id = maHD });
        }

        // GET: HoaDon/ThanhToan/5 - Trang xác nhận thanh toán
        public async Task<IActionResult> ThanhToan(int? id)
        {
            // Chỉ Thu ngân và Admin được thanh toán
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.NguoiDung)
                .Include(h => h.ChiTietHDs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id);

            if (hoaDon == null || hoaDon.TrangThai != "chuathanhtoan")
            {
                TempData["Error"] = "Hóa đơn không hợp lệ";
                return RedirectToAction("Index");
            }

            SetViewBagUserInfo();
            return View(hoaDon);
        }

        // POST: HoaDon/ThanhToan - Xác nhận thanh toán hóa đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToan(int maHD)
        {
            // Chỉ Thu ngân và Admin được thanh toán
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(h => h.MaHD == maHD);

            if (hoaDon == null || hoaDon.TrangThai != "chuathanhtoan")
            {
                TempData["Error"] = "Hóa đơn không hợp lệ";
                return RedirectToAction("Index");
            }

            // Kiểm tra tất cả món phải đã xong (daxong) mới được thanh toán
            var chuaXong = hoaDon.ChiTietHDs.Any(c => c.TrangThai != "daxong");
            if (chuaXong)
            {
                var soMonChuaXong = hoaDon.ChiTietHDs.Count(c => c.TrangThai != "daxong");
                var soMonDaXong = hoaDon.ChiTietHDs.Count(c => c.TrangThai == "daxong");
                TempData["Error"] = $"Không thể thanh toán. Vẫn còn {soMonChuaXong} món chưa pha xong (có {soMonDaXong} món đã xong). " +
                                   $"Vui lòng đợi pha chế hoàn thành HOẶC tách bill để thanh toán phần món đã xong.";
                return RedirectToAction("ThanhToan", new { id = maHD });
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(c => c.SoLuong * c.DonGia);

            // Cập nhật trạng thái hóa đơn
            hoaDon.TrangThai = "dathanhtoan";
            _context.Update(hoaDon);

            // Cập nhật trạng thái bàn: Chỉ về "trong" nếu TẤT CẢ hóa đơn chưa thanh toán trên bàn đều đã thanh toán
            if (hoaDon.Ban != null)
            {
                // Kiểm tra xem còn hóa đơn chưa thanh toán nào khác trên cùng bàn không
                var conHoaDonChuaThanhToan = await _context.HoaDons
                    .AnyAsync(h => h.MaBan == hoaDon.Ban.MaBan && 
                                   h.TrangThai == "chuathanhtoan" && 
                                   h.MaHD != maHD);
                
                if (!conHoaDonChuaThanhToan)
                {
                    // Không còn hóa đơn chưa thanh toán nào → bàn về "trong"
                    hoaDon.Ban.TrangThai = "trong";
                }
                // Nếu còn hóa đơn chưa thanh toán → giữ nguyên "dangphucvu"
                
                _context.Update(hoaDon.Ban);
            }

            await _context.SaveChangesAsync();

            // Đồng bộ trạng thái bàn sau khi thanh toán
            await SyncBanTrangThai();

            TempData["Success"] = "Thanh toán thành công";
            return RedirectToAction("Index");
        }

        // POST: HoaDon/TaoHoaDonTuBan - Tạo hóa đơn từ trang chọn bàn
        [HttpPost]
        public async Task<IActionResult> TaoHoaDonTuBan(int maBan)
        {
            // Chỉ Order và Admin được tạo hóa đơn từ chọn bàn (Thu ngân không được)
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return Json(new { success = false, message = "Không có quyền" });

            var maND = SessionHelper.GetMaND(HttpContext.Session);
            if (maND == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var ban = await _context.Bans.FirstOrDefaultAsync(b => b.MaBan == maBan);

            if (ban == null)
            {
                return Json(new { success = false, message = "Bàn không tồn tại" });
            }

            // Nếu bàn đã có hóa đơn chưa thanh toán, chuyển đến trang gọi món
            var hoaDonChuaThanhToan = await _context.HoaDons
                .FirstOrDefaultAsync(h => h.MaBan == maBan && h.TrangThai == "chuathanhtoan");
            if (hoaDonChuaThanhToan != null)
            {
                return Json(new { success = true, maHD = hoaDonChuaThanhToan.MaHD, isNew = false });
            }

            // Tạo hóa đơn mới nếu bàn trống
            if (ban.TrangThai == "trong")
            {
                var hoaDon = new HoaDon
                {
                    MaBan = maBan,
                    MaND = maND.Value,
                    NgayLap = DateTime.Now,
                    TongTien = 0,
                    TrangThai = "chuathanhtoan",
                    Daxacnhan = false
                };

                _context.Add(hoaDon);
                ban.TrangThai = "dangphucvu";
                _context.Update(ban);
                await _context.SaveChangesAsync();

                return Json(new { success = true, maHD = hoaDon.MaHD, isNew = true });
            }

            return Json(new { success = false, message = "Bàn đang được sử dụng" });
        }

        // POST: HoaDon/HuyPhucVu - Hủy phục vụ (xóa hóa đơn và cập nhật trạng thái bàn)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyPhucVu(int maHD)
        {
            // Chỉ Order và Admin được hủy phục vụ
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(h => h.MaHD == maHD);

            if (hoaDon == null)
            {
                TempData["Error"] = "Hóa đơn không tồn tại";
                return RedirectToAction("ChonBan", "Ban");
            }

            // Chỉ cho phép hủy hóa đơn chưa thanh toán
            if (hoaDon.TrangThai != "chuathanhtoan")
            {
                TempData["Error"] = "Chỉ có thể hủy hóa đơn chưa thanh toán";
                return RedirectToAction("ChonBan", "Ban");
            }

            try
            {
                // Xóa tất cả chi tiết hóa đơn
                _context.ChiTietHDs.RemoveRange(hoaDon.ChiTietHDs);

                // Xóa hóa đơn
                _context.HoaDons.Remove(hoaDon);

                // Cập nhật trạng thái bàn về "trong"
                if (hoaDon.Ban != null)
                {
                    hoaDon.Ban.TrangThai = "trong";
                    _context.Update(hoaDon.Ban);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã hủy phục vụ bàn " + hoaDon.Ban?.TenBan;
                return RedirectToAction("ChonBan", "Ban");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi hủy phục vụ: " + ex.Message;
                return RedirectToAction("ChonBan", "Ban");
            }
        }

        // GET: HoaDon/Details/5 - Xem chi tiết hóa đơn
        public async Task<IActionResult> Details(int? id)
        {
            // Admin và Thu ngân được xem chi tiết hóa đơn
            var notAuthorized = RedirectIfNotAuthorized("Admin", "Thu ngân");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.NguoiDung)
                .Include(h => h.ChiTietHDs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            SetViewBagUserInfo();
            return View(hoaDon);
        }

        // GET: HoaDon/GopDon - Trang gộp đơn (chỉ cho Thu ngân và Admin)
        public async Task<IActionResult> GopDon()
        {
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            // Lấy danh sách hóa đơn chưa thanh toán
            var hoaDons = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.ChiTietHDs)
                .Where(h => h.TrangThai == "chuathanhtoan")
                .OrderBy(h => h.Ban.TenBan)
                .ToListAsync();

            SetViewBagUserInfo();
            return View(hoaDons);
        }

        // POST: HoaDon/GopDon - Thực hiện gộp đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GopDon(int maHD1, int maHD2)
        {
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (maHD1 == maHD2)
            {
                TempData["Error"] = "Không thể gộp cùng một hóa đơn";
                return RedirectToAction("GopDon");
            }

            var hoaDon1 = await _context.HoaDons
                .Include(h => h.ChiTietHDs)
                .Include(h => h.Ban)
                .FirstOrDefaultAsync(h => h.MaHD == maHD1 && h.TrangThai == "chuathanhtoan");

            var hoaDon2 = await _context.HoaDons
                .Include(h => h.ChiTietHDs)
                .Include(h => h.Ban)
                .FirstOrDefaultAsync(h => h.MaHD == maHD2 && h.TrangThai == "chuathanhtoan");

            if (hoaDon1 == null || hoaDon2 == null)
            {
                TempData["Error"] = "Hóa đơn không hợp lệ hoặc đã thanh toán";
                return RedirectToAction("GopDon");
            }

            try
            {
                // Kiểm tra tất cả món phải đã xong
                var chuaXong = hoaDon1.ChiTietHDs.Any(c => c.TrangThai != "daxong") ||
                              hoaDon2.ChiTietHDs.Any(c => c.TrangThai != "daxong");
                if (chuaXong)
                {
                    TempData["Error"] = "Không thể gộp đơn. Vẫn còn món chưa pha xong.";
                    return RedirectToAction("GopDon");
                }

                // Gộp tất cả chi tiết từ hóa đơn 2 vào hóa đơn 1
                foreach (var ct in hoaDon2.ChiTietHDs.ToList())
                {
                    // Kiểm tra xem đã có sản phẩm này trong hóa đơn 1 chưa (chỉ kiểm tra MaSP vì composite key là (MaHD, MaSP))
                    var chiTietTonTai = hoaDon1.ChiTietHDs
                        .FirstOrDefault(c => c.MaSP == ct.MaSP);

                    // Xóa chi tiết cũ từ hóa đơn 2 trước
                    _context.ChiTietHDs.Remove(ct);
                    await _context.SaveChangesAsync(); // Lưu để detach khỏi context

                    if (chiTietTonTai != null)
                    {
                        // Cộng số lượng nếu đã có cùng sản phẩm (giữ nguyên trạng thái của hóa đơn 1)
                        chiTietTonTai.SoLuong += ct.SoLuong;
                    }
                    else
                    {
                        // Tạo chi tiết mới cho hóa đơn 1
                        var chiTietMoi = new ChiTietHD
                        {
                            MaHD = maHD1,
                            MaSP = ct.MaSP,
                            SoLuong = ct.SoLuong,
                            DonGia = ct.DonGia,
                            TrangThai = ct.TrangThai
                        };
                        _context.ChiTietHDs.Add(chiTietMoi);
                    }
                }

                // Tính lại tổng tiền cho hóa đơn 1
                hoaDon1.TongTien = await _context.ChiTietHDs
                    .Where(c => c.MaHD == maHD1)
                    .SumAsync(c => c.SoLuong * c.DonGia);

                // Cập nhật trạng thái bàn 2 về "trong"
                if (hoaDon2.Ban != null)
                {
                    hoaDon2.Ban.TrangThai = "trong";
                    _context.Update(hoaDon2.Ban);
                }

                // Xóa hóa đơn 2
                _context.HoaDons.Remove(hoaDon2);

                await _context.SaveChangesAsync();

                // Đồng bộ trạng thái bàn sau khi gộp đơn
                await SyncBanTrangThai();

                TempData["Success"] = $"Đã gộp hóa đơn #{maHD2} vào hóa đơn #{maHD1}";
                return RedirectToAction("Details", new { id = maHD1 });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi gộp đơn: " + ex.Message;
                return RedirectToAction("GopDon");
            }
        }

        // GET: HoaDon/TachDon - Trang tách đơn
        public async Task<IActionResult> TachDon(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.ChiTietHDs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id && h.TrangThai == "chuathanhtoan");

            if (hoaDon == null)
            {
                TempData["Error"] = "Hóa đơn không tồn tại hoặc đã thanh toán";
                return RedirectToAction("Index");
            }

            SetViewBagUserInfo();
            return View(hoaDon);
        }

        // POST: HoaDon/TachDon - Thực hiện tách đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TachDon(int maHD, List<int> maSPs)
        {
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (maSPs == null || !maSPs.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một món để tách";
                return RedirectToAction("TachDon", new { id = maHD });
            }

            var hoaDonGoc = await _context.HoaDons
                .Include(h => h.ChiTietHDs)
                .Include(h => h.Ban)
                .FirstOrDefaultAsync(h => h.MaHD == maHD && h.TrangThai == "chuathanhtoan");

            if (hoaDonGoc == null)
            {
                TempData["Error"] = "Hóa đơn không hợp lệ";
                return RedirectToAction("Index");
            }

            try
            {
                // Tạo hóa đơn mới
                var maND = SessionHelper.GetMaND(HttpContext.Session);
                if (maND == null)
                {
                    return RedirectToAction("Login", "Auth");
                }

                var hoaDonMoi = new HoaDon
                {
                    MaBan = hoaDonGoc.MaBan, // Cùng bàn
                    MaND = maND.Value,
                    NgayLap = DateTime.Now,
                    TongTien = 0,
                    TrangThai = "chuathanhtoan",
                    Daxacnhan = false
                };

                _context.Add(hoaDonMoi);
                await _context.SaveChangesAsync(); // Lưu để có MaHD

                // Chuyển các món được chọn sang hóa đơn mới
                decimal tongTienMoi = 0;

                foreach (var maSP in maSPs)
                {
                    var chiTiet = hoaDonGoc.ChiTietHDs.FirstOrDefault(c => c.MaSP == maSP);
                    if (chiTiet != null)
                    {
                        // Tạo chi tiết mới cho hóa đơn mới
                        var chiTietMoi = new ChiTietHD
                        {
                            MaHD = hoaDonMoi.MaHD,
                            MaSP = chiTiet.MaSP,
                            SoLuong = chiTiet.SoLuong,
                            DonGia = chiTiet.DonGia,
                            TrangThai = chiTiet.TrangThai
                        };
                        _context.ChiTietHDs.Add(chiTietMoi);
                        tongTienMoi += chiTiet.SoLuong * chiTiet.DonGia;

                        // Xóa chi tiết khỏi hóa đơn gốc
                        _context.ChiTietHDs.Remove(chiTiet);
                    }
                }

                // Tính lại tổng tiền
                hoaDonMoi.TongTien = tongTienMoi;
                hoaDonGoc.TongTien = await _context.ChiTietHDs
                    .Where(c => c.MaHD == maHD)
                    .SumAsync(c => c.SoLuong * c.DonGia);

            await _context.SaveChangesAsync();

            // Đồng bộ trạng thái bàn sau khi tách đơn
            await SyncBanTrangThai();

            TempData["Success"] = $"Đã tách hóa đơn. Hóa đơn mới: #{hoaDonMoi.MaHD}";
            return RedirectToAction("Details", new { id = maHD });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi tách đơn: " + ex.Message;
                return RedirectToAction("TachDon", new { id = maHD });
            }
        }

        // GET: HoaDon/XuatHoaDon - Xuất hóa đơn PDF/Excel
        public async Task<IActionResult> XuatHoaDon(int? id, string format = "pdf")
        {
            var notAuthorized = RedirectIfNotAuthorized("Thu ngân", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.NguoiDung)
                .Include(h => h.ChiTietHDs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id);

            if (hoaDon == null)
            {
                TempData["Error"] = "Hóa đơn không tồn tại";
                return RedirectToAction("Index");
            }

            // Tạo HTML cho hóa đơn
            var html = GenerateHoaDonHtml(hoaDon);

            if (format.ToLower() == "pdf")
            {
                // TODO: Implement PDF generation (có thể dùng iTextSharp, DinkToPdf, etc.)
                // Tạm thời trả về HTML
                return Content(html, "text/html");
            }
            else
            {
                // Excel export
                // TODO: Implement Excel export (có thể dùng EPPlus, ClosedXML, etc.)
                return Content(html, "text/html");
            }
        }

        private string GenerateHoaDonHtml(HoaDon hoaDon)
        {
            var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Hóa đơn #{hoaDon.MaHD}</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; }}
        .header {{ text-align: center; margin-bottom: 30px; }}
        .info {{ margin-bottom: 20px; }}
        table {{ width: 100%; border-collapse: collapse; margin-bottom: 20px; }}
        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
        th {{ background-color: #f2f2f2; }}
        .total {{ text-align: right; font-weight: bold; font-size: 18px; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>QUẢN LÝ CÀ PHÊ</h1>
        <h2>HÓA ĐƠN BÁN HÀNG</h2>
    </div>
    <div class='info'>
        <p><strong>Mã hóa đơn:</strong> #{hoaDon.MaHD}</p>
        <p><strong>Bàn:</strong> {hoaDon.Ban?.TenBan}</p>
        <p><strong>Người lập:</strong> {hoaDon.NguoiDung?.HoTen}</p>
        <p><strong>Ngày lập:</strong> {hoaDon.NgayLap.ToString("dd/MM/yyyy HH:mm")}</p>
    </div>
    <table>
        <thead>
            <tr>
                <th>STT</th>
                <th>Tên sản phẩm</th>
                <th>Số lượng</th>
                <th>Đơn giá</th>
                <th>Thành tiền</th>
            </tr>
        </thead>
        <tbody>";

            int stt = 1;
            foreach (var ct in hoaDon.ChiTietHDs)
            {
                html += $@"
            <tr>
                <td>{stt++}</td>
                <td>{ct.SanPham?.TenSP}</td>
                <td>{ct.SoLuong}</td>
                <td>{ct.DonGia.ToString("N0")} đ</td>
                <td>{(ct.SoLuong * ct.DonGia).ToString("N0")} đ</td>
            </tr>";
            }

            html += $@"
        </tbody>
        <tfoot>
            <tr>
                <td colspan='4' class='total'>TỔNG TIỀN:</td>
                <td class='total'>{hoaDon.TongTien.ToString("N0")} đ</td>
            </tr>
        </tfoot>
    </table>
    <div style='text-align: center; margin-top: 30px;'>
        <p>Cảm ơn quý khách!</p>
    </div>
</body>
</html>";

            return html;
        }
    }
}


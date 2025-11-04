using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Helpers;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class BanController : BaseController
    {
        private readonly MyDbContext _context;

        public BanController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Ban
        public async Task<IActionResult> Index()
        {
            // Chỉ Admin mới được quản lý bàn
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            // Đồng bộ trạng thái bàn trước khi hiển thị
            await SyncBanTrangThai();

            SetViewBagUserInfo();
            return View(await _context.Bans.ToListAsync());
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

        // GET: Ban/ChonBan - Trang chọn bàn cho Order và Admin (Thu ngân không được vào)
        public async Task<IActionResult> ChonBan()
        {
            // Chỉ Order và Admin được chọn bàn (Thu ngân không được vào)
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            // Đồng bộ trạng thái bàn trước khi hiển thị
            await SyncBanTrangThai();

            var bans = await _context.Bans.ToListAsync();
            var hoaDonsChuaThanhToan = await _context.HoaDons
                .Where(h => h.TrangThai == "chuathanhtoan")
                .ToListAsync();

            // Lấy hóa đơn chưa thanh toán cho mỗi bàn
            var banViewModels = new List<dynamic>();
            foreach (var ban in bans)
            {
                var hoaDonChuaThanhToan = hoaDonsChuaThanhToan.FirstOrDefault(h => h.MaBan == ban.MaBan);
                banViewModels.Add(new
                {
                    Ban = ban,
                    HoaDon = hoaDonChuaThanhToan
                });
            }

            ViewBag.BanViewModels = banViewModels;
            SetViewBagUserInfo();
            return View(bans);
        }

        // GET: Ban/Create
        public IActionResult Create()
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            SetViewBagUserInfo();
            return View();
        }

        // POST: Ban/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenBan,TrangThai")] Ban ban)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (ModelState.IsValid)
            {
                _context.Add(ban);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            SetViewBagUserInfo();
            return View(ban);
        }

        // GET: Ban/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var ban = await _context.Bans.FindAsync(id);
            if (ban == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(ban);
        }

        // POST: Ban/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBan,TenBan,TrangThai")] Ban ban)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id != ban.MaBan)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ban);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BanExists(ban.MaBan))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            SetViewBagUserInfo();
            return View(ban);
        }

        // GET: Ban/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var ban = await _context.Bans
                .FirstOrDefaultAsync(m => m.MaBan == id);
            if (ban == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(ban);
        }

        // POST: Ban/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var ban = await _context.Bans.FindAsync(id);
            if (ban != null)
            {
                // Kiểm tra xem có hóa đơn nào đang sử dụng bàn này không
                var hasHoaDons = await _context.HoaDons.AnyAsync(h => h.MaBan == id && h.TrangThai == "chuathanhtoan");
                if (hasHoaDons)
                {
                    TempData["Error"] = "Không thể xóa bàn này vì đang có hóa đơn chưa thanh toán";
                    return RedirectToAction(nameof(Index));
                }

                _context.Bans.Remove(ban);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Ban/GopBan - Trang gộp bàn (chỉ cho Order và Admin)
        public async Task<IActionResult> GopBan()
        {
            // Chỉ Order và Admin được gộp bàn
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            // Lấy danh sách bàn đang phục vụ (có hóa đơn chưa thanh toán)
            var bans = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "chuathanhtoan"))
                .Where(b => b.TrangThai == "dangphucvu")
                .ToListAsync();

            var banViewModels = new List<dynamic>();
            foreach (var ban in bans)
            {
                var hoaDon = ban.HoaDons.FirstOrDefault(h => h.TrangThai == "chuathanhtoan");
                if (hoaDon != null)
                {
                    banViewModels.Add(new
                    {
                        Ban = ban,
                        HoaDon = hoaDon
                    });
                }
            }

            ViewBag.BanViewModels = banViewModels;
            SetViewBagUserInfo();
            return View(bans);
        }

        // POST: Ban/GopBan - Thực hiện gộp bàn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GopBan(int maBan1, int maBan2)
        {
            // Chỉ Order và Admin được gộp bàn
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (maBan1 == maBan2)
            {
                TempData["Error"] = "Không thể gộp cùng một bàn";
                return RedirectToAction("GopBan");
            }

            var ban1 = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "chuathanhtoan"))
                    .ThenInclude(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(b => b.MaBan == maBan1);

            var ban2 = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "chuathanhtoan"))
                    .ThenInclude(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(b => b.MaBan == maBan2);

            if (ban1 == null || ban2 == null)
            {
                TempData["Error"] = "Bàn không tồn tại";
                return RedirectToAction("GopBan");
            }

            var hoaDon1 = ban1.HoaDons.FirstOrDefault(h => h.TrangThai == "chuathanhtoan");
            var hoaDon2 = ban2.HoaDons.FirstOrDefault(h => h.TrangThai == "chuathanhtoan");

            if (hoaDon1 == null)
            {
                TempData["Error"] = $"Bàn {ban1.TenBan} không có hóa đơn chưa thanh toán";
                return RedirectToAction("GopBan");
            }

            if (hoaDon2 == null)
            {
                TempData["Error"] = $"Bàn {ban2.TenBan} không có hóa đơn chưa thanh toán";
                return RedirectToAction("GopBan");
            }

            try
            {
                // Logic: Chỉ kiểm tra bàn gộp (ban2) - phải có TẤT CẢ món đã xong
                // Bàn gốc (ban1) thì sao cũng được (có thể có món đang chờ, đang pha, hoặc đã xong)
                var ban2CoMonChuaXong = hoaDon2.ChiTietHDs.Any(c => c.TrangThai != "daxong");

                // Bàn gộp (ban2) phải có TẤT CẢ món đã pha xong mới được gộp vào bàn gốc
                if (ban2CoMonChuaXong)
                {
                    var soMonChuaXong = hoaDon2.ChiTietHDs.Count(c => c.TrangThai != "daxong");
                    var soMonDaXong = hoaDon2.ChiTietHDs.Count(c => c.TrangThai == "daxong");
                    TempData["Error"] = $"Không thể gộp bàn. Bàn {ban2.TenBan} (bàn cần gộp) phải có tất cả món đã pha xong. " +
                                       $"Hiện tại có {soMonChuaXong} món chưa xong (có {soMonDaXong} món đã xong).";
                    return RedirectToAction("GopBan");
                }

                // Nếu đơn đã xác nhận, reset về chưa xác nhận để Order phải xác nhận lại
                bool canResetDaxacnhan = hoaDon1.Daxacnhan || hoaDon2.Daxacnhan;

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
                        // Cộng số lượng nếu đã có cùng sản phẩm
                        chiTietTonTai.SoLuong += ct.SoLuong;
                        // Giữ nguyên trạng thái của món trong hóa đơn 1 (ưu tiên trạng thái thấp hơn)
                        // Nếu món trong ban1 đang "dangcho" hoặc "dangpha", giữ nguyên
                        // Nếu cả 2 đều "daxong" thì cũng giữ "daxong"
                    }
                    else
                    {
                        // Tạo chi tiết mới cho hóa đơn 1
                        var chiTietMoi = new ChiTietHD
                        {
                            MaHD = hoaDon1.MaHD,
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
                    .Where(c => c.MaHD == hoaDon1.MaHD)
                    .SumAsync(c => c.SoLuong * c.DonGia);

                // Reset Daxacnhan nếu cần
                if (canResetDaxacnhan)
                {
                    hoaDon1.Daxacnhan = false;
                }

                // Cập nhật trạng thái bàn 2 về "trong"
                ban2.TrangThai = "trong";
                _context.Update(ban2);

                // Xóa hóa đơn 2
                _context.HoaDons.Remove(hoaDon2);

                await _context.SaveChangesAsync();

                // Đồng bộ trạng thái bàn sau khi gộp bàn
                await SyncBanTrangThai();

                TempData["Success"] = $"Đã gộp bàn {ban2.TenBan} vào bàn {ban1.TenBan}. Hóa đơn: #{hoaDon1.MaHD}";
                return RedirectToAction("ChonBan");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi gộp bàn: " + ex.Message;
                return RedirectToAction("GopBan");
            }
        }

        // GET: Ban/TachBan - Trang tách bàn
        public async Task<IActionResult> TachBan(int? id)
        {
            // Chỉ Order và Admin được tách bàn
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var ban = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "chuathanhtoan"))
                    .ThenInclude(h => h.ChiTietHDs)
                        .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(b => b.MaBan == id);

            if (ban == null)
            {
                TempData["Error"] = "Bàn không tồn tại";
                return RedirectToAction("ChonBan");
            }

            var hoaDon = ban.HoaDons.FirstOrDefault(h => h.TrangThai == "chuathanhtoan");
            if (hoaDon == null)
            {
                TempData["Error"] = "Bàn này không có hóa đơn chưa thanh toán";
                return RedirectToAction("ChonBan");
            }

            // Lấy danh sách bàn trống để chọn bàn đích
            var banTrong = await _context.Bans
                .Where(b => b.TrangThai == "trong" && b.MaBan != id)
                .ToListAsync();

            ViewBag.Ban = ban;
            ViewBag.HoaDon = hoaDon;
            ViewBag.BanTrong = banTrong;
            SetViewBagUserInfo();
            return View(hoaDon);
        }

        // POST: Ban/TachBan - Thực hiện tách bàn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TachBan(int maBanGoc, int maBanDich, List<int> maSPs)
        {
            // Chỉ Order và Admin được tách bàn
            var notAuthorized = RedirectIfNotAuthorized("Order", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (maSPs == null || !maSPs.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một món để tách";
                return RedirectToAction("TachBan", new { id = maBanGoc });
            }

            var banGoc = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "chuathanhtoan"))
                    .ThenInclude(h => h.ChiTietHDs)
                .FirstOrDefaultAsync(b => b.MaBan == maBanGoc);

            var banDich = await _context.Bans.FirstOrDefaultAsync(b => b.MaBan == maBanDich);

            if (banGoc == null || banDich == null)
            {
                TempData["Error"] = "Bàn không hợp lệ";
                return RedirectToAction("ChonBan");
            }

            if (banDich.TrangThai != "trong")
            {
                TempData["Error"] = $"Bàn {banDich.TenBan} đang được sử dụng. Vui lòng chọn bàn trống khác.";
                return RedirectToAction("TachBan", new { id = maBanGoc });
            }

            var hoaDonGoc = banGoc.HoaDons.FirstOrDefault(h => h.TrangThai == "chuathanhtoan");
            if (hoaDonGoc == null)
            {
                TempData["Error"] = "Bàn gốc không có hóa đơn chưa thanh toán";
                return RedirectToAction("ChonBan");
            }

            try
            {
                // Kiểm tra: Không cho phép tách nếu có món đang pha (dangpha) trong các món được chọn
                var monDangPha = hoaDonGoc.ChiTietHDs
                    .Where(c => maSPs.Contains(c.MaSP) && c.TrangThai == "dangpha")
                    .ToList();
                if (monDangPha.Any())
                {
                    TempData["Error"] = "Không thể tách các món đang được pha chế thực hiện.";
                    return RedirectToAction("TachBan", new { id = maBanGoc });
                }

                var maND = SessionHelper.GetMaND(HttpContext.Session);
                if (maND == null)
                {
                    return RedirectToAction("Login", "Auth");
                }

                // Tạo hóa đơn mới cho bàn đích
                var hoaDonMoi = new HoaDon
                {
                    MaBan = maBanDich,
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
                bool coMonChuyen = false;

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
                        coMonChuyen = true;

                        // Xóa chi tiết khỏi hóa đơn gốc
                        _context.ChiTietHDs.Remove(chiTiet);
                    }
                }

                if (!coMonChuyen)
                {
                    // Xóa hóa đơn mới nếu không có món nào được chuyển
                    _context.HoaDons.Remove(hoaDonMoi);
                    await _context.SaveChangesAsync();
                    TempData["Error"] = "Không có món nào được tách";
                    return RedirectToAction("TachBan", new { id = maBanGoc });
                }

                // Tính lại tổng tiền
                hoaDonMoi.TongTien = tongTienMoi;
                hoaDonGoc.TongTien = await _context.ChiTietHDs
                    .Where(c => c.MaHD == hoaDonGoc.MaHD)
                    .SumAsync(c => c.SoLuong * c.DonGia);

                // Cập nhật trạng thái bàn
                banDich.TrangThai = "dangphucvu";
                _context.Update(banDich);

                // Nếu hóa đơn gốc hết món, cập nhật trạng thái bàn gốc về "trong"
                if (!hoaDonGoc.ChiTietHDs.Any())
                {
                    banGoc.TrangThai = "trong";
                    _context.Remove(hoaDonGoc);
                }
                else
                {
                    // Nếu đơn gốc đã xác nhận, reset về chưa xác nhận để Order phải xác nhận lại
                    if (hoaDonGoc.Daxacnhan)
                    {
                        hoaDonGoc.Daxacnhan = false;
                    }
                }

                await _context.SaveChangesAsync();

                // Đồng bộ trạng thái bàn sau khi tách bàn
                await SyncBanTrangThai();

                TempData["Success"] = $"Đã tách bàn. Bàn {banDich.TenBan} có hóa đơn mới: #{hoaDonMoi.MaHD}";
                return RedirectToAction("ChonBan");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi tách bàn: " + ex.Message;
                return RedirectToAction("TachBan", new { id = maBanGoc });
            }
        }

        private bool BanExists(int id)
        {
            return _context.Bans.Any(e => e.MaBan == id);
        }
    }
}


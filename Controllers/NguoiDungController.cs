using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class NguoiDungController : BaseController
    {
        private readonly MyDbContext _context;

        public NguoiDungController(MyDbContext context)
        {
            _context = context;
        }

        // GET: NguoiDung
        public async Task<IActionResult> Index()
        {
            // Chỉ Admin được quản lý nhân viên
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var nguoiDungs = await _context.NguoiDungs
                .Include(n => n.ChucVu)
                .ToListAsync();
            SetViewBagUserInfo();
            return View(nguoiDungs);
        }

        // GET: NguoiDung/Create
        public async Task<IActionResult> Create()
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            ViewData["MaCV"] = new SelectList(await _context.ChucVus.ToListAsync(), "MaCV", "TenCV");
            SetViewBagUserInfo();
            return View();
        }

        // POST: NguoiDung/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenDangNhap,MatKhau,HoTen,MaCV,TrangThai")] NguoiDung nguoiDung)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (ModelState.IsValid)
            {
                // Kiểm tra tên đăng nhập đã tồn tại chưa
                var exists = await _context.NguoiDungs.AnyAsync(n => n.TenDangNhap == nguoiDung.TenDangNhap);
                if (exists)
                {
                    ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại");
                    ViewData["MaCV"] = new SelectList(await _context.ChucVus.ToListAsync(), "MaCV", "TenCV", nguoiDung.MaCV);
                    SetViewBagUserInfo();
                    return View(nguoiDung);
                }

                _context.Add(nguoiDung);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaCV"] = new SelectList(await _context.ChucVus.ToListAsync(), "MaCV", "TenCV", nguoiDung.MaCV);
            SetViewBagUserInfo();
            return View(nguoiDung);
        }

        // GET: NguoiDung/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null)
            {
                return NotFound();
            }
            ViewData["MaCV"] = new SelectList(await _context.ChucVus.ToListAsync(), "MaCV", "TenCV", nguoiDung.MaCV);
            SetViewBagUserInfo();
            return View(nguoiDung);
        }

        // POST: NguoiDung/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string tenDangNhap, string? matKhau, string hoTen, int maCV, string trangThai)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id <= 0)
            {
                return NotFound();
            }

            // Kiểm tra validation thủ công
            if (string.IsNullOrWhiteSpace(hoTen) || maCV <= 0 || string.IsNullOrWhiteSpace(trangThai))
            {
                ModelState.AddModelError("", "Vui lòng điền đầy đủ thông tin");
                ViewData["MaCV"] = new SelectList(await _context.ChucVus.ToListAsync(), "MaCV", "TenCV", maCV);
                SetViewBagUserInfo();
                var nguoiDungForView = await _context.NguoiDungs.FindAsync(id);
                if (nguoiDungForView != null)
                {
                    nguoiDungForView.HoTen = hoTen;
                    nguoiDungForView.MaCV = maCV;
                    nguoiDungForView.TrangThai = trangThai;
                }
                return View(nguoiDungForView);
            }

            try
            {
                // Lấy thông tin nhân viên hiện tại
                var existingNguoiDung = await _context.NguoiDungs.FindAsync(id);
                if (existingNguoiDung == null)
                {
                    return NotFound();
                }

                // Cập nhật thông tin
                existingNguoiDung.HoTen = hoTen;
                existingNguoiDung.MaCV = maCV;
                existingNguoiDung.TrangThai = trangThai;
                
                // Chỉ cập nhật mật khẩu nếu có nhập mới
                if (!string.IsNullOrWhiteSpace(matKhau))
                {
                    existingNguoiDung.MatKhau = matKhau;
                }

                _context.Update(existingNguoiDung);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NguoiDungExists(id))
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

        // GET: NguoiDung/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var nguoiDung = await _context.NguoiDungs
                .Include(n => n.ChucVu)
                .FirstOrDefaultAsync(m => m.MaND == id);
            if (nguoiDung == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(nguoiDung);
        }

        // POST: NguoiDung/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung != null)
            {
                // Kiểm tra xem có hóa đơn nào đang sử dụng nhân viên này không
                var hasHoaDons = await _context.HoaDons.AnyAsync(h => h.MaND == id);
                if (hasHoaDons)
                {
                    TempData["Error"] = "Không thể xóa nhân viên này vì đang có hóa đơn liên quan";
                    return RedirectToAction(nameof(Index));
                }

                _context.NguoiDungs.Remove(nguoiDung);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool NguoiDungExists(int id)
        {
            return _context.NguoiDungs.Any(e => e.MaND == id);
        }
    }
}


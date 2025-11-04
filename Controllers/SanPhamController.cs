using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Helpers;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class SanPhamController : BaseController
    {
        private readonly MyDbContext _context;

        public SanPhamController(MyDbContext context)
        {
            _context = context;
        }

        // GET: SanPham
        public async Task<IActionResult> Index()
        {
            // Tất cả người dùng đã đăng nhập đều có thể xem sản phẩm
            var sanPhams = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .ToListAsync();
            SetViewBagUserInfo();
            return View(sanPhams);
        }

        // GET: SanPham/Create
        public async Task<IActionResult> Create()
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            ViewData["MaDM"] = new SelectList(await _context.DanhMucs.ToListAsync(), "MaDM", "TenDM");
            SetViewBagUserInfo();
            return View();
        }

        // POST: SanPham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenSP,MaDM,Gia,TrangThai")] SanPham sanPham)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (ModelState.IsValid)
            {
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaDM"] = new SelectList(await _context.DanhMucs.ToListAsync(), "MaDM", "TenDM", sanPham.MaDM);
            SetViewBagUserInfo();
            return View(sanPham);
        }

        // GET: SanPham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            // Admin có thể sửa tất cả, Pha chế chỉ có thể sửa trạng thái
            var notAuthorized = RedirectIfNotAuthorized("Admin", "Pha chế");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền: Pha chế chỉ được sửa trạng thái
            var tenCV = SessionHelper.GetTenCV(HttpContext.Session);
            var isPhaChe = !string.IsNullOrEmpty(tenCV) && 
                           (tenCV.Trim().Equals("Pha chế", StringComparison.OrdinalIgnoreCase) ||
                            tenCV.Trim().Equals("pha che", StringComparison.OrdinalIgnoreCase));

            if (isPhaChe)
            {
                // Pha chế chỉ được sửa trạng thái, redirect đến action EditTrangThai
                return RedirectToAction("EditTrangThai", new { id = id });
            }

            ViewData["MaDM"] = new SelectList(await _context.DanhMucs.ToListAsync(), "MaDM", "TenDM", sanPham.MaDM);
            SetViewBagUserInfo();
            return View(sanPham);
        }

        // POST: SanPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaSP,TenSP,MaDM,Gia,TrangThai")] SanPham sanPham)
        {
            // Chỉ Admin được sửa tất cả thông tin
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id != sanPham.MaSP)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật sản phẩm thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.MaSP))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaDM"] = new SelectList(await _context.DanhMucs.ToListAsync(), "MaDM", "TenDM", sanPham.MaDM);
            SetViewBagUserInfo();
            return View(sanPham);
        }

        // GET: SanPham/EditTrangThai/5 - Chỉ cho Pha chế sửa trạng thái
        public async Task<IActionResult> EditTrangThai(int? id)
        {
            // Chỉ Pha chế và Admin được sửa trạng thái
            var notAuthorized = RedirectIfNotAuthorized("Pha chế", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(s => s.MaSP == id);
            if (sanPham == null)
            {
                return NotFound();
            }

            SetViewBagUserInfo();
            return View(sanPham);
        }

        // POST: SanPham/EditTrangThai/5 - Chỉ cập nhật trạng thái
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrangThai(int id, string trangThai)
        {
            // Chỉ Pha chế và Admin được sửa trạng thái
            var notAuthorized = RedirectIfNotAuthorized("Pha chế", "Admin");
            if (notAuthorized != null) return notAuthorized;

            if (string.IsNullOrEmpty(trangThai) || (trangThai != "conhang" && trangThai != "hethang"))
            {
                TempData["Error"] = "Trạng thái không hợp lệ";
                return RedirectToAction("EditTrangThai", new { id = id });
            }

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }

            try
            {
                sanPham.TrangThai = trangThai;
                _context.Update(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật trạng thái sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SanPhamExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // GET: SanPham/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(m => m.MaSP == id);
            if (sanPham == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(sanPham);
        }

        // POST: SanPham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                // Kiểm tra xem có chi tiết hóa đơn nào đang sử dụng sản phẩm này không
                var hasChiTietHD = await _context.ChiTietHDs.AnyAsync(c => c.MaSP == id);
                if (hasChiTietHD)
                {
                    TempData["Error"] = "Không thể xóa sản phẩm này vì đang có hóa đơn liên quan";
                    return RedirectToAction(nameof(Index));
                }

                _context.SanPhams.Remove(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa sản phẩm thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.MaSP == id);
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class DanhMucController : BaseController
    {
        private readonly MyDbContext _context;

        public DanhMucController(MyDbContext context)
        {
            _context = context;
        }

        // GET: DanhMuc
        public async Task<IActionResult> Index()
        {
            // Chỉ Admin mới được xem danh sách danh mục để quản lý
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            SetViewBagUserInfo();
            return View(await _context.DanhMucs.ToListAsync());
        }

        // GET: DanhMuc/Create
        public IActionResult Create()
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            SetViewBagUserInfo();
            return View();
        }

        // POST: DanhMuc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenDM")] DanhMuc danhMuc)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (ModelState.IsValid)
            {
                _context.Add(danhMuc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            SetViewBagUserInfo();
            return View(danhMuc);
        }

        // GET: DanhMuc/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(danhMuc);
        }

        // POST: DanhMuc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDM,TenDM")] DanhMuc danhMuc)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id != danhMuc.MaDM)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMuc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhMucExists(danhMuc.MaDM))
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
            return View(danhMuc);
        }

        // GET: DanhMuc/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var danhMuc = await _context.DanhMucs
                .FirstOrDefaultAsync(m => m.MaDM == id);
            if (danhMuc == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(danhMuc);
        }

        // POST: DanhMuc/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc != null)
            {
                // Kiểm tra xem có sản phẩm nào đang sử dụng danh mục này không
                var hasProducts = await _context.SanPhams.AnyAsync(s => s.MaDM == id);
                if (hasProducts)
                {
                    TempData["Error"] = "Không thể xóa danh mục này vì đang có sản phẩm sử dụng";
                    return RedirectToAction(nameof(Index));
                }

                _context.DanhMucs.Remove(danhMuc);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DanhMucExists(int id)
        {
            return _context.DanhMucs.Any(e => e.MaDM == id);
        }
    }
}


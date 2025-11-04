using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Controllers
{
    public class ChucVuController : BaseController
    {
        private readonly MyDbContext _context;

        public ChucVuController(MyDbContext context)
        {
            _context = context;
        }

        // GET: ChucVu
        public async Task<IActionResult> Index()
        {
            // Chỉ Admin được quản lý chức vụ
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            SetViewBagUserInfo();
            return View(await _context.ChucVus.ToListAsync());
        }

        // GET: ChucVu/Create
        public IActionResult Create()
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            SetViewBagUserInfo();
            return View();
        }

        // POST: ChucVu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenCV,Mota")] ChucVu chucVu)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (ModelState.IsValid)
            {
                _context.Add(chucVu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            SetViewBagUserInfo();
            return View(chucVu);
        }

        // GET: ChucVu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var chucVu = await _context.ChucVus.FindAsync(id);
            if (chucVu == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(chucVu);
        }

        // POST: ChucVu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaCV,TenCV,Mota")] ChucVu chucVu)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id != chucVu.MaCV)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chucVu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChucVuExists(chucVu.MaCV))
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
            return View(chucVu);
        }

        // GET: ChucVu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            if (id == null)
            {
                return NotFound();
            }

            var chucVu = await _context.ChucVus
                .FirstOrDefaultAsync(m => m.MaCV == id);
            if (chucVu == null)
            {
                return NotFound();
            }
            SetViewBagUserInfo();
            return View(chucVu);
        }

        // POST: ChucVu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notAuthorized = RedirectIfNotAuthorized("Admin");
            if (notAuthorized != null) return notAuthorized;

            var chucVu = await _context.ChucVus.FindAsync(id);
            if (chucVu != null)
            {
                // Kiểm tra xem có nhân viên nào đang sử dụng chức vụ này không
                var hasNguoiDungs = await _context.NguoiDungs.AnyAsync(n => n.MaCV == id);
                if (hasNguoiDungs)
                {
                    TempData["Error"] = "Không thể xóa chức vụ này vì đang có nhân viên sử dụng";
                    return RedirectToAction(nameof(Index));
                }

                _context.ChucVus.Remove(chucVu);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ChucVuExists(int id)
        {
            return _context.ChucVus.Any(e => e.MaCV == id);
        }
    }
}


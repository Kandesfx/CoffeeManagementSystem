using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuanLyCaPheMVC.Helpers;

namespace QuanLyCaPheMVC.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Kiểm tra đăng nhập cho tất cả các action (trừ AuthController)
            if (this.GetType().Name != "AuthController")
            {
                if (!SessionHelper.IsLoggedIn(HttpContext.Session))
                {
                    context.Result = RedirectToAction("Login", "Auth");
                    return;
                }
                
                // Set ViewBag cho tất cả các view (bao gồm _Layout)
                SetViewBagUserInfo();
            }

            base.OnActionExecuting(context);
        }

        protected void SetViewBagUserInfo()
        {
            ViewBag.MaND = SessionHelper.GetMaND(HttpContext.Session);
            ViewBag.TenDangNhap = SessionHelper.GetTenDangNhap(HttpContext.Session);
            ViewBag.HoTen = SessionHelper.GetHoTen(HttpContext.Session);
            ViewBag.MaCV = SessionHelper.GetMaCV(HttpContext.Session);
            ViewBag.TenCV = SessionHelper.GetTenCV(HttpContext.Session);
        }

        // Kiểm tra quyền truy cập
        protected bool HasRole(params string[] roles)
        {
            return SessionHelper.HasRole(HttpContext.Session, roles);
        }

        // Redirect nếu không có quyền
        protected IActionResult RedirectIfNotAuthorized(params string[] allowedRoles)
        {
            // Admin luôn có quyền (match với database: "admin" hoặc "Admin")
            var tenCV = SessionHelper.GetTenCV(HttpContext.Session);
            if (!string.IsNullOrEmpty(tenCV))
            {
                var tenCVLower = tenCV.Trim().ToLower();
                if (tenCVLower == "admin" || tenCVLower == "Admin")
                {
                    return null!;
                }
            }
            
            if (!HasRole(allowedRoles))
            {
                TempData["Error"] = "Bạn không có quyền truy cập trang này";
                return RedirectToAction("Index", "SanPham");
            }
            return null!;
        }
    }
}


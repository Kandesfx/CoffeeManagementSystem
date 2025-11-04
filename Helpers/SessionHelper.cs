using System.Linq;

namespace QuanLyCaPheMVC.Helpers
{
    public static class SessionHelper
    {
        public static void SetUserSession(ISession session, int maND, string tenDangNhap, string hoTen, int maCV, string tenCV)
        {
            session.SetInt32("MaND", maND);
            session.SetString("TenDangNhap", tenDangNhap);
            session.SetString("HoTen", hoTen);
            session.SetInt32("MaCV", maCV);
            session.SetString("TenCV", tenCV);
        }

        public static bool IsLoggedIn(ISession session)
        {
            return session.GetInt32("MaND") != null;
        }

        public static int? GetMaND(ISession session)
        {
            return session.GetInt32("MaND");
        }

        public static string? GetTenDangNhap(ISession session)
        {
            return session.GetString("TenDangNhap");
        }

        public static string? GetHoTen(ISession session)
        {
            return session.GetString("HoTen");
        }

        public static int? GetMaCV(ISession session)
        {
            return session.GetInt32("MaCV");
        }

        public static string? GetTenCV(ISession session)
        {
            return session.GetString("TenCV");
        }

        // Hàm kiểm tra quyền
        public static bool HasRole(ISession session, params string[] roles)
        {
            var tenCV = GetTenCV(session);
            if (string.IsNullOrEmpty(tenCV)) return false;
            
            // Trim và normalize
            tenCV = tenCV.Trim();
            
            // Admin luôn có quyền truy cập mọi thứ (match với database: "admin" hoặc "Admin")
            if (tenCV.Equals("admin", StringComparison.OrdinalIgnoreCase) || 
                tenCV.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            // So sánh không phân biệt hoa thường và normalize
            // Database: "thu ngan", "order", "pha che"
            // Display: "Thu ngân", "Order", "Pha chế"
            foreach (var role in roles)
            {
                var roleNormalized = role?.Trim() ?? "";
                var tenCVLower = tenCV.ToLower();
                
                // Match trực tiếp
                if (tenCVLower.Equals(roleNormalized.ToLower()))
                    return true;
                
                // Match với các biến thể
                if ((tenCVLower == "thu ngan" && roleNormalized.Equals("Thu ngân", StringComparison.OrdinalIgnoreCase)) ||
                    (tenCVLower == "pha che" && roleNormalized.Equals("Pha chế", StringComparison.OrdinalIgnoreCase)) ||
                    (tenCVLower == "order" && roleNormalized.Equals("Order", StringComparison.OrdinalIgnoreCase)) ||
                    (tenCVLower == "admin" && roleNormalized.Equals("Admin", StringComparison.OrdinalIgnoreCase)))
                    return true;
            }
            
            return false;
        }

        public static void ClearSession(ISession session)
        {
            session.Clear();
        }
    }
}


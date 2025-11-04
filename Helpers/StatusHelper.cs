namespace QuanLyCaPheMVC.Helpers
{
    public static class StatusHelper
    {
        // Chuyển đổi trạng thái bàn từ database sang hiển thị
        public static string GetBanTrangThaiDisplay(string trangThai)
        {
            return trangThai switch
            {
                "trong" => "Trống",
                "dangphucvu" => "Đang phục vụ",
                "dadat" => "Đã đặt",
                _ => trangThai
            };
        }

        // Chuyển đổi trạng thái bàn từ hiển thị sang database
        public static string GetBanTrangThaiDb(string display)
        {
            return display switch
            {
                "Trống" => "trong",
                "Đang phục vụ" => "dangphucvu",
                "Đã đặt" => "dadat",
                _ => display.ToLower()
            };
        }

        // Chuyển đổi trạng thái hóa đơn từ database sang hiển thị
        public static string GetHoaDonTrangThaiDisplay(string trangThai)
        {
            return trangThai switch
            {
                "chuathanhtoan" => "Chưa thanh toán",
                "dathanhtoan" => "Đã thanh toán",
                _ => trangThai
            };
        }

        // Chuyển đổi trạng thái hóa đơn từ hiển thị sang database
        public static string GetHoaDonTrangThaiDb(string display)
        {
            return display switch
            {
                "Chưa thanh toán" => "chuathanhtoan",
                "Đã thanh toán" => "dathanhtoan",
                _ => display.ToLower().Replace(" ", "")
            };
        }

        // Chuyển đổi tên chức vụ từ database sang hiển thị
        public static string GetChucVuDisplay(string tenCV)
        {
            if (string.IsNullOrEmpty(tenCV)) return tenCV;
            
            return tenCV.ToLower() switch
            {
                "admin" => "Admin",
                "thu ngan" => "Thu ngân",
                "order" => "Order",
                "pha che" => "Pha chế",
                _ => tenCV
            };
        }

        // Chuyển đổi tên chức vụ từ hiển thị sang database
        public static string GetChucVuDb(string display)
        {
            if (string.IsNullOrEmpty(display)) return display;
            
            return display switch
            {
                "Admin" => "admin",
                "Thu ngân" => "thu ngan",
                "Order" => "order",
                "Pha chế" => "pha che",
                _ => display.ToLower()
            };
        }

        // Chuyển đổi trạng thái chi tiết hóa đơn từ database sang hiển thị
        public static string GetChiTietHDTrangThaiDisplay(string dbStatus)
        {
            return dbStatus.ToLower() switch
            {
                "dangcho" => "Đang chờ",
                "dangpha" => "Đang pha",
                "daxong" => "Đã xong",
                _ => dbStatus
            };
        }

        // Chuyển đổi trạng thái sản phẩm từ database sang hiển thị
        public static string GetSanPhamTrangThaiDisplay(string dbStatus)
        {
            return dbStatus.ToLower() switch
            {
                "conhang" => "Còn hàng",
                "hethang" => "Hết hàng",
                _ => dbStatus
            };
        }

        // Chuyển đổi trạng thái sản phẩm từ hiển thị sang database
        public static string GetSanPhamTrangThaiDb(string display)
        {
            return display switch
            {
                "Còn hàng" => "conhang",
                "Hết hàng" => "hethang",
                _ => display.ToLower().Replace(" ", "")
            };
        }
    }
}


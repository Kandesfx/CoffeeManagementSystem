namespace QuanLyCaPheMVC.Models
{
    public class PhaCheViewModel
    {
        public string SanPham { get; set; } = string.Empty;
        public int MaSP { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int MaBan { get; set; }
        public string TrangThai { get; set; } = "dangcho";
        public int TongSoLuong { get; set; }
        public List<ChiTietHD> ChiTiets { get; set; } = new List<ChiTietHD>();
    }
}


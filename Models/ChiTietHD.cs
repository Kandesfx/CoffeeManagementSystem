using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCaPheMVC.Models
{
    public class ChiTietHD
    {
        [Key]
        [Column(Order = 0)]
        [Required]
        [Display(Name = "Hóa đơn")]
        public int MaHD { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon? HoaDon { get; set; }

        [Key]
        [Column(Order = 1)]
        [Required]
        [Display(Name = "Sản phẩm")]
        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Đơn giá")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "dangcho"; // dangcho, dangpha, daxong
    }
}


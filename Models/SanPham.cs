using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCaPheMVC.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Display(Name = "Danh mục")]
        public int MaDM { get; set; }

        [ForeignKey("MaDM")]
        public DanhMuc? DanhMuc { get; set; }

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "conhang"; // conhang, hethang

        public ICollection<ChiTietHD> ChiTietHDs { get; set; } = new List<ChiTietHD>();
    }
}


using System.ComponentModel.DataAnnotations;

namespace QuanLyCaPheMVC.Models
{
    public class DanhMuc
    {
        [Key]
        public int MaDM { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [Display(Name = "Tên danh mục")]
        public string TenDM { get; set; } = string.Empty;

        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}


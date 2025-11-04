using System.ComponentModel.DataAnnotations;

namespace QuanLyCaPheMVC.Models
{
    public class NguyenLieu
    {
        [Key]
        public int MaNL { get; set; }

        [Required(ErrorMessage = "Tên nguyên liệu không được để trống")]
        [Display(Name = "Tên nguyên liệu")]
        public string TenNL { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số lượng tồn không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Số lượng tồn phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng tồn")]
        public double SoLuongTon { get; set; }

        [Required(ErrorMessage = "Đơn vị không được để trống")]
        [Display(Name = "Đơn vị")]
        public string DonVi { get; set; } = string.Empty; // kg, lít, gói, ...
    }
}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCaPheMVC.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaND { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chức vụ không được để trống")]
        [Display(Name = "Chức vụ")]
        public int MaCV { get; set; }

        [ForeignKey("MaCV")]
        public ChucVu? ChucVu { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "hoatdong"; // hoatdong, khoa

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}


using System.ComponentModel.DataAnnotations;

namespace QuanLyCaPheMVC.Models
{
    public class ChucVu
    {
        [Key]
        public int MaCV { get; set; }

        [Required(ErrorMessage = "Tên chức vụ không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên chức vụ")]
        public string TenCV { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? Mota { get; set; }

        public ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
    }
}


using System.ComponentModel.DataAnnotations;

namespace QuanLyCaPheMVC.Models
{
    public class Ban
    {
        [Key]
        public int MaBan { get; set; }

        [Required(ErrorMessage = "Tên bàn không được để trống")]
        [Display(Name = "Tên bàn")]
        public string TenBan { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "trong"; // trong, dangphucvu, dadat

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}


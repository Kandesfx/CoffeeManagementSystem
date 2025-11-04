using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCaPheMVC.Models
{
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        [Required]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        [ForeignKey("MaBan")]
        public Ban? Ban { get; set; }

        [Required]
        [Display(Name = "Người dùng")]
        public int MaND { get; set; }

        [ForeignKey("MaND")]
        public NguoiDung? NguoiDung { get; set; }

        [Display(Name = "Ngày lập")]
        [DataType(DataType.DateTime)]
        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "chuathanhtoan"; // chuathanhtoan, dathanhtoan

        [Display(Name = "Đã xác nhận")]
        public bool Daxacnhan { get; set; } = false; // Đã xác nhận để pha chế nhận làm

        public ICollection<ChiTietHD> ChiTietHDs { get; set; } = new List<ChiTietHD>();
    }
}


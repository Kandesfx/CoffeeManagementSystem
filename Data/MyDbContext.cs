using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Models;

namespace QuanLyCaPheMVC.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<Ban> Bans { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHD> ChiTietHDs { get; set; }
        public DbSet<NguyenLieu> NguyenLieus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Đặt tên bảng thành chữ thường
            modelBuilder.Entity<ChucVu>().ToTable("chucvu");
            modelBuilder.Entity<NguoiDung>().ToTable("nguoidung");
            modelBuilder.Entity<DanhMuc>().ToTable("danhmuc");
            modelBuilder.Entity<SanPham>().ToTable("sanpham");
            modelBuilder.Entity<Ban>().ToTable("ban");
            modelBuilder.Entity<HoaDon>().ToTable("hoadon");
            modelBuilder.Entity<ChiTietHD>().ToTable("chitiethd");
            modelBuilder.Entity<NguyenLieu>().ToTable("nguyenlieu");

            // Cấu hình quan hệ
            modelBuilder.Entity<NguoiDung>()
                .HasOne(n => n.ChucVu)
                .WithMany(c => c.NguoiDungs)
                .HasForeignKey(n => n.MaCV)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ
            modelBuilder.Entity<SanPham>()
                .HasOne(s => s.DanhMuc)
                .WithMany(d => d.SanPhams)
                .HasForeignKey(s => s.MaDM)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDon>()
                .HasOne(h => h.Ban)
                .WithMany(b => b.HoaDons)
                .HasForeignKey(h => h.MaBan)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDon>()
                .HasOne(h => h.NguoiDung)
                .WithMany(n => n.HoaDons)
                .HasForeignKey(h => h.MaND)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình composite key cho ChiTietHD
            modelBuilder.Entity<ChiTietHD>()
                .HasKey(c => new { c.MaHD, c.MaSP });

            modelBuilder.Entity<ChiTietHD>()
                .HasOne(c => c.HoaDon)
                .WithMany(h => h.ChiTietHDs)
                .HasForeignKey(c => c.MaHD)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietHD>()
                .HasOne(c => c.SanPham)
                .WithMany(s => s.ChiTietHDs)
                .HasForeignKey(c => c.MaSP)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình Daxacnhan cho HoaDon (MySQL BOOLEAN)
            modelBuilder.Entity<HoaDon>()
                .Property(h => h.Daxacnhan)
                .HasDefaultValue(false);
        }
    }
}


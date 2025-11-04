using Microsoft.EntityFrameworkCore;
using QuanLyCaPheMVC.Data;
using QuanLyCaPheMVC.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cấu hình MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21))));

var app = builder.Build();

// Tạo database và seed dữ liệu mẫu
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    try
    {
        // Tạo database nếu chưa tồn tại
        dbContext.Database.EnsureCreated();
        SeedData(dbContext);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi tạo database hoặc seed dữ liệu");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();

// Hàm seed dữ liệu
void SeedData(MyDbContext context)
{
    // Seed Chức vụ (match với SQL: admin, thu ngan, order, pha che)
    if (!context.ChucVus.Any())
    {
        var chucVus = new List<ChucVu>
        {
            new ChucVu { TenCV = "admin", Mota = "Toàn quyền hệ thống" },
            new ChucVu { TenCV = "thu ngan", Mota = "Thực hiện thanh toán, quản lý hóa đơn" },
            new ChucVu { TenCV = "order", Mota = "Phục vụ, tạo đơn hàng, chọn bàn" },
            new ChucVu { TenCV = "pha che", Mota = "Xem danh sách món để pha chế" }
        };
        context.ChucVus.AddRange(chucVus);
        context.SaveChanges();
    }

    // Kiểm tra xem đã có người dùng chưa
    if (context.NguoiDungs.Any()) return;

    // Seed Người dùng (MaCV: 1=admin, 2=thu ngan, 3=order, 4=pha che)
    var nguoiDungs = new List<NguoiDung>
    {
        new NguoiDung { TenDangNhap = "admin", MatKhau = "123456", HoTen = "Quản trị viên", MaCV = 1, TrangThai = "hoatdong" },
        new NguoiDung { TenDangNhap = "thungan1", MatKhau = "123456", HoTen = "Thu ngân A", MaCV = 2, TrangThai = "hoatdong" },
        new NguoiDung { TenDangNhap = "order1", MatKhau = "123456", HoTen = "Nhân viên Order", MaCV = 3, TrangThai = "hoatdong" },
        new NguoiDung { TenDangNhap = "phache1", MatKhau = "123456", HoTen = "Nhân viên Pha chế", MaCV = 4, TrangThai = "hoatdong" }
    };
    context.NguoiDungs.AddRange(nguoiDungs);
    context.SaveChanges();

    // Seed Danh mục
    var danhMucs = new List<DanhMuc>
    {
        new DanhMuc { TenDM = "Cà phê" },
        new DanhMuc { TenDM = "Trà" },
        new DanhMuc { TenDM = "Nước ép" },
        new DanhMuc { TenDM = "Bánh ngọt" }
    };
    context.DanhMucs.AddRange(danhMucs);
    context.SaveChanges();

    // Seed Sản phẩm
    var sanPhams = new List<SanPham>
    {
        new SanPham { TenSP = "Cà phê đen", MaDM = 1, Gia = 25000, TrangThai = "conhang" },
        new SanPham { TenSP = "Cà phê sữa", MaDM = 1, Gia = 30000, TrangThai = "conhang" },
        new SanPham { TenSP = "Cappuccino", MaDM = 1, Gia = 45000, TrangThai = "conhang" },
        new SanPham { TenSP = "Trà đá", MaDM = 2, Gia = 15000, TrangThai = "conhang" },
        new SanPham { TenSP = "Trà sữa", MaDM = 2, Gia = 35000, TrangThai = "conhang" },
        new SanPham { TenSP = "Nước cam ép", MaDM = 3, Gia = 40000, TrangThai = "conhang" },
        new SanPham { TenSP = "Bánh mì", MaDM = 4, Gia = 20000, TrangThai = "conhang" }
    };
    context.SanPhams.AddRange(sanPhams);
    context.SaveChanges();

    // Seed Bàn (trangthai: trong, dangphucvu, dadat)
    var bans = new List<Ban>
    {
        new Ban { TenBan = "Bàn 1", TrangThai = "trong" },
        new Ban { TenBan = "Bàn 2", TrangThai = "trong" },
        new Ban { TenBan = "Bàn 3", TrangThai = "trong" },
        new Ban { TenBan = "Bàn 4", TrangThai = "trong" },
        new Ban { TenBan = "Bàn 5", TrangThai = "trong" }
    };
    context.Bans.AddRange(bans);
    context.SaveChanges();
}

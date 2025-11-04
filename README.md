# Hệ Thống Quản Lý Quán Cà Phê

Hệ thống quản lý quán cà phê được xây dựng bằng **ASP.NET Core MVC (.NET 8)**, sử dụng **MySQL** làm cơ sở dữ liệu và **Bootstrap 5** cho giao diện người dùng.

## 📋 Mục lục

- [Cài đặt và Chạy](#-cài-đặt-và-chạy)
- [Tài khoản đăng nhập mẫu](#-tài-khoản-đăng-nhập-mẫu)
- [Phân quyền và Vai trò](#-phân-quyền-và-vai-trò)
- [Chức năng chi tiết](#-chức-năng-chi-tiết)
- [Cấu trúc Database](#-cấu-trúc-database)
- [Công nghệ sử dụng](#-công-nghệ-sử-dụng)
- [Cấu trúc dự án](#-cấu-trúc-dự-án)
- [Quy trình nghiệp vụ](#-quy-trình-nghiệp-vụ)
- [Lưu ý và Ràng buộc](#-lưu-ý-và-ràng-buộc)

## 🚀 Cài đặt và Chạy

### Yêu cầu hệ thống

- **.NET 8 SDK** (hoặc phiên bản mới hơn)
- **MySQL Server** (phiên bản 8.0 trở lên)
- **Visual Studio 2022** hoặc **VS Code** (tùy chọn)
- **Git** (để clone repository)

### Các bước cài đặt

1. **Clone repository**
   ```bash
   git clone <repository-url>
   cd "Coffee Management System"
   ```

2. **Cài đặt MySQL và tạo database**
   - Đảm bảo MySQL Server đang chạy
   - Tạo database `quanly_cafe` (hoặc để ứng dụng tự tạo)
   - Cập nhật connection string trong `appsettings.json`:
     ```json
     {
       "ConnectionStrings": {
         "DefaultConnection": "server=localhost;database=quanly_cafe;user=root;password=YOUR_PASSWORD;"
       }
     }
     ```

3. **Khôi phục packages**
   ```bash
   dotnet restore
   ```

4. **Chạy ứng dụng**
   ```bash
   dotnet run
   ```

5. **Truy cập ứng dụng**
   - Mở trình duyệt và truy cập: `https://localhost:5001` hoặc `http://localhost:5000`
   - Database và dữ liệu mẫu sẽ được tạo tự động khi chạy lần đầu

## 🔑 Tài khoản đăng nhập mẫu

Hệ thống tự động tạo các tài khoản mẫu khi chạy lần đầu:

| Vai trò | Tên đăng nhập | Mật khẩu | Mô tả |
|---------|---------------|----------|-------|
| **Admin** | `admin` | `123456` | Quản trị viên - Toàn quyền hệ thống |
| **Thu ngân** | `thungan1` | `123456` | Thu ngân - Thanh toán và quản lý hóa đơn |
| **Order** | `order1` | `123456` | Nhân viên Order - Phục vụ và tạo đơn hàng |
| **Pha chế** | `phache1` | `123456` | Pha chế - Xem và pha chế món |

## 👥 Phân quyền và Vai trò

Hệ thống hỗ trợ 4 vai trò chính với các quyền hạn khác nhau:

### 1. **Admin** (Quản trị viên)
- ✅ Quản lý người dùng (CRUD)
- ✅ Quản lý chức vụ (CRUD)
- ✅ Quản lý danh mục (CRUD)
- ✅ Quản lý sản phẩm (CRUD)
- ✅ Quản lý bàn (CRUD)
- ✅ Xem danh sách hóa đơn
- ✅ Thanh toán hóa đơn
- ✅ Gộp/Tách đơn
- ✅ Xuất hóa đơn PDF
- ✅ Xem thống kê doanh thu
- ✅ Tất cả quyền của các vai trò khác

### 2. **Thu ngân** (Cashier)
- ✅ Xem danh sách hóa đơn
- ✅ Xem chi tiết hóa đơn
- ✅ Thanh toán hóa đơn
- ✅ Gộp đơn (merge invoices)
- ✅ Tách đơn (split invoices)
- ✅ Xuất hóa đơn PDF
- ✅ Xem thống kê doanh thu
- ❌ Không thể chọn bàn (ChonBan)
- ❌ Không thể tạo hóa đơn từ bàn

### 3. **Order** (Nhân viên phục vụ)
- ✅ Chọn bàn (ChonBan)
- ✅ Tạo hóa đơn từ bàn
- ✅ Thêm món vào hóa đơn
- ✅ Cập nhật số lượng món
- ✅ Xóa món khỏi hóa đơn
- ✅ Xác nhận đơn (để pha chế nhận làm)
- ✅ Gộp bàn (merge tables)
- ✅ Tách bàn (split tables)
- ✅ Xem hóa đơn của bàn mình phục vụ
- ❌ Không thể thanh toán
- ❌ Không thể xem thống kê

### 4. **Pha chế** (Barista)
- ✅ Xem danh sách món cần pha chế
- ✅ Bắt đầu pha chế món (dangcho → dangpha)
- ✅ Hoàn thành món (dangpha → daxong)
- ✅ Hủy pha chế món (xóa món khỏi hóa đơn)
- ✅ Sửa trạng thái sản phẩm (conhang/hethang)
- ❌ Không thể xem hóa đơn
- ❌ Không thể thanh toán
- ❌ Không thể quản lý bàn

## 📋 Chức năng chi tiết

### 1. 🔐 Đăng nhập / Đăng xuất

- **Đăng nhập**: Xác thực bằng tên đăng nhập và mật khẩu
- **Session Management**: Sử dụng Session để quản lý phiên đăng nhập (timeout: 30 phút)
- **Phân quyền tự động**: Hệ thống tự động điều hướng theo vai trò sau khi đăng nhập
- **Đăng xuất**: Xóa session và chuyển về trang đăng nhập

### 2. 👤 Quản lý Người dùng (Admin only)

- **CRUD đầy đủ**: Tạo, xem, sửa, xóa người dùng
- **Quản lý thông tin**: Tên đăng nhập, mật khẩu, họ tên, chức vụ, trạng thái
- **Trạng thái**: `hoatdong` (hoạt động) / `khoa` (khóa)
- **Ràng buộc**: Không cho phép xóa người dùng đang có hóa đơn

### 3. 🏷️ Quản lý Chức vụ (Admin only)

- **CRUD đầy đủ**: Tạo, xem, sửa, xóa chức vụ
- **Quản lý**: Tên chức vụ, mô tả
- **Ràng buộc**: Không cho phép xóa chức vụ đang có người dùng

### 4. 📂 Quản lý Danh mục (Admin only)

- **CRUD đầy đủ**: Tạo, xem, sửa, xóa danh mục
- **Quản lý**: Tên danh mục
- **Ràng buộc**: Không cho phép xóa danh mục đang có sản phẩm

### 5. ☕ Quản lý Sản phẩm

#### 5.1. Admin
- **CRUD đầy đủ**: Tạo, xem, sửa, xóa sản phẩm
- **Quản lý**: Tên, danh mục, giá, trạng thái (`conhang` / `hethang`)
- **Ràng buộc**: Không cho phép xóa sản phẩm đang có trong hóa đơn

#### 5.2. Pha chế
- **Chỉ sửa trạng thái**: Pha chế chỉ có thể sửa trạng thái sản phẩm (`conhang` / `hethang`)
- **Không thể sửa**: Tên, giá, danh mục

#### 5.3. Ràng buộc Sản phẩm
- **Hết hàng**: Không thể thêm sản phẩm `hethang` vào hóa đơn
- **Tự động ẩn**: Sản phẩm hết hàng tự động ẩn khỏi danh sách gọi món

### 6. 🪑 Quản lý Bàn

#### 6.1. Admin
- **CRUD đầy đủ**: Tạo, xem, sửa, xóa bàn
- **Quản lý**: Tên bàn, trạng thái (`trong` / `dangphucvu`)
- **Hiển thị**: Dạng card với màu sắc phân biệt trạng thái

#### 6.2. Order
- **Chọn bàn**: Xem danh sách bàn và chọn bàn để phục vụ
- **Gộp bàn**: Gộp hóa đơn từ 2 bàn vào 1 bàn
  - **Ràng buộc**: Bàn được gộp (ban2) phải có TẤT CẢ món đã xong (`daxong`)
  - **Bàn gốc** (ban1): Không cần kiểm tra, có thể có món ở bất kỳ trạng thái nào
- **Tách bàn**: Tách món từ 1 bàn sang bàn khác (trống)
  - **Ràng buộc**: Không cho phép tách món đang pha (`dangpha`)

#### 6.3. Đồng bộ trạng thái tự động
- **Tự động cập nhật**: Trạng thái bàn được tự động đồng bộ với thực tế hóa đơn
- **Logic**: 
  - Có hóa đơn chưa thanh toán → `dangphucvu`
  - Không có hóa đơn chưa thanh toán → `trong`
- **Điểm gọi**: Tự động đồng bộ khi:
  - Load danh sách bàn
  - Sau khi thanh toán
  - Sau khi gộp/tách đơn
  - Sau khi gộp/tách bàn

### 7. 📝 Gọi món & Tạo hóa đơn

#### 7.1. Order - Quy trình gọi món
1. **Chọn bàn**: Vào "Chọn bàn" → Click vào bàn trống
2. **Tạo hóa đơn**: Tự động tạo hóa đơn mới cho bàn
3. **Thêm món**: 
   - Chọn sản phẩm từ danh sách (chỉ hiển thị sản phẩm `conhang`)
   - Nhập số lượng
   - Thêm vào hóa đơn
4. **Quản lý món**:
   - Cập nhật số lượng
   - Xóa món khỏi hóa đơn
5. **Xác nhận đơn**:
   - Nhấn "Xác nhận đơn" để pha chế nhận làm
   - Sau khi xác nhận, `Daxacnhan = true`
   - Nếu thêm/xóa món sau khi xác nhận → Tự động reset `Daxacnhan = false` (cần xác nhận lại)

#### 7.2. Ràng buộc
- **Sản phẩm hết hàng**: Không thể thêm vào hóa đơn
- **Xác nhận đơn**: Phải xác nhận đơn trước khi pha chế thấy món
- **Reset xác nhận**: Thêm/xóa món sau khi xác nhận → Cần xác nhận lại

### 8. 🍹 Pha chế (Barista)

#### 8.1. Xem danh sách món
- **Hiển thị**: Chỉ hiển thị món từ hóa đơn:
  - Đã xác nhận (`Daxacnhan = true`)
  - Chưa thanh toán (`TrangThai = "chuathanhtoan"`)
  - Trạng thái món: `dangcho` hoặc `dangpha`
- **Nhóm**: Món được nhóm theo:
  - Sản phẩm
  - Bàn
  - Trạng thái
- **Sắp xếp**: Ưu tiên món đang chờ (`dangcho`) trước món đang pha (`dangpha`)

#### 8.2. Cập nhật trạng thái món
- **Bắt đầu pha**: `dangcho` → `dangpha`
- **Hoàn thành**: `dangpha` → `daxong`
- **Ràng buộc**: Chỉ chuyển được theo thứ tự: `dangcho` → `dangpha` → `daxong`

#### 8.3. Hủy pha chế
- **Chức năng**: Xóa món khỏi hóa đơn
- **Ràng buộc**:
  - Chỉ hủy được món `dangcho` hoặc `dangpha`
  - Không hủy được món `daxong`
  - Chỉ hủy được món từ hóa đơn chưa thanh toán
- **Tự động cập nhật**: Tính lại tổng tiền hóa đơn sau khi hủy

### 9. 💰 Thanh toán Hóa đơn

#### 9.1. Thu ngân / Admin
- **Xem danh sách hóa đơn**: Tất cả hóa đơn (đã thanh toán và chưa thanh toán)
- **Xem chi tiết**: Chi tiết từng hóa đơn, danh sách món, tổng tiền
- **Thanh toán**: 
  - Chuyển trạng thái: `chuathanhtoan` → `dathanhtoan`
  - Tự động cập nhật trạng thái bàn

#### 9.2. Ràng buộc thanh toán
- **Món chưa xong**: Không thể thanh toán nếu có món chưa xong (`dangcho` hoặc `dangpha`)
- **Giải pháp**: Tách bill để thanh toán phần món đã xong
- **Thông báo**: Hiển thị số món chưa xong và số món đã xong
- **Gợi ý**: Hiển thị tổng tiền của phần món đã xong để tách bill

#### 9.3. Tự động cập nhật bàn
- **Sau thanh toán**: Kiểm tra xem còn hóa đơn chưa thanh toán trên bàn không
  - Còn → Giữ bàn ở `dangphucvu`
  - Không còn → Chuyển bàn về `trong`

### 10. 📄 Gộp đơn / Tách đơn (Thu ngân / Admin)

#### 10.1. Gộp đơn (Merge Invoices)
- **Chức năng**: Gộp 2 hóa đơn thành 1 hóa đơn
- **Ràng buộc**:
  - Cả 2 hóa đơn phải chưa thanh toán
  - Không có món đang pha (`dangpha`)
- **Logic**:
  - Gộp tất cả món từ hóa đơn 2 vào hóa đơn 1
  - Nếu trùng sản phẩm → Cộng số lượng
  - Xóa hóa đơn 2 sau khi gộp
- **Tự động cập nhật**: 
  - Tính lại tổng tiền
  - Reset `Daxacnhan = false` nếu cần
  - Đồng bộ trạng thái bàn

#### 10.2. Tách đơn (Split Invoice)
- **Chức năng**: Tách 1 hóa đơn thành 2 hóa đơn
- **Ràng buộc**:
  - Không tách được món đang pha (`dangpha`)
- **Logic**:
  - Chọn món cần tách
  - Tạo hóa đơn mới cho các món được chọn
  - Xóa món khỏi hóa đơn gốc
- **Tự động cập nhật**:
  - Tính lại tổng tiền cho cả 2 hóa đơn
  - Reset `Daxacnhan = false` nếu cần
  - Đồng bộ trạng thái bàn

### 11. 🪑 Gộp bàn / Tách bàn (Order / Admin)

#### 11.1. Gộp bàn (Merge Tables)
- **Chức năng**: Gộp hóa đơn từ 2 bàn vào 1 bàn
- **Ràng buộc**:
  - **Bàn gộp (ban2)**: Phải có TẤT CẢ món đã xong (`daxong`)
  - **Bàn gốc (ban1)**: Không cần kiểm tra, có thể có món ở bất kỳ trạng thái nào
- **Logic**:
  - Gộp tất cả món từ hóa đơn bàn 2 vào hóa đơn bàn 1
  - Nếu trùng sản phẩm → Cộng số lượng
  - Xóa hóa đơn bàn 2 và chuyển bàn 2 về `trong`
- **Tự động cập nhật**:
  - Tính lại tổng tiền
  - Reset `Daxacnhan = false` nếu cần
  - Đồng bộ trạng thái bàn

#### 11.2. Tách bàn (Split Table)
- **Chức năng**: Tách món từ 1 bàn sang bàn khác (trống)
- **Ràng buộc**:
  - Bàn đích phải trống (`trong`)
  - Không tách được món đang pha (`dangpha`)
- **Logic**:
  - Chọn món cần tách và bàn đích
  - Tạo hóa đơn mới cho bàn đích
  - Chuyển món sang hóa đơn mới
- **Tự động cập nhật**:
  - Tính lại tổng tiền
  - Nếu bàn gốc hết món → Chuyển về `trong` và xóa hóa đơn
  - Bàn đích → `dangphucvu`
  - Reset `Daxacnhan = false` nếu cần
  - Đồng bộ trạng thái bàn

### 12. 📄 Xuất Hóa đơn PDF

- **Chức năng**: Xuất hóa đơn ra định dạng HTML/PDF
- **Quyền**: Thu ngân, Admin
- **Nội dung**: 
  - Thông tin hóa đơn (mã, ngày, bàn, nhân viên)
  - Danh sách món (tên, số lượng, đơn giá, thành tiền)
  - Tổng tiền
  - Trạng thái thanh toán

### 13. 📊 Thống kê Doanh thu

- **Chức năng**: Xem thống kê doanh thu theo thời gian
- **Quyền**: Admin, Thu ngân
- **Tính năng**:
  - Thống kê theo ngày
  - Thống kê theo tháng
  - Lọc theo khoảng thời gian
  - Hiển thị biểu đồ Chart.js
  - Tổng số hóa đơn và tổng doanh thu
- **Dữ liệu**: Chỉ tính hóa đơn đã thanh toán (`dathanhtoan`)

## 🗃️ Cấu trúc Database

### Các bảng chính

| Bảng | Mô tả | Trường quan trọng |
|------|-------|-------------------|
| **NguoiDung** | Người dùng hệ thống | MaND, TenDangNhap, MatKhau, HoTen, MaCV, TrangThai |
| **ChucVu** | Chức vụ / Vai trò | MaCV, TenCV, Mota |
| **DanhMuc** | Danh mục sản phẩm | MaDM, TenDM |
| **SanPham** | Sản phẩm | MaSP, TenSP, MaDM, DonGia, TrangThai (conhang/hethang) |
| **Ban** | Bàn | MaBan, TenBan, TrangThai (trong/dangphucvu) |
| **HoaDon** | Hóa đơn | MaHD, MaBan, MaND, NgayLap, TongTien, TrangThai, **Daxacnhan** |
| **ChiTietHD** | Chi tiết hóa đơn | MaHD, MaSP, SoLuong, DonGia, TrangThai (dangcho/dangpha/daxong) |
| **NguyenLieu** | Nguyên liệu (tùy chọn) | MaNL, TenNL, SoLuong |

### Quan hệ

- `NguoiDung` → `ChucVu` (Many-to-One)
- `SanPham` → `DanhMuc` (Many-to-One)
- `HoaDon` → `Ban` (Many-to-One)
- `HoaDon` → `NguoiDung` (Many-to-One)
- `ChiTietHD` → `HoaDon` (Many-to-One)
- `ChiTietHD` → `SanPham` (Many-to-One)

### Trường đặc biệt

- **`HoaDon.Daxacnhan`**: Boolean, mặc định `false`
  - `true`: Đơn đã xác nhận, pha chế có thể thấy món
  - `false`: Đơn chưa xác nhận, pha chế không thấy món
  - Tự động reset về `false` khi thêm/xóa món sau khi xác nhận

- **`ChiTietHD.TrangThai`**: String
  - `dangcho`: Món đang chờ pha chế
  - `dangpha`: Món đang được pha chế
  - `daxong`: Món đã pha xong

## 🛠️ Công nghệ sử dụng

### Backend
- **ASP.NET Core MVC** (.NET 8)
- **Entity Framework Core** (ORM)
- **Pomelo.EntityFrameworkCore.MySql** (MySQL Provider)

### Database
- **MySQL** (phiên bản 8.0+)

### Frontend
- **Bootstrap 5** (UI Framework)
- **jQuery** (JavaScript Library)
- **Chart.js** (Biểu đồ)
- **Bootstrap Icons** (Icons)

### Công cụ phát triển
- **Session Management** (Custom SessionHelper)
- **Razor Pages** (View Engine)
- **Model Validation** (Data Annotations)

## 📁 Cấu trúc dự án

```
Coffee Management System/
├── Controllers/              # Các controller
│   ├── AuthController.cs           # Đăng nhập/Đăng xuất
│   ├── BaseController.cs           # Controller cơ sở (phân quyền)
│   ├── BanController.cs             # Quản lý bàn, gộp/tách bàn
│   ├── ChucVuController.cs          # Quản lý chức vụ
│   ├── DanhMucController.cs         # Quản lý danh mục
│   ├── HoaDonController.cs          # Quản lý hóa đơn, gộp/tách đơn
│   ├── HomeController.cs            # Trang chủ
│   ├── NguoiDungController.cs       # Quản lý người dùng
│   ├── PhaCheController.cs           # Pha chế (xem món, cập nhật trạng thái)
│   ├── SanPhamController.cs          # Quản lý sản phẩm
│   └── ThongKeController.cs          # Thống kê doanh thu
├── Models/                   # Các model
│   ├── Ban.cs
│   ├── ChiTietHD.cs
│   ├── ChucVu.cs
│   ├── DanhMuc.cs
│   ├── HoaDon.cs
│   ├── NguoiDung.cs
│   ├── PhaCheViewModel.cs           # ViewModel cho pha chế
│   └── SanPham.cs
├── Views/                    # Các view Razor
│   ├── Auth/
│   ├── Ban/
│   │   ├── ChonBan.cshtml           # Chọn bàn (Order)
│   │   ├── GopBan.cshtml            # Gộp bàn
│   │   └── TachBan.cshtml           # Tách bàn
│   ├── HoaDon/
│   │   ├── GoiMon.cshtml            # Gọi món
│   │   ├── GopDon.cshtml            # Gộp đơn
│   │   ├── TachDon.cshtml           # Tách đơn
│   │   └── ThanhToan.cshtml         # Thanh toán
│   ├── PhaChe/
│   │   └── Index.cshtml              # Danh sách món cần pha
│   └── Shared/
│       └── _Layout.cshtml           # Layout chính
├── Data/                     # Database Context
│   └── MyDbContext.cs
├── Helpers/                  # Helper classes
│   ├── SessionHelper.cs              # Quản lý Session
│   └── StatusHelper.cs               # Helper trạng thái
├── wwwroot/                  # Static files
│   ├── css/
│   ├── js/
│   └── lib/
├── Program.cs                # Entry point
└── appsettings.json          # Configuration
```

## 🔄 Quy trình nghiệp vụ

### Quy trình Order (Nhân viên phục vụ)

1. **Đăng nhập** → Chọn vai trò "Order"
2. **Chọn bàn** → Vào "Chọn bàn" → Click bàn trống
3. **Tạo hóa đơn** → Tự động tạo hóa đơn mới
4. **Gọi món** → Thêm món vào hóa đơn (chỉ sản phẩm `conhang`)
5. **Xác nhận đơn** → Nhấn "Xác nhận đơn" để pha chế nhận làm
6. **Quản lý đơn** (nếu cần):
   - Thêm món → Tự động reset xác nhận (cần xác nhận lại)
   - Xóa món → Tự động reset xác nhận (cần xác nhận lại)
   - Gộp bàn → Gộp hóa đơn từ bàn khác (bàn gộp phải có tất cả món `daxong`)
   - Tách bàn → Tách món sang bàn khác (không tách món `dangpha`)

### Quy trình Pha chế

1. **Đăng nhập** → Chọn vai trò "Pha chế"
2. **Xem danh sách món** → Chỉ thấy món từ đơn đã xác nhận (`Daxacnhan = true`)
3. **Bắt đầu pha** → Click "Bắt đầu pha" (`dangcho` → `dangpha`)
4. **Hoàn thành** → Click "Hoàn thành" (`dangpha` → `daxong`)
5. **Hủy pha chế** (nếu cần) → Xóa món khỏi hóa đơn (chỉ `dangcho` hoặc `dangpha`)

### Quy trình Thu ngân

1. **Đăng nhập** → Chọn vai trò "Thu ngân"
2. **Xem danh sách hóa đơn** → Tất cả hóa đơn
3. **Kiểm tra trạng thái món**:
   - Có món chưa xong → Không thể thanh toán → Gợi ý tách bill
   - Tất cả món đã xong → Có thể thanh toán
4. **Thanh toán** → Chuyển trạng thái `chuathanhtoan` → `dathanhtoan`
5. **Quản lý đơn** (nếu cần):
   - Gộp đơn → Gộp 2 hóa đơn thành 1 (không có món `dangpha`)
   - Tách đơn → Tách 1 hóa đơn thành 2 (không tách món `dangpha`)
   - Xuất PDF → Xuất hóa đơn ra PDF
6. **Xem thống kê** → Xem doanh thu theo ngày/tháng

### Quy trình Admin

- **Tất cả quyền** của các vai trò khác
- **Quản lý hệ thống**: Người dùng, chức vụ, danh mục, sản phẩm, bàn
- **Xem thống kê**: Doanh thu, báo cáo

## ⚠️ Lưu ý và Ràng buộc

### Ràng buộc nghiệp vụ

1. **Sản phẩm hết hàng**:
   - Không thể thêm vào hóa đơn
   - Tự động ẩn khỏi danh sách gọi món

2. **Xác nhận đơn**:
   - Phải xác nhận đơn trước khi pha chế thấy món
   - Thêm/xóa món sau khi xác nhận → Tự động reset (cần xác nhận lại)

3. **Thanh toán**:
   - Không thể thanh toán nếu có món chưa xong (`dangcho` hoặc `dangpha`)
   - Giải pháp: Tách bill để thanh toán phần món đã xong

4. **Gộp bàn**:
   - Bàn được gộp (ban2) phải có TẤT CẢ món đã xong (`daxong`)
   - Bàn gốc (ban1) không cần kiểm tra

5. **Tách bàn/đơn**:
   - Không tách được món đang pha (`dangpha`)

6. **Hủy pha chế**:
   - Chỉ hủy được món `dangcho` hoặc `dangpha`
   - Không hủy được món `daxong`

### Ràng buộc kỹ thuật

1. **Composite Key**: `ChiTietHD` có composite key `(MaHD, MaSP)`
   - Không thể thay đổi trực tiếp `MaHD` của `ChiTietHD`
   - Khi gộp đơn/bàn: Tạo mới và xóa cũ

2. **Trạng thái bàn**: Tự động đồng bộ với hóa đơn
   - Có hóa đơn chưa thanh toán → `dangphucvu`
   - Không có → `trong`

3. **Session Timeout**: 30 phút

### Lưu ý cài đặt

- Đảm bảo MySQL đang chạy trước khi chạy ứng dụng
- Database sẽ được tạo tự động nếu chưa tồn tại
- Dữ liệu mẫu sẽ được seed tự động khi chạy lần đầu
- Connection string trong `appsettings.json` phải đúng
- Nếu gặp lỗi tracking entity, clean và rebuild solution

## 📝 License

Dự án này được tạo cho mục đích học tập và nghiên cứu.

## 👨‍💻 Tác giả
**Lê Vũ Hải**
Hệ thống Quản Lý Quán Cà Phê - ASP.NET Core MVC

---

**Phiên bản**: 1.0.0  
**Cập nhật lần cuối**: 2024

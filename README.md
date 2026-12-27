# Coffee Store Management System

Hệ thống quản lý cửa hàng cà phê trên Windows, được phát triển bằng C# Windows Forms và SQL Server. Ứng dụng hỗ trợ quản lý danh mục, giao dịch nhập bán, tồn kho và lập báo cáo kinh doanh.

## Chức năng chính

| Module | Chức năng |
| --- | --- |
| Đăng nhập | Xác thực tài khoản người dùng |
| Quản lý danh mục | Quản lý sản phẩm, loại sản phẩm, công dụng, khách hàng, nhà cung cấp và nhân viên |
| Quản lý nhập hàng | Lập, sửa, hủy hóa đơn nhập; cập nhật tồn kho và giá nhập bình quân |
| Quản lý bán hàng | Lập, sửa, hủy hóa đơn bán; kiểm tra và cập nhật tồn kho |
| Báo cáo nhập hàng | Thống kê số lượng và chi phí nhập hàng theo sản phẩm và thời gian |
| Báo cáo bán hàng | Thống kê số lượng bán và doanh thu theo sản phẩm và thời gian |
| Báo cáo kinh doanh | Tổng hợp doanh thu, chiết khấu, doanh thu thuần, giá vốn và lợi nhuận gộp |
| Xuất Excel | Xuất hóa đơn và báo cáo |

## Công nghệ sử dụng

- **Programming:** C#, .NET Framework 4.7.2
- **User Interface:** Windows Forms
- **Database:** Microsoft SQL Server, T-SQL
- **Data Access:** ADO.NET, DAO Pattern
- **Reporting:** SQL Aggregation, Windows Forms Chart, Microsoft Office Interop Excel

## Thiết kế cơ sở dữ liệu

Database gồm 12 bảng quan hệ:

| Nhóm | Bảng |
| --- | --- |
| Danh mục | tblLoai, tblCongDung, tblQue, tblSanpham |
| Đối tượng | tblKhachhang, tblNhacungcap, tblNhanvien |
| Giao dịch | tblHoaDonNhap, tblChiTietHDN, tblHoaDonBan, tblChiTietHDB |
| Tài khoản | tblTaiKhoan |

### Kỹ thuật SQL và Database

- Sử dụng Primary Key, Foreign Key và CHECK Constraint để thiết lập quan hệ và kiểm soát tính toàn vẹn dữ liệu.
- Sử dụng JOIN, GROUP BY, SUM và điều kiện lọc theo tham số để tổng hợp dữ liệu báo cáo.
- Sử dụng Parameterized Queries để hạn chế SQL Injection.
- Tạo 4 Index hỗ trợ truy vấn theo thời gian và sản phẩm, cùng Sequence để sinh mã hóa đơn.
- Sử dụng Computed Column để tính thành tiền sau chiết khấu; lưu đơn giá và giá vốn tại thời điểm bán.
- Áp dụng Database Transaction với isolation level Serializable, COMMIT và ROLLBACK để đảm bảo hóa đơn, chi tiết hóa đơn, tồn kho và tổng tiền được cập nhật nhất quán.

Script khởi tạo: [CoffeeStoreManagementSystem.sql](QuanLyCuaHangCafe/Database/CoffeeStoreManagementSystem.sql).

## Tổ chức mã nguồn và truy cập dữ liệu

Hệ thống tách cơ chế truy cập dữ liệu dùng chung khỏi các thao tác giao diện và nghiệp vụ hóa đơn.

| Thành phần | Trách nhiệm |
| --- | --- |
| Forms | Hiển thị giao diện, nhận dữ liệu nhập, gọi phương thức truy vấn và hiển thị báo cáo |
| DAO.cs | Quản lý kết nối ADO.NET, thực thi SQL có tham số, truy vấn thông tin dùng chung, truy vấn báo cáo và điều phối Transaction |
| InvoiceService.cs | Xử lý quy tắc thêm, sửa, hủy hóa đơn, tồn kho và giá nhập bình quân; gọi DAO trong cùng một Transaction |
| SQL Server | Lưu trữ, kiểm soát ràng buộc và truy vấn dữ liệu |

Các phương thức báo cáo trong DAO:

- `GetSalesReport()`: tổng hợp số lượng bán và doanh thu.
- `GetPurchaseReport()`: tổng hợp số lượng và chi phí nhập.
- `GetBusinessReport()`: tổng hợp doanh thu, doanh thu thuần và giá vốn.

```text
QuanLyCuaHangCafe/
├── Class/
│   ├── DAO.cs
│   └── InvoiceService.cs
├── Database/
│   └── CoffeeStoreManagementSystem.sql
├── Forms/
│   ├── FormDangNhap/
│   ├── FormMain/
│   ├── DMDanhMuc/
│   ├── DMHoaDon/
│   ├── DMBaoCao/
│   └── UcUtils/
├── Resources/
├── App.config
├── Program.cs
├── QuanLyCuaHangCafe.csproj
└── QuanLyCuaHangCafe.sln
```

## Hướng dẫn cài đặt và chạy

### 1. Yêu cầu môi trường

- Windows.
- Visual Studio với workload **.NET desktop development** và .NET Framework 4.7.2 Developer Pack.
- Microsoft SQL Server hoặc SQL Server Express.
- SQL Server Management Studio (SSMS).
- Microsoft Excel/Office và các thư viện COM Interop tương ứng để build dự án và sử dụng chức năng xuất Excel.

### 2. Clone repository

```bash
git clone https://github.com/h1eesu/BTL_CuoiKy_Net.git
cd BTL_CuoiKy_Net
```

### 3. Khởi tạo database

1. Khởi động dịch vụ SQL Server.
2. Mở SSMS và kết nối bằng Windows Authentication đến instance SQL Server đang sử dụng (mặc định: `.\SQLEXPRESS`).
3. Mở và chạy toàn bộ file [CoffeeStoreManagementSystem.sql](QuanLyCuaHangCafe/Database/CoffeeStoreManagementSystem.sql).
4. Kiểm tra database `CoffeeStoreManagementSystem` trong SSMS.

Script tạo cấu trúc database và dữ liệu mẫu cho bản cài đặt mới. Script không xóa hoặc ghi đè các bảng đã tồn tại và không phải script migration cho database cũ.

### 4. Cấu hình kết nối

Mở [App.config](QuanLyCuaHangCafe/App.config) và kiểm tra chuỗi kết nối:

```xml
<connectionStrings>
  <add name="CoffeeStore"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=CoffeeStoreManagementSystem;Integrated Security=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Nếu sử dụng instance khác, thay đổi `Data Source` theo Server name trong SSMS. Tài khoản Windows hiện tại cần có quyền truy cập database.

### 5. Chạy ứng dụng

1. Mở [QuanLyCuaHangCafe.sln](QuanLyCuaHangCafe/QuanLyCuaHangCafe.sln) trong Visual Studio.
2. Chọn **Build > Build Solution**.
3. Nhấn **F5** để chạy.

Tài khoản demo được tạo cùng database:

| Username | Password |
| --- | --- |
| demo | CoffeeDemo@2026 |

Mật khẩu được lưu dưới dạng PBKDF2 có salt. Tài khoản trên chỉ dành cho môi trường demo.

## Kiểm tra nhanh

Trên database mới, sử dụng sản phẩm mẫu SP01:

| Thao tác | Kết quả mong đợi |
| --- | --- |
| Đăng nhập bằng tài khoản demo | Mở màn hình chính |
| Nhập 10 sản phẩm, đơn giá 10.000 VNĐ | Tồn kho 10, giá bán 11.000 VNĐ |
| Bán 3 sản phẩm, giảm giá 10% | Tồn kho 7, tổng tiền 29.700 VNĐ |
| Bán vượt tồn kho | Giao dịch bị từ chối, dữ liệu không thay đổi |
| Xem báo cáo bán hàng trong ngày | 3 sản phẩm, doanh thu thuần 29.700 VNĐ |

## Lưu ý

- Dữ liệu mẫu là dữ liệu giả lập, không phải dữ liệu kinh doanh thực tế.
- Hệ thống hiện tính đến lợi nhuận gộp, chưa theo dõi đầy đủ chi phí vận hành và thuế.
- Chỉnh sửa hoặc hủy hóa đơn cũ có thể bị chặn để bảo vệ tính nhất quán của tồn kho. Hệ thống chưa có sổ điều chỉnh tồn kho và audit log đầy đủ; hóa đơn hủy thành công vẫn được xóa vật lý.
- Mã nguồn đã build thành công và các câu truy vấn DAO đã được kiểm tra cú pháp T-SQL. Kiểm thử tích hợp với SQL Server và giao diện vẫn cần thực hiện sau khi cài đặt.

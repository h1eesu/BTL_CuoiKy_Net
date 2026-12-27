# Coffee Store Management System

Ứng dụng quản lý cửa hàng cà phê bằng C# / .NET Framework 4.7.2, Windows Forms, ADO.NET và Microsoft SQL Server.

## 1. Cài đặt

1. Bật SQL Server (SQLEXPRESS) trong SQL Server Configuration Manager hoặc Windows Services.
2. Kết nối Windows Authentication trong SQL Server Management Studio (SSMS).
3. Mở và chạy toàn bộ file QuanLyCuaHangCafe/Database/CoffeeStoreManagementSystem.sql. Script tạo database CoffeeStoreManagementSystem mới; nếu database đã có bảng tblLoai thì bỏ qua khởi tạo thay vì ghi đè. Không dùng script này làm migration cho database cũ có dữ liệu.
4. Kiểm tra connection string CoffeeStore trong QuanLyCuaHangCafe/App.config. Mặc định là .\SQLEXPRESS với Windows Authentication. Nếu instance khác, chỉ sửa Data Source.
5. Mở QuanLyCuaHangCafe/QuanLyCuaHangCafe.sln trong Visual Studio, build và chạy. Chức năng xuất Excel cần Microsoft Excel và Office Interop.

Tài khoản thử nghiệm khi tạo mới database: **demo** / **CoffeeDemo@2026**. Đây là tài khoản demo, không dùng trong môi trường sản xuất. Mật khẩu được lưu bằng PBKDF2 có salt, không lưu plaintext. Database dùng quyền Windows hiện tại; nên dùng tài khoản database hạn quyền khi triển khai.

## 2. Thiết kế database

Cấu trúc 12 bảng được dựng lại từ mục 2.4.3 của báo cáo CoffeeStoreManagementSystem (1).docx. Tên bảng khớp với code, sửa tên TenNCC và kiểu khóa ngoại MaLoai bị không nhất quán trong báo cáo. Dữ liệu seed là dữ liệu giả lập mới, không phải bản sao dữ liệu thực tế từ tài liệu.

- Khóa chính, khóa ngoại, CHECK constraints cho số lượng, giá, khuyến mại.
- Sequence tạo mã hóa đơn 15 ký tự.
- Index phục vụ lọc theo ngày và truy vấn chi tiết theo sản phẩm.
- ThanhTien là computed column, tính sau giảm giá một lần.
- Chi tiết bán lưu DonGia và GiaVon tại thời điểm bán; chi tiết nhập lưu giá trước khi nhập để có thể đảo giao dịch cuối, cùng RecordedAt cho thứ tự ghi nhận.
- Transaction mức Serializable đồng bộ hóa đơn, chi tiết, tồn kho và tổng tiền. Sửa/hủy giao dịch cũ bị chặn nếu tồn kho hoặc các giao dịch về sau không cho phép hoàn tác an toàn.
- Báo cáo kinh doanh cung cấp doanh thu gộp, chiết khấu, doanh thu thuần, giá vốn và lợi nhuận gộp; thuế và lợi nhuận sau thuế ghi N/A do chưa theo dõi chi phí vận hành và thuế.
- Phần mềm hiện vẫn xóa vật lý hóa đơn khi hủy thành công; chưa có ledger điều chỉnh tồn kho/audit đầy đủ. Với giao dịch bị chặn, cần thiết kế thêm phiếu điều chỉnh trước khi dùng trong thực tế.

## 3. Kiểm thử thủ công sau khi cài

Thực hiện trên database mới và sản phẩm mẫu SP01, không trên dữ liệu thực tế.

| Ca kiểm thử | Thao tác | Kỳ vọng |
| --- | --- | --- |
| Đăng nhập | demo / mật khẩu sai, sau đó mật khẩu demo đúng | Sai không vào màn hình chính; đúng mở menu |
| Nhập hàng | Nhập 10 SP01, đơn giá 10.000, giảm 0% | Tồn 10, giá nhập 10.000, giá bán 11.000 |
| Sửa nhập | Sửa dòng trước thành 12, chưa có giao dịch khác | Tồn 12, tổng tiền 120.000 |
| Bán hàng | Bán 3 sản phẩm, giảm 10% | Tồn 9, hóa đơn 29.700 |
| Sửa bán | Sửa 3 thành 5 | Tồn 7, hóa đơn 49.500 |
| Kiểm tra tồn | Sửa bán thành 100 | Báo lỗi, dữ liệu không đổi |
| Báo cáo | Chạy báo cáo bán hàng và KQKD trong ngày | Doanh thu gộp 55.000, giảm 5.500, thuần 49.500, giá vốn 50.000, lợi nhuận gộp -500 |
| Báo cáo nhập | Lọc SP01 theo ngày | 12 sản phẩm, 120.000 |
| Hủy nhập | Thử hủy hóa đơn nhập khi đã bán | Bị chặn, không âm tồn |
| Hủy bán | Hủy hóa đơn bán (không phát sinh nhập mới sau lần bán) | Tồn 12, báo cáo bán giảm về 0 |
| Lỗi khóa ngoại | Xóa nhân viên đang được hóa đơn tham chiếu | Báo lỗi, dữ liệu được bảo toàn |
| Ngày không hợp lệ | Nhập ngày bắt đầu > ngày kết thúc | Không truy vấn dữ liệu |
| SQL Parameter | Tạo khách có tên chứa dấu nháy đơn | Lưu/tra cứu được, không lỗi cú pháp |

## 4. Trạng thái kiểm tra

Mã nguồn đã build bằng Visual Studio MSBuild. Script được kiểm tra bằng TSql150Parser (ScriptDom). Chưa chạy kiểm thử tích hợp hoặc giao diện thật do SQL Server SQLEXPRESS đang dừng và tài khoản hiện tại không có quyền khởi động dịch vụ.

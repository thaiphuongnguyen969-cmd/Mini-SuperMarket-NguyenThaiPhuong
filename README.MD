# Mini SuperMarket - Buổi 1

Sinh viên: Nguyễn Thái Phương - MSSV: ........

## Mô tả
Hệ thống quản lý siêu thị mini gồm 2 project:
- **MiniSupermarket.API**: ASP.NET Core Web API (.NET 8), CRUD Categories & Customers (In-Memory).
- **MiniSupermarket.WinForms**: Windows Forms client dùng HttpClient gọi API.

## Cách chạy
1. Mở file `.sln` bằng Visual Studio 2022.
2. Configure Startup Projects -> Multiple -> chạy cả API và WinForms.
3. Sửa port trong `BaseAddress` của WinForms cho khớp port API (xem launchSettings.json).
4. Nhấn F5.

## Chức năng
- Quản lý nhóm hàng: Xem, Thêm, Sửa, Xóa, Tìm kiếm.
- Quản lý khách hàng: Xem, Thêm, Sửa, Xóa, Tìm kiếm theo tên/SĐT, chặn trùng SĐT (409).

## Hình ảnh
(Chèn ảnh chụp Swagger và giao diện WinForms)
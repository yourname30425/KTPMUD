# DataAccess (L?p Truy C?p D? Li?u - DAL)

Th? m?c ch?a các class th?c hi?n truy v?n và thao tác v?i SQL Server.

## Các file:

| File | Mô t? |
|------|-------|
| `DatabaseConnection.cs` | Qu?n lý k?t n?i và th?c thi SQL |
| `TaiKhoanDAL.cs` | X? lý ??ng nh?p, phân quy?n |
| `QuanTriHeThongDAL.cs` | DAL cho CapHanhChinh, DonVi, HoSo |
| `TrongTrotDAL.cs` | DAL cho VungTrong, SinhVat, DonViCoSo, SanPham |

## Các class:

### DatabaseConnection
- `GetConnection()` - T?o k?t n?i
- `ExecuteNonQuery()` - INSERT, UPDATE, DELETE
- `ExecuteScalar()` - Tr? v? m?t giá tr?
- `ExecuteQuery()` - Tr? v? DataTable

### TaiKhoanDAL
- `DangNhap()` - ??ng nh?p h? th?ng
- `GetQuyenByTaiKhoan()` - L?y quy?n
- `GhiLichSuDangNhap()` - Ghi log ??ng nh?p
- `DoiMatKhau()` - ??i m?t kh?u

### Các DAL khác
M?i DAL có các ph??ng th?c CRUD:
- `GetAll()` - L?y t?t c?
- `GetById()` - L?y theo ID
- `Insert()` - Thêm m?i
- `Update()` - C?p nh?t
- `Delete()` - Xóa
- `Search()` - Tìm ki?m

## C?u hình Connection String

M? file `DatabaseConnection.cs` và thay ??i:
```csharp
private static readonly string _connectionString =
    "Server=.;Database=QLCT;Trusted_Connection=True;TrustServerCertificate=True;";

# BusinessLogic (L?p X? Lý Nghi?p V? - BLL)

Th? m?c ch?a các class x? lý logic nghi?p v?, validate d? li?u và làm c?u n?i gi?a Forms và DAL.

## Các file:

| File | Mô t? |
|------|-------|
| `DangNhapBLL.cs` | X? lý ??ng nh?p, ??ng xu?t, phân quy?n |
| `QuanTriHeThongBLL.cs` | BLL cho DonVi, CapHanhChinh, HoSo |
| `TrongTrotBLL.cs` | BLL cho VungTrong, SinhVat, DonViCoSo, SanPham |

## Các class:

### DangNhapBLL
- `DangNhap()` - ??ng nh?p h? th?ng
- `DangXuat()` - ??ng xu?t
- `DoiMatKhau()` - ??i m?t kh?u
- `CoQuyen()` - Ki?m tra quy?n (static)
- `CurrentUser` - Thông tin user hi?n t?i (static)
- `CurrentQuyen` - Quy?n hi?n t?i (static)

### Các BLL khác
M?i BLL có các ph??ng th?c:
- `GetAll()` - L?y t?t c?
- `GetById()` - L?y theo ID
- `Search()` - Tìm ki?m
- `Insert()` - Thêm m?i (có validate)
- `Update()` - C?p nh?t (có validate)
- `Delete()` - Xóa (có ki?m tra ràng bu?c)

## Cách s? d?ng:

```csharp
// ??ng nh?p
var bll = new DangNhapBLL();
var (success, message) = bll.DangNhap("admin", "123456");

if (success)
{
    // Ki?m tra quy?n
    if (DangNhapBLL.CoQuyen("them"))
    {
        // Thêm vùng tr?ng
        var vungTrongBLL = new VungTrongBLL();
        var (ok, msg) = vungTrongBLL.Insert(new VungTrong { Ten = "Vùng m?i" });
    }
}

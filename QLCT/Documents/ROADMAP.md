# ROADMAP DU AN QUAN LY TRONG TROT (QLCT)

## Tong quan du an

**Mo ta:** He thong quan ly co so du lieu trong trot danh cho cac don vi nong nghiep tai khu vuc Tay Nguyen

**Cong nghe:**
- **Platform:** .NET 10 Windows Forms
- **Database:** SQL Server
- **Architecture:** 3-Layer (DAL - BLL - UI)

---

## GIAI DOAN 1: NEN TANG CO BAN (Sprint 1-2)
**Thoi gian uoc tinh:** 2-3 tuan

### Da hoan thanh
- [x] Thiet ke Database (18 bang)
- [x] Ket noi Database (`DatabaseConnection.cs`)
- [x] Form dang nhap (`frmDangNhap`) - *Spec 1.25*
- [x] Form chinh (`frmMain`)
- [x] Form doi mat khau (`frmDoiMatKhau`) - *Spec 1.28*
- [x] Models co ban (`QuanTriHeThong.cs`, `TrongTrot.cs`)
- [x] DAL co ban (`TaiKhoanDAL`, `QuanTriHeThongDAL`, `TrongTrotDAL`)
- [x] BLL co ban (`DangNhapBLL`, `QuanTriHeThongBLL`, `TrongTrotBLL`)
- [x] Form Vung trong (`frmVungTrong`) - *Spec 2.4.3, 2.4.4*
- [x] Form Don vi co so (`frmDonViCoSo`) - *Spec 2.4.1, 2.4.2*
- [x] Form Sinh vat gay hai (`frmSinhVatGayHai`) - *Spec 2.4.5*

### Can lam
- [ ] Hoan thien validation cho tat ca Form
- [ ] Xu ly loi va hien thi thong bao nguoi dung
- [ ] Unit tests cho BLL layer

---

## GIAI DOAN 2: QUAN TRI HE THONG (Sprint 3-6)
**Thoi gian uoc tinh:** 4-5 tuan

### 2.1. Quan ly Don vi hanh chinh
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.1 | Quan ly danh muc don vi hanh chinh cap huyen | `frmDonViHuyen` | Chua lam |
| 1.2 | Tim kiem don vi hanh chinh cap huyen | (Tich hop) | Chua lam |
| 1.3 | Quan ly danh muc don vi hanh chinh cap xa | `frmDonViXa` | Chua lam |
| 1.4 | Tim kiem danh muc don vi hanh chinh cap xa | (Tich hop) | Chua lam |

### 2.2. Quan ly Nguoi dung
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.5 | Quan ly nguoi dung | `frmQuanLyNguoiDung` | Chua lam |
| 1.6 | Tim kiem nguoi dung | (Tich hop) | Chua lam |
| 1.7 | Quan ly trang thai nguoi dung | (Tich hop) | Chua lam |
| 1.27 | Quan ly thong tin tai khoan | `frmThongTinTaiKhoan` | Chua lam |

### 2.3. Quan ly Quyen & Nhom nguoi dung
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.8 | Quan ly Dinh nghia quyen | `frmDinhNghiaQuyen` | Chua lam |
| 1.9 | Quan ly nhom nguoi dung | `frmNhomNguoiDung` | Chua lam |
| 1.10 | Quan tri trang thai nhom nguoi dung | (Tich hop) | Chua lam |
| 1.11 | Tra cuu nhom nguoi dung | (Tich hop) | Chua lam |
| 1.12 | Phan quyen cho nhom nguoi dung | `frmPhanQuyenNhom` | Chua lam |
| 1.13 | Tra cuu phan quyen cho nhom nguoi dung | (Tich hop) | Chua lam |
| 1.14 | Phan quyen cho nguoi dung | `frmPhanQuyenNguoiDung` | Chua lam |
| 1.15 | Tra cuu phan quyen cho nguoi dung | (Tich hop) | Chua lam |

### 2.4. Quan ly Menu & He thong
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.16 | Quan ly Menu | `frmQuanLyMenu` | Chua lam |
| 1.25 | Dang nhap he thong | `frmDangNhap` | XONG |
| 1.26 | Quen mat khau | `frmQuenMatKhau` | Chua lam |
| 1.28 | Doi mat khau | `frmDoiMatKhau` | XONG |
| 1.29 | Dang xuat khoi he thong | (Trong frmMain) | XONG |
| 1.30 | Quan ly huong dan su dung | `frmHuongDanSuDung` | Chua lam |

### 2.5. Lich su & Audit
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.17 | Quan ly lich su truy cap nguoi dung | `frmLichSuTruyCap` | Chua lam |
| 1.18 | Tra cuu lich su truy cap nguoi dung | (Tich hop) | Chua lam |
| 1.19 | Quan ly lich su tac dong he thong | `frmLichSuTacDong` | Chua lam |
| 1.20 | Tra cuu lich su tac dong he thong | (Tich hop) | Chua lam |

### 2.6. Bao cao Quan tri
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 1.21 | Bao cao - thong ke nguoi dung | `frmBaoCaoNguoiDung` | Chua lam |
| 1.22 | Bao cao - thong ke lich su truy cap | `frmBaoCaoTruyCap` | Chua lam |
| 1.23 | Bao cao - thong ke lich su tac dong | `frmBaoCaoTacDong` | Chua lam |
| 1.24 | Bao cao - thong ke tong hop | `frmBaoCaoTongHop` | Chua lam |

---

## GIAI DOAN 3: QUAN LY CSDL TRONG TROT (Sprint 7-12)
**Thoi gian uoc tinh:** 6-8 tuan

### 3.1. Quan ly CSDL ve Giong cay trong (Spec 2.1)
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 2.1.1 | Quan ly danh muc giong cay trong chinh | `frmGiongCayTrong` | Chua lam |
| 2.1.2 | Tim kiem thong tin giong cay trong chinh | (Tich hop) | Chua lam |
| 2.1.3 | Quan ly danh muc giong cay trong duoc luu hanh tai VN | `frmGiongLuuHanh` | Chua lam |
| 2.1.4 | Tim kiem thong tin giong cay trong luu hanh | (Tich hop) | Chua lam |
| 2.1.5 | Quan ly danh muc cay/vuon cay dau dong | `frmCayDauDong` | Chua lam |
| 2.1.6 | Tim kiem thong tin cay/vuon cay dau dong | (Tich hop) | Chua lam |

### 3.2. Quan ly CSDL ve Thuoc BVTV (Spec 2.2)
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 2.2.1 | Quan ly danh muc thuoc bao ve thuc vat | `frmThuocBVTV` | Chua lam |
| 2.2.2 | Tim kiem thong tin thuoc BVTV | (Tich hop) | Chua lam |
| 2.2.3 | Quan ly to chuc/ca nhan du DK san xuat thuoc BVTV | `frmCoSoSXThuoc` | Chua lam |
| 2.2.4 | Tim kiem thong tin to chuc/ca nhan SX thuoc BVTV | (Tich hop) | Chua lam |
| 2.2.5 | Quan ly co so buon ban thuoc BVTV | `frmCoSoBanThuoc` | Chua lam |
| 2.2.6 | Tim kiem thong tin co so buon ban thuoc BVTV | (Tich hop) | Chua lam |
| 2.2.7 | Xem ban do phan bo co so SX/buon ban thuoc BVTV | `frmBanDoThuocBVTV` | Chua lam |

### 3.3. Quan ly CSDL ve Phan bon (Spec 2.3)
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 2.3.1 | Quan ly danh muc phan bon | `frmPhanBon` | Chua lam |
| 2.3.2 | Tim kiem thong tin phan bon | (Tich hop) | Chua lam |
| 2.3.3 | Quan ly to chuc/ca nhan du DK san xuat phan bon | `frmCoSoSXPhanBon` | Chua lam |
| 2.3.4 | Tim kiem thong tin to chuc/ca nhan SX phan bon | (Tich hop) | Chua lam |
| 2.3.5 | Quan ly danh muc co so buon ban phan bon | `frmCoSoBanPhanBon` | Chua lam |
| 2.3.6 | Tim kiem thong tin co so buon ban phan bon | (Tich hop) | Chua lam |
| 2.3.7 | Xem ban do phan bo co so SX/buon ban phan bon | `frmBanDoPhanBon` | Chua lam |

### 3.4. Quan ly CSDL ve San xuat trong trot (Spec 2.4)
| # | Chuc nang | Form | Trang thai |
|---|-----------|------|------------|
| 2.4.1 | Quan ly danh muc co so du DK ATTP VietGap | `frmDonViCoSo` | XONG |
| 2.4.2 | Tim kiem thong tin co so du DK ATTP VietGap | (Tich hop) | XONG |
| 2.4.3 | Quan ly danh muc vung trong | `frmVungTrong` | XONG |
| 2.4.4 | Tim kiem thong tin vung trong | (Tich hop) | XONG |
| 2.4.5 | Quan ly danh muc sinh vat gay hai | `frmSinhVatGayHai` | XONG |
| 2.4.6 | Quan ly cap nhat tinh hinh sinh vat gay hai | `frmTinhHinhSVGH` | Chua lam |
| 2.4.7 | Quan ly danh muc tuoi sau, cap do pho bien | `frmTuoiSauCapDo` | Chua lam |
| 2.4.8 | So sanh tinh hinh sinh vat gay hai | `frmSoSanhSVGH` | Chua lam |
| 2.4.9 | Xem ban do phan bo khu vuc co sinh vat gay hai | `frmBanDoSVGH` | Chua lam |
| 2.4.10 | Tim kiem thong tin SVGH tren ban do | (Tich hop) | Chua lam |

---

## GIAI DOAN 4: BAO CAO & THONG KE (Sprint 13-14)
**Thoi gian uoc tinh:** 2-3 tuan

### Dashboard & Bao cao
- [ ] `frmDashboard` - Tong quan he thong
  - [ ] Bieu do so luong vung trong theo tinh
  - [ ] Bieu do co so theo loai hinh
  - [ ] Top sinh vat gay hai pho bien
  - [ ] Thong ke san pham

### Bao cao chuyen nganh
- [ ] `frmBaoCaoVungTrong` - Bao cao vung trong
- [ ] `frmBaoCaoCoSo` - Bao cao co so san xuat
- [ ] `frmBaoCaoSVGH` - Bao cao sinh vat gay hai
- [ ] `frmBaoCaoThuocBVTV` - Bao cao thuoc BVTV
- [ ] `frmBaoCaoPhanBon` - Bao cao phan bon
- [ ] Export PDF/Excel cho tat ca bao cao

---

## GIAI DOAN 5: NANG CAP & TOI UU (Sprint 15-17)
**Thoi gian uoc tinh:** 3-4 tuan

### Bao mat
- [ ] Ma hoa mat khau (BCrypt/PBKDF2)
- [ ] Session timeout
- [ ] Captcha cho dang nhap
- [ ] Ghi log tu dong khi thao tac CRUD

### Hieu nang
- [ ] Phan trang du lieu (Pagination)
- [ ] Lazy loading cho danh sach lon
- [ ] Caching du lieu thuong dung
- [ ] Toi uu truy van SQL (Index, Stored Procedures)

### UI/UX
- [ ] Giao dien Ribbon Menu
- [ ] Theme sang/toi
- [ ] Shortcut phim tat
- [ ] Tooltips va huong dan

### Tinh nang bo sung
- [ ] Import du lieu tu Excel
- [ ] Backup/Restore database
- [ ] Cau hinh he thong (`frmCauHinh`)
- [ ] Gui email thong bao

---

## GIAI DOAN 6: TICH HOP BAN DO (Sprint 18-20)
**Thoi gian uoc tinh:** 3-4 tuan

### Ban do GIS
- [ ] Tich hop Google Maps/OpenStreetMap
- [ ] Hien thi toa do GPS cac co so
- [ ] Ban do phan bo thuoc BVTV (Spec 2.2.7)
- [ ] Ban do phan bo phan bon (Spec 2.3.7)
- [ ] Ban do phan bo sinh vat gay hai (Spec 2.4.9)
- [ ] Tim kiem tren ban do (Spec 2.4.10)

---

## CAU TRUC THU MUC DE XUAT

```
QLCT/
??? BusinessLogic/          # Tang nghiep vu (BLL)
?   ??? DangNhapBLL.cs
?   ??? QuanTriHeThongBLL.cs
?   ??? TrongTrotBLL.cs
?   ??? GiongCayTrongBLL.cs    # (Can tao)
?   ??? ThuocBVTVBLL.cs        # (Can tao)
?   ??? PhanBonBLL.cs          # (Can tao)
?   ??? BaoCaoBLL.cs           # (Can tao)
?
??? DataAccess/             # Tang truy cap du lieu (DAL)
?   ??? DatabaseConnection.cs
?   ??? TaiKhoanDAL.cs
?   ??? QuanTriHeThongDAL.cs
?   ??? TrongTrotDAL.cs
?   ??? ...
?
??? Models/                 # Cac lop doi tuong
?   ??? QuanTriHeThong.cs
?   ??? TrongTrot.cs
?   ??? GiongCayTrong.cs       # (Can tao)
?   ??? ThuocBVTV.cs           # (Can tao)
?   ??? PhanBon.cs             # (Can tao)
?
??? Forms/                  # Giao dien nguoi dung
?   ??? QuanTri/
?   ??? TrongTrot/
?   ??? GiongCayTrong/
?   ??? ThuocBVTV/
?   ??? PhanBon/
?   ??? BaoCao/
?
??? Database/
?   ??? QLCT_Database.sql
?
??? Documents/
    ??? ROADMAP.md
```

---

## TONG HOP SPEC

### 1. Quan tri he thong (30 chuc nang)
| Hoan thanh | Dang lam | Chua lam |
|------------|----------|----------|
| 3 | 0 | 27 |

### 2. Quan ly CSDL trong trot (28 chuc nang)
| Hoan thanh | Dang lam | Chua lam |
|------------|----------|----------|
| 5 | 0 | 23 |

### Tong cong: 58 chuc nang
- XONG: 8 (~14%)
- Chua lam: 50 (~86%)

---

## TIEN DO TONG THE

```
Giai doan 1 (Nen tang):        ?????????? 80%
Giai doan 2 (Quan tri):        ?????????? 10%
Giai doan 3 (CSDL Trong trot): ?????????? 18%
Giai doan 4 (Bao cao):         ?????????? 0%
Giai doan 5 (Toi uu):          ?????????? 0%
Giai doan 6 (Ban do):          ?????????? 0%

Tong the: ?????????? ~14%
```

---

## LIEN HE & HO TRO

- **Tai khoan mac dinh:** admin / 123456
- **Database:** QLCT (SQL Server)

---

*Cap nhat lan cuoi: Thang 01/2025*

namespace QLCT.Models
{
    /// <summary>
    /// C?p hành chính (T?nh, Huy?n, Xã)
    /// </summary>
    public class CapHanhChinh
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
    }

    /// <summary>
    /// ??n v? hành chính
    /// </summary>
    public class DonVi
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
        public int? HanhChinhID { get; set; }
        public int? TructhuocID { get; set; }

        // Navigation properties
        public CapHanhChinh? CapHanhChinh { get; set; }
        public DonVi? DonViCha { get; set; }
    }

    /// <summary>
    /// H? s? cá nhân
    /// </summary>
    public class HoSo
    {
        public int ID { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public int? DonViID { get; set; }
        public string? Email { get; set; }
        public string? ChucNang { get; set; }
        public bool Exit { get; set; } = true;

        // Navigation properties
        public DonVi? DonVi { get; set; }
    }

    /// <summary>
    /// Tài kho?n ??ng nh?p
    /// </summary>
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public int TrangThai { get; set; } = 1;
        public int? HoSoID { get; set; }

        // Navigation properties
        public HoSo? HoSo { get; set; }
    }

    /// <summary>
    /// Quy?n trong h? th?ng
    /// </summary>
    public class Quyen
    {
        public int ID { get; set; }
        public bool Them { get; set; }
        public bool Xoa { get; set; }
        public bool Sua { get; set; }
        public bool XemLichSu { get; set; }
        public bool Exit { get; set; } = true;
    }

    /// <summary>
    /// Phân quy?n cho tài kho?n
    /// </summary>
    public class Quyen_TaiKhoan
    {
        public int ID { get; set; }
        public string TaiKhoanID { get; set; } = string.Empty;
        public int QuyenID { get; set; }

        // Navigation properties
        public TaiKhoan? TaiKhoan { get; set; }
        public Quyen? Quyen { get; set; }
    }

    /// <summary>
    /// L?ch s? ??ng nh?p
    /// </summary>
    public class LichSuDangNhap
    {
        public int ID { get; set; }
        public string TaiKhoanID { get; set; } = string.Empty;
        public DateTime ThoiDiemDN { get; set; }
        public DateTime? ThoiDiemDX { get; set; }

        // Navigation properties
        public TaiKhoan? TaiKhoan { get; set; }
    }

    /// <summary>
    /// L?ch s? thao tác
    /// </summary>
    public class LichSuThaoTac
    {
        public int ID { get; set; }
        public string TaiKhoanID { get; set; } = string.Empty;
        public string ThaoTac { get; set; } = string.Empty;
        public string? GiaTriCu { get; set; }
        public string? GiaTriMoi { get; set; }
        public int? LichSuID { get; set; }

        // Navigation properties
        public TaiKhoan? TaiKhoan { get; set; }
        public LichSuDangNhap? LichSuDangNhap { get; set; }
    }
}

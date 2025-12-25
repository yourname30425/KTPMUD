namespace QLCT.Models
{
    /// <summary>
    /// Vung trong
    /// </summary>
    public class VungTrong
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? LienHe { get; set; }
        public string? QuyMo { get; set; }
    }

    /// <summary>
    /// Loai co so (SX phan bon, buon ban thuoc BVTV, VietGAP...)
    /// </summary>
    public class LoaiCoSo
    {
        public int ID { get; set; }
        public string LoaiHinh { get; set; } = string.Empty;
    }

    /// <summary>
    /// Don vi co so
    /// </summary>
    public class DonViCoSo
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
        public string? TieuChuan { get; set; }
        public int? VungTrongID { get; set; }
        public string? ToaDo { get; set; }

        // Navigation properties
        public VungTrong? VungTrong { get; set; }
    }

    /// <summary>
    /// Chuc nang co so (bang trung gian LoaiCoSo - DonViCoSo)
    /// </summary>
    public class ChucNangCoSo
    {
        public int ID { get; set; }
        public int LoaiHinhID { get; set; }
        public int DonViCoSoID { get; set; }

        // Navigation properties
        public LoaiCoSo? LoaiCoSo { get; set; }
        public DonViCoSo? DonViCoSo { get; set; }
    }

    /// <summary>
    /// Sinh vat gay hai
    /// </summary>
    public class SinhVatGayHai
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
        public string? MoTa { get; set; }
    }

    /// <summary>
    /// Tuoi sau, cap do phat trien
    /// </summary>
    public class TuoiSauCapDo
    {
        public int ID { get; set; }
        public string? Loai { get; set; }
        public string? VongDoi { get; set; }
        public string? MoTa { get; set; }
        public int? SinhVatID { get; set; }

        // Navigation properties
        public SinhVatGayHai? SinhVatGayHai { get; set; }
    }

    /// <summary>
    /// Sinh vat gay hai - Vung trong (bang trung gian)
    /// </summary>
    public class SinhVatGayHai_VungTrong
    {
        public int ID { get; set; }
        public int SinhVatID { get; set; }
        public int VungTrongID { get; set; }

        // Navigation properties
        public SinhVatGayHai? SinhVatGayHai { get; set; }
        public VungTrong? VungTrong { get; set; }
    }

    /// <summary>
    /// Loai san pham (Phan bon, Thuoc BVTV, Giong...)
    /// </summary>
    public class LoaiSanPham
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
    }

    /// <summary>
    /// San pham
    /// </summary>
    public class SanPham
    {
        public int ID { get; set; }
        public string Ten { get; set; } = string.Empty;
        public int? LoaiSanPhamID { get; set; }

        // Navigation properties
        public LoaiSanPham? LoaiSanPham { get; set; }
    }

    /// <summary>
    /// San pham - Co so (bang trung gian)
    /// </summary>
    public class SanPham_CoSo
    {
        public int ID { get; set; }
        public int DonViCoSoID { get; set; }
        public int LoaiSanPhamID { get; set; }

        // Navigation properties
        public DonViCoSo? DonViCoSo { get; set; }
        public LoaiSanPham? LoaiSanPham { get; set; }
    }
}

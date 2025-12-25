using QLCT.DataAccess;
using QLCT.Models;

namespace QLCT.BusinessLogic
{
    /// <summary>
    /// BLL xu ly dang nhap va phien lam viec
    /// </summary>
    public class DangNhapBLL
    {
        private readonly TaiKhoanDAL _taiKhoanDAL = new();

        // Thong tin phien dang nhap hien tai
        public static TaiKhoan? CurrentUser { get; private set; }
        public static Quyen? CurrentQuyen { get; private set; }
        public static int CurrentSessionID { get; private set; }

        /// <summary>
        /// Dang nhap he thong
        /// </summary>
        public (bool Success, string Message) DangNhap(string tenDangNhap, string matKhau)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                return (false, "Vui long nhap ten dang nhap!");

            if (string.IsNullOrWhiteSpace(matKhau))
                return (false, "Vui long nhap mat khau!");

            // Kiem tra dang nhap
            var taiKhoan = _taiKhoanDAL.DangNhap(tenDangNhap, matKhau);

            if (taiKhoan == null)
                return (false, "Ten dang nhap hoac mat khau khong dung!");

            if (taiKhoan.TrangThai == 0)
                return (false, "Tai khoan da bi khoa!");

            // Lay quyen
            var quyen = _taiKhoanDAL.GetQuyenByTaiKhoan(tenDangNhap);

            // Ghi lich su dang nhap
            int sessionId = _taiKhoanDAL.GhiLichSuDangNhap(tenDangNhap);

            // Luu thong tin phien
            CurrentUser = taiKhoan;
            CurrentQuyen = quyen;
            CurrentSessionID = sessionId;

            string hoTen = taiKhoan.HoSo?.HoTen ?? tenDangNhap;
            return (true, "Dang nhap thanh cong! Xin chao " + hoTen);
        }

        /// <summary>
        /// Dang xuat khoi he thong
        /// </summary>
        public void DangXuat()
        {
            if (CurrentSessionID > 0)
            {
                _taiKhoanDAL.CapNhatDangXuat(CurrentSessionID);
            }

            CurrentUser = null;
            CurrentQuyen = null;
            CurrentSessionID = 0;
        }

        /// <summary>
        /// Doi mat khau
        /// </summary>
        public (bool Success, string Message) DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (CurrentUser == null)
                return (false, "Chua dang nhap!");

            if (string.IsNullOrWhiteSpace(matKhauCu))
                return (false, "Vui long nhap mat khau cu!");

            if (string.IsNullOrWhiteSpace(matKhauMoi))
                return (false, "Vui long nhap mat khau moi!");

            if (matKhauMoi.Length < 6)
                return (false, "Mat khau moi phai co it nhat 6 ky tu!");

            if (matKhauMoi != xacNhanMatKhau)
                return (false, "Xac nhan mat khau khong khop!");

            if (matKhauCu == matKhauMoi)
                return (false, "Mat khau moi phai khac mat khau cu!");

            bool result = _taiKhoanDAL.DoiMatKhau(CurrentUser.TenDangNhap, matKhauCu, matKhauMoi);

            return result
                ? (true, "Doi mat khau thanh cong!")
                : (false, "Mat khau cu khong dung!");
        }

        /// <summary>
        /// Kiem tra quyen
        /// </summary>
        public static bool CoQuyen(string loaiQuyen)
        {
            if (CurrentQuyen == null) return false;

            return loaiQuyen.ToLower() switch
            {
                "them" => CurrentQuyen.Them,
                "xoa" => CurrentQuyen.Xoa,
                "sua" => CurrentQuyen.Sua,
                "xemlichsu" => CurrentQuyen.XemLichSu,
                _ => false
            };
        }

        /// <summary>
        /// Kiem tra da dang nhap chua
        /// </summary>
        public static bool DaDangNhap => CurrentUser != null;
    }
}

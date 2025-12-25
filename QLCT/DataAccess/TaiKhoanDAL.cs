using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using QLCT.Models;

namespace QLCT.DataAccess
{
    /// <summary>
    /// Data Access Layer cho Tai khoan - Xu ly dang nhap
    /// </summary>
    public class TaiKhoanDAL
    {
        /// <summary>
        /// Dang nhap he thong
        /// </summary>
        public TaiKhoan? DangNhap(string tenDangNhap, string matKhau)
        {
            string matKhauHash = GetMD5Hash(matKhau);
            string query = @"SELECT tk.TenDangNhap, tk.MatKhau, tk.TrangThai, tk.HoSoID,
                                    hs.HoTen, hs.Email, hs.ChucNang
                             FROM TaiKhoan tk
                             LEFT JOIN HoSo hs ON tk.HoSoID = hs.ID
                             WHERE tk.TenDangNhap = @TenDangNhap 
                               AND tk.MatKhau = @MatKhau 
                               AND tk.TrangThai = 1";

            var parameters = new[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhauHash)
            };

            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new TaiKhoan
                {
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    MatKhau = row["MatKhau"].ToString() ?? "",
                    TrangThai = Convert.ToInt32(row["TrangThai"]),
                    HoSoID = row["HoSoID"] != DBNull.Value ? Convert.ToInt32(row["HoSoID"]) : null,
                    HoSo = new HoSo
                    {
                        HoTen = row["HoTen"]?.ToString() ?? "",
                        Email = row["Email"]?.ToString(),
                        ChucNang = row["ChucNang"]?.ToString()
                    }
                };
            }
            return null;
        }

        /// <summary>
        /// Lay quyen cua tai khoan
        /// </summary>
        public Quyen? GetQuyenByTaiKhoan(string tenDangNhap)
        {
            string query = @"SELECT q.ID, q.Them, q.Xoa, q.Sua, q.XemLichSu, q.[Exit]
                             FROM Quyen q
                             INNER JOIN Quyen_TaiKhoan qt ON q.ID = qt.QuyenID
                             WHERE qt.TaiKhoanID = @TaiKhoanID";

            var parameters = new[] { new SqlParameter("@TaiKhoanID", tenDangNhap) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Quyen
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Them = Convert.ToBoolean(row["Them"]),
                    Xoa = Convert.ToBoolean(row["Xoa"]),
                    Sua = Convert.ToBoolean(row["Sua"]),
                    XemLichSu = Convert.ToBoolean(row["XemLichSu"]),
                    Exit = Convert.ToBoolean(row["Exit"])
                };
            }
            return null;
        }

        /// <summary>
        /// Ghi nhan lich su dang nhap
        /// </summary>
        public int GhiLichSuDangNhap(string tenDangNhap)
        {
            string query = @"INSERT INTO LichSuDangNhap (TaiKhoanID, ThoiDiemDN)
                             OUTPUT INSERTED.ID
                             VALUES (@TaiKhoanID, GETDATE())";

            var parameters = new[] { new SqlParameter("@TaiKhoanID", tenDangNhap) };
            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Cap nhat thoi diem dang xuat
        /// </summary>
        public bool CapNhatDangXuat(int lichSuID)
        {
            string query = "UPDATE LichSuDangNhap SET ThoiDiemDX = GETDATE() WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", lichSuID) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Doi mat khau
        /// </summary>
        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            // Kiem tra mat khau cu
            string matKhauCuHash = GetMD5Hash(matKhauCu);
            string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            var checkParams = new[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhauCuHash)
            };

            var count = DatabaseConnection.ExecuteScalar(checkQuery, checkParams);
            if (count == null || Convert.ToInt32(count) == 0)
                return false;

            // Cap nhat mat khau moi
            string matKhauMoiHash = GetMD5Hash(matKhauMoi);
            string updateQuery = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDangNhap";
            var updateParams = new[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhauMoi", matKhauMoiHash)
            };

            return DatabaseConnection.ExecuteNonQuery(updateQuery, updateParams) > 0;
        }

        /// <summary>
        /// Lay danh sach tat ca tai khoan
        /// </summary>
        public List<TaiKhoan> GetAll()
        {
            string query = @"SELECT tk.TenDangNhap, tk.TrangThai, tk.HoSoID,
                                    hs.HoTen, hs.Email, hs.ChucNang
                             FROM TaiKhoan tk
                             LEFT JOIN HoSo hs ON tk.HoSoID = hs.ID";

            DataTable dt = DatabaseConnection.ExecuteQuery(query);
            var list = new List<TaiKhoan>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TaiKhoan
                {
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    TrangThai = Convert.ToInt32(row["TrangThai"]),
                    HoSoID = row["HoSoID"] != DBNull.Value ? Convert.ToInt32(row["HoSoID"]) : null,
                    HoSo = new HoSo
                    {
                        HoTen = row["HoTen"]?.ToString() ?? "",
                        Email = row["Email"]?.ToString(),
                        ChucNang = row["ChucNang"]?.ToString()
                    }
                });
            }
            return list;
        }

        /// <summary>
        /// Ma hoa MD5
        /// </summary>
        private static string GetMD5Hash(string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = MD5.HashData(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }
    }
}

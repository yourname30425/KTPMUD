using System.Data;
using System.Data.SqlClient;
using QLCT.Models;

namespace QLCT.DataAccess
{
    /// <summary>
    /// DAL cho Vùng trong
    /// </summary>
    public class VungTrongDAL
    {
        public List<VungTrong> GetAll()
        {
            string query = "SELECT * FROM VungTrong ORDER BY Ten";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<VungTrong>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public VungTrong? GetById(int id)
        {
            string query = "SELECT * FROM VungTrong WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            return dt.Rows.Count > 0 ? MapToEntity(dt.Rows[0]) : null;
        }

        public int Insert(VungTrong entity)
        {
            string query = @"INSERT INTO VungTrong (Ten, DiaChi, LienHe, QuyMo)
                             OUTPUT INSERTED.ID
                             VALUES (@Ten, @DiaChi, @LienHe, @QuyMo)";

            var parameters = new[]
            {
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@DiaChi", entity.DiaChi ?? (object)DBNull.Value),
                new SqlParameter("@LienHe", entity.LienHe ?? (object)DBNull.Value),
                new SqlParameter("@QuyMo", entity.QuyMo ?? (object)DBNull.Value)
            };

            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(VungTrong entity)
        {
            string query = @"UPDATE VungTrong SET Ten = @Ten, DiaChi = @DiaChi, 
                             LienHe = @LienHe, QuyMo = @QuyMo WHERE ID = @ID";

            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@DiaChi", entity.DiaChi ?? (object)DBNull.Value),
                new SqlParameter("@LienHe", entity.LienHe ?? (object)DBNull.Value),
                new SqlParameter("@QuyMo", entity.QuyMo ?? (object)DBNull.Value)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM VungTrong WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<VungTrong> Search(string keyword)
        {
            string query = "SELECT * FROM VungTrong WHERE Ten LIKE @Keyword OR DiaChi LIKE @Keyword ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@Keyword", $"%{keyword}%") };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<VungTrong>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        private static VungTrong MapToEntity(DataRow row)
        {
            return new VungTrong
            {
                ID = Convert.ToInt32(row["ID"]),
                Ten = row["Ten"].ToString() ?? "",
                DiaChi = row["DiaChi"]?.ToString(),
                LienHe = row["LienHe"]?.ToString(),
                QuyMo = row["QuyMo"]?.ToString()
            };
        }
    }

    /// <summary>
    /// DAL cho Sinh vat gay hai
    /// </summary>
    public class SinhVatGayHaiDAL
    {
        public List<SinhVatGayHai> GetAll()
        {
            string query = "SELECT * FROM SinhVatGayHai ORDER BY Ten";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<SinhVatGayHai>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public SinhVatGayHai? GetById(int id)
        {
            string query = "SELECT * FROM SinhVatGayHai WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            return dt.Rows.Count > 0 ? MapToEntity(dt.Rows[0]) : null;
        }

        public List<SinhVatGayHai> GetByVungTrong(int vungTrongID)
        {
            string query = @"SELECT sv.* FROM SinhVatGayHai sv
                             INNER JOIN SinhVatGayHai_VungTrong svvt ON sv.ID = svvt.SinhVatID
                             WHERE svvt.VungTrongID = @VungTrongID
                             ORDER BY sv.Ten";
            var parameters = new[] { new SqlParameter("@VungTrongID", vungTrongID) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<SinhVatGayHai>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public int Insert(SinhVatGayHai entity)
        {
            string query = @"INSERT INTO SinhVatGayHai (Ten, MoTa)
                             OUTPUT INSERTED.ID VALUES (@Ten, @MoTa)";

            var parameters = new[]
            {
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@MoTa", entity.MoTa ?? (object)DBNull.Value)
            };

            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(SinhVatGayHai entity)
        {
            string query = "UPDATE SinhVatGayHai SET Ten = @Ten, MoTa = @MoTa WHERE ID = @ID";

            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@MoTa", entity.MoTa ?? (object)DBNull.Value)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM SinhVatGayHai WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        private static SinhVatGayHai MapToEntity(DataRow row)
        {
            return new SinhVatGayHai
            {
                ID = Convert.ToInt32(row["ID"]),
                Ten = row["Ten"].ToString() ?? "",
                MoTa = row["MoTa"]?.ToString()
            };
        }
    }

    /// <summary>
    /// DAL cho Don vi co so
    /// </summary>
    public class DonViCoSoDAL
    {
        public List<DonViCoSo> GetAll()
        {
            string query = @"SELECT dvcs.*, vt.Ten AS TenVungTrong 
                             FROM DonViCoSo dvcs
                             LEFT JOIN VungTrong vt ON dvcs.VungTrongID = vt.ID
                             ORDER BY dvcs.Ten";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<DonViCoSo>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public DonViCoSo? GetById(int id)
        {
            string query = "SELECT * FROM DonViCoSo WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            return dt.Rows.Count > 0 ? MapToEntity(dt.Rows[0]) : null;
        }

        public List<DonViCoSo> GetByVungTrong(int vungTrongID)
        {
            string query = "SELECT * FROM DonViCoSo WHERE VungTrongID = @VungTrongID ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@VungTrongID", vungTrongID) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<DonViCoSo>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public int Insert(DonViCoSo entity)
        {
            string query = @"INSERT INTO DonViCoSo (Ten, TieuChuan, VungTrongID, ToaDo)
                             OUTPUT INSERTED.ID
                             VALUES (@Ten, @TieuChuan, @VungTrongID, @ToaDo)";

            var parameters = new[]
            {
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@TieuChuan", entity.TieuChuan ?? (object)DBNull.Value),
                new SqlParameter("@VungTrongID", entity.VungTrongID ?? (object)DBNull.Value),
                new SqlParameter("@ToaDo", entity.ToaDo ?? (object)DBNull.Value)
            };

            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(DonViCoSo entity)
        {
            string query = @"UPDATE DonViCoSo SET Ten = @Ten, TieuChuan = @TieuChuan, 
                             VungTrongID = @VungTrongID, ToaDo = @ToaDo WHERE ID = @ID";

            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@TieuChuan", entity.TieuChuan ?? (object)DBNull.Value),
                new SqlParameter("@VungTrongID", entity.VungTrongID ?? (object)DBNull.Value),
                new SqlParameter("@ToaDo", entity.ToaDo ?? (object)DBNull.Value)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM DonViCoSo WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<DonViCoSo> Search(string keyword)
        {
            string query = "SELECT * FROM DonViCoSo WHERE Ten LIKE @Keyword ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@Keyword", $"%{keyword}%") };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<DonViCoSo>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        private static DonViCoSo MapToEntity(DataRow row)
        {
            return new DonViCoSo
            {
                ID = Convert.ToInt32(row["ID"]),
                Ten = row["Ten"].ToString() ?? "",
                TieuChuan = row["TieuChuan"]?.ToString(),
                VungTrongID = row["VungTrongID"] != DBNull.Value ? Convert.ToInt32(row["VungTrongID"]) : null,
                ToaDo = row["ToaDo"]?.ToString()
            };
        }
    }

    /// <summary>
    /// DAL cho Loai san pham
    /// </summary>
    public class LoaiSanPhamDAL
    {
        public List<LoaiSanPham> GetAll()
        {
            string query = "SELECT * FROM LoaiSanPham ORDER BY Ten";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<LoaiSanPham>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoaiSanPham
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Ten = row["Ten"].ToString() ?? ""
                });
            }
            return list;
        }

        public int Insert(LoaiSanPham entity)
        {
            string query = "INSERT INTO LoaiSanPham (Ten) OUTPUT INSERTED.ID VALUES (@Ten)";
            var parameters = new[] { new SqlParameter("@Ten", entity.Ten) };
            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(LoaiSanPham entity)
        {
            string query = "UPDATE LoaiSanPham SET Ten = @Ten WHERE ID = @ID";
            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM LoaiSanPham WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
    }

    /// <summary>
    /// DAL cho San pham
    /// </summary>
    public class SanPhamDAL
    {
        public List<SanPham> GetAll()
        {
            string query = @"SELECT sp.*, lsp.Ten AS TenLoai 
                             FROM SanPham sp
                             LEFT JOIN LoaiSanPham lsp ON sp.LoaiSanPhamID = lsp.ID
                             ORDER BY sp.Ten";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<SanPham>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanPham
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Ten = row["Ten"].ToString() ?? "",
                    LoaiSanPhamID = row["LoaiSanPhamID"] != DBNull.Value ? Convert.ToInt32(row["LoaiSanPhamID"]) : null
                });
            }
            return list;
        }

        public List<SanPham> GetByLoai(int loaiSanPhamID)
        {
            string query = "SELECT * FROM SanPham WHERE LoaiSanPhamID = @LoaiSanPhamID ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@LoaiSanPhamID", loaiSanPhamID) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<SanPham>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanPham
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Ten = row["Ten"].ToString() ?? "",
                    LoaiSanPhamID = Convert.ToInt32(row["LoaiSanPhamID"])
                });
            }
            return list;
        }

        public int Insert(SanPham entity)
        {
            string query = @"INSERT INTO SanPham (Ten, LoaiSanPhamID)
                             OUTPUT INSERTED.ID VALUES (@Ten, @LoaiSanPhamID)";
            var parameters = new[]
            {
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@LoaiSanPhamID", entity.LoaiSanPhamID ?? (object)DBNull.Value)
            };
            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(SanPham entity)
        {
            string query = "UPDATE SanPham SET Ten = @Ten, LoaiSanPhamID = @LoaiSanPhamID WHERE ID = @ID";
            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@LoaiSanPhamID", entity.LoaiSanPhamID ?? (object)DBNull.Value)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM SanPham WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}

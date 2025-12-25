using System.Data;
using System.Data.SqlClient;
using QLCT.Models;

namespace QLCT.DataAccess
{
    /// <summary>
    /// DAL cho ??n v? hành chính
    /// </summary>
    public class DonViDAL
    {
        public List<DonVi> GetAll()
        {
            string query = @"SELECT dv.ID, dv.Ten, dv.HanhChinhID, dv.TructhuocID, 
                                    chc.Ten AS TenCapHanhChinh,
                                    dvc.Ten AS TenDonViCha
                             FROM DonVi dv
                             LEFT JOIN CapHanhChinh chc ON dv.HanhChinhID = chc.ID
                             LEFT JOIN DonVi dvc ON dv.TructhuocID = dvc.ID
                             ORDER BY dv.HanhChinhID, dv.Ten";

            DataTable dt = DatabaseConnection.ExecuteQuery(query);
            var list = new List<DonVi>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public List<DonVi> GetByCapHanhChinh(int hanhChinhID)
        {
            string query = "SELECT * FROM DonVi WHERE HanhChinhID = @HanhChinhID ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@HanhChinhID", hanhChinhID) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<DonVi>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public List<DonVi> GetByTructhuoc(int tructhuocID)
        {
            string query = "SELECT * FROM DonVi WHERE TructhuocID = @TructhuocID ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@TructhuocID", tructhuocID) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<DonVi>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public DonVi? GetById(int id)
        {
            string query = "SELECT * FROM DonVi WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            return dt.Rows.Count > 0 ? MapToEntity(dt.Rows[0]) : null;
        }

        public int Insert(DonVi entity)
        {
            string query = @"INSERT INTO DonVi (Ten, HanhChinhID, TructhuocID)
                             OUTPUT INSERTED.ID
                             VALUES (@Ten, @HanhChinhID, @TructhuocID)";

            var parameters = new[]
            {
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@HanhChinhID", entity.HanhChinhID ?? (object)DBNull.Value),
                new SqlParameter("@TructhuocID", entity.TructhuocID ?? (object)DBNull.Value)
            };

            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(DonVi entity)
        {
            string query = @"UPDATE DonVi SET Ten = @Ten, HanhChinhID = @HanhChinhID, 
                             TructhuocID = @TructhuocID WHERE ID = @ID";

            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten),
                new SqlParameter("@HanhChinhID", entity.HanhChinhID ?? (object)DBNull.Value),
                new SqlParameter("@TructhuocID", entity.TructhuocID ?? (object)DBNull.Value)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM DonVi WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<DonVi> Search(string keyword)
        {
            string query = "SELECT * FROM DonVi WHERE Ten LIKE @Keyword ORDER BY Ten";
            var parameters = new[] { new SqlParameter("@Keyword", $"%{keyword}%") };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<DonVi>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        private static DonVi MapToEntity(DataRow row)
        {
            return new DonVi
            {
                ID = Convert.ToInt32(row["ID"]),
                Ten = row["Ten"].ToString() ?? "",
                HanhChinhID = row["HanhChinhID"] != DBNull.Value ? Convert.ToInt32(row["HanhChinhID"]) : null,
                TructhuocID = row["TructhuocID"] != DBNull.Value ? Convert.ToInt32(row["TructhuocID"]) : null
            };
        }
    }

    /// <summary>
    /// DAL cho C?p hành chính
    /// </summary>
    public class CapHanhChinhDAL
    {
        public List<CapHanhChinh> GetAll()
        {
            string query = "SELECT * FROM CapHanhChinh ORDER BY ID";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            var list = new List<CapHanhChinh>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CapHanhChinh
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Ten = row["Ten"].ToString() ?? ""
                });
            }
            return list;
        }

        public CapHanhChinh? GetById(int id)
        {
            string query = "SELECT * FROM CapHanhChinh WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                return new CapHanhChinh
                {
                    ID = Convert.ToInt32(dt.Rows[0]["ID"]),
                    Ten = dt.Rows[0]["Ten"].ToString() ?? ""
                };
            }
            return null;
        }

        public int Insert(CapHanhChinh entity)
        {
            string query = "INSERT INTO CapHanhChinh (Ten) OUTPUT INSERTED.ID VALUES (@Ten)";
            var parameters = new[] { new SqlParameter("@Ten", entity.Ten) };
            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(CapHanhChinh entity)
        {
            string query = "UPDATE CapHanhChinh SET Ten = @Ten WHERE ID = @ID";
            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@Ten", entity.Ten)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM CapHanhChinh WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
    }

    /// <summary>
    /// DAL cho H? s?
    /// </summary>
    public class HoSoDAL
    {
        public List<HoSo> GetAll()
        {
            string query = @"SELECT hs.*, dv.Ten AS TenDonVi 
                             FROM HoSo hs 
                             LEFT JOIN DonVi dv ON hs.DonViID = dv.ID
                             WHERE hs.Exit = 1
                             ORDER BY hs.HoTen";

            DataTable dt = DatabaseConnection.ExecuteQuery(query);
            var list = new List<HoSo>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        public HoSo? GetById(int id)
        {
            string query = "SELECT * FROM HoSo WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            return dt.Rows.Count > 0 ? MapToEntity(dt.Rows[0]) : null;
        }

        public int Insert(HoSo entity)
        {
            string query = @"INSERT INTO HoSo (HoTen, NgaySinh, DonViID, Email, ChucNang, Exit)
                             OUTPUT INSERTED.ID
                             VALUES (@HoTen, @NgaySinh, @DonViID, @Email, @ChucNang, @Exit)";

            var parameters = new[]
            {
                new SqlParameter("@HoTen", entity.HoTen),
                new SqlParameter("@NgaySinh", entity.NgaySinh ?? (object)DBNull.Value),
                new SqlParameter("@DonViID", entity.DonViID ?? (object)DBNull.Value),
                new SqlParameter("@Email", entity.Email ?? (object)DBNull.Value),
                new SqlParameter("@ChucNang", entity.ChucNang ?? (object)DBNull.Value),
                new SqlParameter("@Exit", entity.Exit)
            };

            var result = DatabaseConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool Update(HoSo entity)
        {
            string query = @"UPDATE HoSo SET HoTen = @HoTen, NgaySinh = @NgaySinh, 
                             DonViID = @DonViID, Email = @Email, ChucNang = @ChucNang, 
                             Exit = @Exit WHERE ID = @ID";

            var parameters = new[]
            {
                new SqlParameter("@ID", entity.ID),
                new SqlParameter("@HoTen", entity.HoTen),
                new SqlParameter("@NgaySinh", entity.NgaySinh ?? (object)DBNull.Value),
                new SqlParameter("@DonViID", entity.DonViID ?? (object)DBNull.Value),
                new SqlParameter("@Email", entity.Email ?? (object)DBNull.Value),
                new SqlParameter("@ChucNang", entity.ChucNang ?? (object)DBNull.Value),
                new SqlParameter("@Exit", entity.Exit)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            // Soft delete
            string query = "UPDATE HoSo SET Exit = 0 WHERE ID = @ID";
            var parameters = new[] { new SqlParameter("@ID", id) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<HoSo> Search(string keyword)
        {
            string query = @"SELECT * FROM HoSo 
                             WHERE Exit = 1 AND (HoTen LIKE @Keyword OR Email LIKE @Keyword)
                             ORDER BY HoTen";
            var parameters = new[] { new SqlParameter("@Keyword", $"%{keyword}%") };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);

            var list = new List<HoSo>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToEntity(row));
            }
            return list;
        }

        private static HoSo MapToEntity(DataRow row)
        {
            return new HoSo
            {
                ID = Convert.ToInt32(row["ID"]),
                HoTen = row["HoTen"].ToString() ?? "",
                NgaySinh = row["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(row["NgaySinh"]) : null,
                DonViID = row["DonViID"] != DBNull.Value ? Convert.ToInt32(row["DonViID"]) : null,
                Email = row["Email"]?.ToString(),
                ChucNang = row["ChucNang"]?.ToString(),
                Exit = Convert.ToBoolean(row["Exit"])
            };
        }
    }
}

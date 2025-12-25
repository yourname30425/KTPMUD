using System.Data;
using System.Data.SqlClient;

namespace QLCT.DataAccess
{
    /// <summary>
    /// Quan ly ket noi co so du lieu SQL Server
    /// </summary>
    public static class DatabaseConnection
    {
        // Connection string - Windows Authentication
        private static readonly string _connectionString =
            "Server=DESKTOP-CPUD0CG;Database=QLCT;Integrated Security=True;TrustServerCertificate=True;Encrypt=True;";

        /// <summary>
        /// Lay connection string
        /// </summary>
        public static string ConnectionString => _connectionString;

        /// <summary>
        /// Tao va mo ket noi moi
        /// </summary>
        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection;
        }

        /// <summary>
        /// Kiem tra ket noi database
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();
                return connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Thuc thi cau lenh khong tra ve du lieu (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(query, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Thuc thi cau lenh tra ve mot gia tri don
        /// </summary>
        public static object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(query, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            return command.ExecuteScalar();
        }

        /// <summary>
        /// Thuc thi cau lenh tra ve DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(query, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            using var adapter = new SqlDataAdapter(command);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        /// <summary>
        /// Thuc thi Stored Procedure tra ve DataTable
        /// </summary>
        public static DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            using var adapter = new SqlDataAdapter(command);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }
    }
}

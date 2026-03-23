using System.Data;
using System.Data.SqlClient;

namespace GlmInventoryControl.Classes
{
    internal class DatabaseConnection
    {
        private const string ServerName = @"GUSTAVOPC\SQLEXPRESS";
        private const string DatabaseName = "GLM_INVENTORY_CONTROL";
        private static readonly string MasterConnectionString = $"Server={ServerName};Database=master;Trusted_Connection=true;TrustServerCertificate=True";
        private static readonly string AppConnectionString = $"Server={ServerName};Database={DatabaseName};Trusted_Connection=true;TrustServerCertificate=True";

        private readonly SqlConnection cn = new SqlConnection();
        private readonly SqlCommand cd = new SqlCommand();
        private SqlDataAdapter da;

        public SqlDataReader dr;
        public DataSet ds;
        public DataTable dt;

        private void EnsureDatabaseExists()
        {
            using (SqlConnection masterConnection = new SqlConnection(MasterConnectionString))
            using (SqlCommand createDatabaseCommand = new SqlCommand("IF DB_ID(@databaseName) IS NULL EXEC('CREATE DATABASE [' + @databaseName + ']')", masterConnection))
            {
                createDatabaseCommand.Parameters.AddWithValue("@databaseName", DatabaseName);
                masterConnection.Open();
                createDatabaseCommand.ExecuteNonQuery();
            }
        }

        public void Connect()
        {
            if (cn.State == ConnectionState.Open)
            {
                return;
            }

            EnsureDatabaseExists();
            cn.ConnectionString = AppConnectionString;
            cn.Open();
        }

        public void Disconnect()
        {
            if (cn.State != ConnectionState.Closed)
            {
                cn.Close();
            }
        }

        public void Execute(string sql)
        {
            Connect();
            cd.Connection = cn;
            cd.CommandText = sql;
            cd.ExecuteNonQuery();
            Disconnect();
        }

        public void ExecutePhoto(string sql, byte[] photo)
        {
            Connect();
            cd.Connection = cn;
            cd.CommandText = sql;
            cd.Parameters.Clear();

            if (photo != null)
            {
                cd.Parameters.Add("@BINARIO", SqlDbType.Image);
                cd.Parameters["@BINARIO"].Value = photo;
            }

            cd.ExecuteNonQuery();
            Disconnect();
        }

        public void ListInfo(string sql)
        {
            Connect();
            da = new SqlDataAdapter(sql, cn);
            ds = new DataSet();
            da.Fill(ds);
        }

        public void Consult(string sql)
        {
            Connect();
            cd.CommandText = sql;
            cd.Connection = cn;
            dr = cd.ExecuteReader();
        }
    }
}

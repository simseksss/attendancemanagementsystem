using System;
using System.Data;
using System.Data.SqlClient;

namespace attendancemanagementsystem
{
    public class Baglanti
    {
        public string ConnectionString { get; private set; }

        // Parametresiz yapıcı (varsayılan bağlantı)
        public Baglanti()
        {
            ConnectionString = "Data Source=localhost;Initial Catalog=Attendance_Management_System;Integrated Security=True;";
        }

        // Parametreli yapıcı (dinamik bağlantı)
        public Baglanti(string server, string database, bool integratedSecurity)
        {
            ConnectionString = $"Data Source={server};Initial Catalog={database};Integrated Security={integratedSecurity}";
        }

        // SqlConnection açma metoduyla birlikte işleme yapma
        public SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open(); // Bağlantıyı hemen açıyoruz.
            return connection;
        }

        // SqlConnection kapama metoduyla birlikte işlem sonrası bağlantı kapatma
        public void CloseConnection(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        // Sorgu çalıştırma ve sonucu alma
        public DataTable ExecuteQuery(string query)
        {
            using (SqlConnection connection = GetConnection())  // using bloğu bağlantıyı otomatik kapatır
            {
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
    }
}

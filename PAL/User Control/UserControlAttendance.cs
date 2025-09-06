using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.User_Control
{
    public partial class UserControlAttendance : UserControl
    {
        private Baglanti _baglanti; // Baglanti sınıfından nesne oluşturuluyor

        public UserControlAttendance()
        {
            InitializeComponent();
            _baglanti = new Baglanti(); // Baglanti sınıfından nesne oluşturuluyor
            dataGridViewMarkAttendance.Columns["Column1"].Visible = false;
            dataGridViewMarkAttendance.Columns["Column5"].Visible = false;
        }

        private void comboBoxClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connectionString = _baglanti.ConnectionString; // Baglanti sınıfından bağlantı string'ini alıyoruz

            if (comboBoxClass.SelectedIndex != -1) // Sınıf seçiliyse
            {
                string selectedClass = comboBoxClass.SelectedItem.ToString();
                string selectedDate = dateTimePickerDate.Text;

                // Tarih ve sınıf seçili olduğunda, veritabanından doğru verileri çekmek için sorgu
                string query = @"
        SELECT Student_Table.Student_ID, Student_Name, Student_Reg, 
               ISNULL(Attendance_Status, 'Absent') AS Attendance_Status
        FROM Student_Table
        LEFT JOIN Attendance_Table 
            ON Student_Table.Student_ID = Attendance_Table.Student_ID 
            AND Attendance_Table.Attendance_Date = @AttendanceDate
        INNER JOIN Class_Table 
            ON Class_Table.Class_ID = Student_Table.Class_ID
        WHERE Class_Name = @ClassName;";

                var parameters = new Dictionary<string, object>
        {
            { "@AttendanceDate", selectedDate },
            { "@ClassName", selectedClass }
        };

                // Veritabanı bağlantısını açalım ve sorguyu çalıştıralım
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);

                    // Parametreleri ekleyelim
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceDate", selectedDate);
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@ClassName", selectedClass);

                    DataTable dataTable = new DataTable();
                    try
                    {
                        dataAdapter.Fill(dataTable);
                        if (dataTable.Rows.Count == 0)
                        {
                            MessageBox.Show("Veri bulunamadı. Lütfen sınıf ve tarihi kontrol edin.");
                        }
                        else
                        {
                            // DataGridView'e verileri bağlayalım
                            dataGridViewMarkAttendance.DataSource = dataTable;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir sınıf seçin.");
            }
        }



        private void dataGridViewMarkAttendance_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (comboBoxClass.SelectedIndex != -1)
            {
                string connectionString = _baglanti.ConnectionString;
                string selectedDate = dateTimePickerDate.Text;
                string selectedClass = comboBoxClass.SelectedItem.ToString();

                // Devamsızlık durumu verilerini güncelleme
                foreach (DataGridViewRow row in dataGridViewMarkAttendance.Rows)
                {
                    if (row.Cells["Column1"].Value != null) // Null kontrolü ekleyelim
                    {
                        string studentID = row.Cells["Column1"].Value.ToString();
                        string query = @"
                SELECT Attendance_Status 
                FROM Attendance_Table
                WHERE Student_ID = @StudentID AND Attendance_Date = @AttendanceDate;";

                        // Parametreleri doğrudan ekliyoruz
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            SqlCommand command = new SqlCommand(query, connection);
                            command.Parameters.AddWithValue("@StudentID", studentID);
                            command.Parameters.AddWithValue("@AttendanceDate", selectedDate);

                            connection.Open();
                            var result = command.ExecuteScalar(); // Devamsızlık durumunu al

                            // Sonuç null ise "Absent", değilse "Present"
                            string status = result?.ToString() ?? "Absent";

                            // İşaretleme işlemi
                            row.Cells["Column4"].Value = (status == "Present");
                        }
                    }
                }
            }
        }


        public object ExecuteScalar(string query, string connectionString, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Parametreleri ekleyin
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }

                connection.Open();
                return command.ExecuteScalar(); // Sadece bir değer döndürür
            }
        }

        private void comboBoxClass_Click(object sender, EventArgs e)
        {
            comboBoxClass.Items.Clear();
            string connectionString = _baglanti.ConnectionString; // Baglanti sınıfından bağlantı string'ini alıyoruz
            FillComboBox("SELECT DISTINCT(Class_Name) from Class_Table;", comboBoxClass, connectionString);
        }

        // ComboBox'a veri ekleyen metot
        private void FillComboBox(string query, ComboBox comboBox, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = null;

                try
                {
                    connection.Open();
                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        comboBox.Items.Add(reader[0].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                finally
                {
                    reader?.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = _baglanti.ConnectionString; // Baglanti sınıfından bağlantı string'ini alıyoruz
                string selectedDate = dateTimePickerDate.Text;  // Seçilen tarihi alıyoruz

                // DataGridView'deki her satır için işlemi gerçekleştiriyoruz
                foreach (DataGridViewRow row in dataGridViewMarkAttendance.Rows)
                {
                    // Eğer yeni satırsa (boş satır) işlemi atla
                    if (row.IsNewRow) continue;

                    // Öğrenci ID'sini alıyoruz (örneğin Column1 öğrenci ID'sini tutuyor)
                    var studentID = row.Cells["Column1"].Value.ToString();

                    // Checkbox durumunu doğru şekilde alıyoruz. Column4'teki checkbox'ı kontrol et
                    bool isPresent = Convert.ToBoolean(row.Cells["Column4"].EditedFormattedValue); // EditedFormattedValue ile al

                    string status = isPresent ? "Present" : "Absent"; // Eğer işaretli ise "Present", değilse "Absent"

                    // Önce kaydın var olup olmadığını kontrol ediyoruz
                    string checkQuery = "SELECT COUNT(*) FROM Attendance_Table WHERE Student_ID = @Student_ID AND Attendance_Date = @Attendance_Date";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                        checkCommand.Parameters.AddWithValue("@Student_ID", int.Parse(studentID));
                        checkCommand.Parameters.AddWithValue("@Attendance_Date", selectedDate);

                        connection.Open();

                        int existingRecordCount = (int)checkCommand.ExecuteScalar(); // Kayıt var mı diye kontrol et

                        if (existingRecordCount > 0)
                        {
                            // Eğer kayıt varsa, güncelleme işlemi yapıyoruz
                            string updateQuery = "UPDATE Attendance_Table SET Attendance_Status = @Attendance_Status WHERE Student_ID = @Student_ID AND Attendance_Date = @Attendance_Date";
                            SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                            updateCommand.Parameters.AddWithValue("@Attendance_Status", status);
                            updateCommand.Parameters.AddWithValue("@Student_ID", int.Parse(studentID));
                            updateCommand.Parameters.AddWithValue("@Attendance_Date", selectedDate);

                            updateCommand.ExecuteNonQuery(); // Kaydı güncelle
                        }
                        else
                        {
                            // Eğer kayıt yoksa, yeni kayıt ekliyoruz
                            string insertQuery = "INSERT INTO Attendance_Table (Student_ID, Attendance_Date, Attendance_Status) VALUES (@Student_ID, @Attendance_Date, @Attendance_Status)";
                            SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                            insertCommand.Parameters.AddWithValue("@Student_ID", int.Parse(studentID));
                            insertCommand.Parameters.AddWithValue("@Attendance_Date", selectedDate);
                            insertCommand.Parameters.AddWithValue("@Attendance_Status", status);

                            insertCommand.ExecuteNonQuery(); // Yeni kaydı ekle
                        }
                    }
                }

                // Tüm işlemler tamamlandığında başarı mesajı gösteriyoruz
                MessageBox.Show("Devamsızlık bilgileri başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Hata durumunda kullanıcıya mesaj veriyoruz
                MessageBox.Show("Hata: " + ex.Message);
            }
        }




    }
}

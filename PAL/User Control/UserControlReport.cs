using attendancemanagementsystem.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.User_Control
{
    public partial class UserControlReport : UserControl
    {
        private readonly Baglanti _baglanti;
        public UserControlReport()
        {
            InitializeComponent();
            _baglanti = new Baglanti();  // Bağlantıyı burada başlatıyoruz
        }

        public void FirstTab()
        {
            tabControlReport.SelectedTab = tabPageClassReport;
        }

        private void pictureBoxPrint_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxPrint, "Print");
        }

        private void pictureBoxPrint1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxPrint1, "Print");
        }

        // Sınıf seçildiğinde sınıfları dolduruyor
        private void comboBoxClass_Click(object sender, EventArgs e)
        {
            comboBoxClass.Items.Clear();
            Attendance.Attendance.FillComboBox("SELECT DISTINCT(Class_Name) from Class_Table;", comboBoxClass, _baglanti.ConnectionString);
        }

        // Öğrenci numarası seçiminden önce sınıf seçimi kontrolü
        private void comboBoxClass1_Click(object sender, EventArgs e)
        {
            comboBoxClass1.Items.Clear();
            Attendance.Attendance.FillComboBox("SELECT DISTINCT(Class_Name) from Class_Table;", comboBoxClass1, _baglanti.ConnectionString);
        }

        // Öğrenci numarası seçiminden önce sınıf seçimi kontrolü ve öğrencileri dolduruyor
        private void comboBoxRegNo_Click(object sender, EventArgs e)
        {
            // Sınıf seçili mi kontrol et
            if (comboBoxClass1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce bir sınıf seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string selectedClass = comboBoxClass1.SelectedItem.ToString();
                comboBoxRegNo.Items.Clear(); // Önceki verileri temizle

                // SQL sorgusunu oluştur
                string query = "SELECT DISTINCT(Student_Reg) FROM Student_Table " +
                               "INNER JOIN Class_Table ON Student_Table.Class_ID = Class_Table.Class_ID " +
                               "WHERE Class_Name = @ClassName;";

                // Parametreyi ayarla
                var parameters = new Dictionary<string, object>
        {
            { "@ClassName", selectedClass }
        };

                // Veritabanından öğrenci numaralarını al
                using (SqlConnection conn = new SqlConnection(_baglanti.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Parametreleri ekle
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }

                    SqlDataReader reader = cmd.ExecuteReader();

                    // ComboBox'a verileri ekle
                    while (reader.Read())
                    {
                        comboBoxRegNo.Items.Add(reader["Student_Reg"].ToString());
                    }

                    reader.Close();
                }

                // Eğer öğrenci numarası eklenmediyse kullanıcıyı bilgilendir
                if (comboBoxRegNo.Items.Count == 0)
                {
                    MessageBox.Show("Bu sınıf için öğrenci numarası bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Sınıf seçildikçe, verileri çekiyoruz
        private void comboBoxClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxClass.SelectedIndex != -1)
            {
                var query = "SELECT Student_Name, Student_Reg, Class_Name, Attendance_Date, Attendance_Status " +
            "FROM Student_Table " +
            "INNER JOIN Attendance_Table ON Student_Table.Student_ID = Attendance_Table.Student_ID " +
            "INNER JOIN Class_Table ON Class_Table.Class_ID = Student_Table.Class_ID " +
            "WHERE Attendance_Date LIKE @AttendanceDate AND Class_Name = @ClassName;";

                var parameters = new Dictionary<string, object>
{
    { "@AttendanceDate", dateTimePickerDate.Text + "%" },
    { "@ClassName", comboBoxClass.SelectedItem.ToString() }
};

                Attendance.Attendance.DisplayAndSearchAllData(
    "SELECT Student_Name, Student_Reg, Class_Name, Attendance_Date, Attendance_Status FROM Student_Table INNER JOIN Attendance_Table ON Student_Table.Student_ID = Attendance_Table.Student_ID INNER JOIN Class_Table ON Class_Table.Class_ID = Student_Table.Class_ID WHERE Attendance_Date LIKE '" + dateTimePickerDate.Text + "%' AND Class_Name = '" + comboBoxClass.SelectedItem.ToString() + "';",
    dataGridViewClassReport,
    _baglanti.ConnectionString);  // connectionString parametresi burada

            }
        }


        private void comboBoxRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxClass1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce bir sınıf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxRegNo.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir öğrenci numarası seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"
        SELECT 
            Student_Name, 
            Student_Reg, 
            Class_Name, 
            Attendance_Date, 
            Attendance_Status 
        FROM 
            Student_Table 
        INNER JOIN Attendance_Table ON Student_Table.Student_ID = Attendance_Table.Student_ID 
        INNER JOIN Class_Table ON Class_Table.Class_ID = Student_Table.Class_ID 
        WHERE 
            Attendance_Date = @AttendanceDate 
            AND Class_Name = @ClassName 
            AND Student_Reg = @StudentReg;";

            try
            {
                using (SqlConnection connection = new SqlConnection(_baglanti.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parametreleri tanımla
                        command.Parameters.AddWithValue("@AttendanceDate", dateTimePickerDate1.Value.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@ClassName", comboBoxClass1.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@StudentReg", comboBoxRegNo.SelectedItem.ToString());

                        // Veriyi DataTable'a doldur
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // DataGridView'e bağla
                        dataGridViewStudentReport.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        // Sınıf ve öğrenci numarası seçimi sonrası veri görüntüleme
        private void comboBoxClass1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxClass1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir sınıf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Ay ve yılı al
                string year = dateTimePickerDate1.Value.Year.ToString();
                string month = dateTimePickerDate1.Value.Month.ToString("D2"); // Ayı 2 basamağa tamamla (örneğin 03, 04, 05...)

                // Sorgu
                string query = @"
            SELECT 
                Student_Name, 
                Student_Reg, 
                Class_Name, 
                Attendance_Date, 
                Attendance_Status 
            FROM 
                Student_Table 
            INNER JOIN Attendance_Table ON Student_Table.Student_ID = Attendance_Table.Student_ID 
            INNER JOIN Class_Table ON Class_Table.Class_ID = Student_Table.Class_ID 
            WHERE 
                YEAR(Attendance_Date) = @Year 
                AND MONTH(Attendance_Date) = @Month
                AND Class_Name = @ClassName;";

                // SQL bağlantısı ve parametreler
                using (SqlConnection connection = new SqlConnection(_baglanti.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parametreleri tanımla
                        command.Parameters.AddWithValue("@Year", year);
                        command.Parameters.AddWithValue("@Month", month);
                        command.Parameters.AddWithValue("@ClassName", comboBoxClass1.SelectedItem.ToString());

                        // Veriyi DataTable'a doldur
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // DataGridView'e bağla
                        dataGridViewClassReport.DataSource = dataTable;
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Tarih formatı geçersiz. Lütfen doğru bir tarih seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Raporu yazdırma işlemi
        private void pictureBoxPrint_Click(object sender, EventArgs e)
        {
            if (comboBoxClass.SelectedIndex != -1)
            {
                var present = dataGridViewClassReport.Rows.Cast<DataGridViewRow>()
                                .Count(row => row.Cells["Column5"].Value.ToString() == "Present");
                var absent = dataGridViewClassReport.Rows.Cast<DataGridViewRow>()
                                .Count(row => row.Cells["Column5"].Value.ToString() == "Absent");

                ktReport1.Clear();
                ktReport1.AddImage(Resources._4_teknikbilimler, "width=100,style='float:right'");
                ktReport1.AddString("<h1>Uludag University</h1>");
                ktReport1.AddString("<h2><i>" + comboBoxClass.SelectedItem.ToString() + "</i></h2>");
                ktReport1.AddLineBreak();
                ktReport1.AddDatagridView(dataGridViewClassReport); 
                ktReport1.AddLineBreak();
                ktReport1.AddString("Total Student: " + dataGridViewClassReport.Rows.Count.ToString());
                ktReport1.AddLineBreak();
                ktReport1.AddString("Presents Students: " + present.ToString());
                ktReport1.AddLineBreak();
                ktReport1.AddString("Absents Students: " + absent.ToString());
                ktReport1.ShowPrintPreviewDialog();
            }
        }

        private void pictureBoxPrint1_Click(object sender, EventArgs e)
        {
            if (comboBoxClass1.SelectedIndex != -1 && comboBoxRegNo.SelectedIndex != -1)
            {
                var present = dataGridViewStudentReport.Rows.Cast<DataGridViewRow>()
                                .Count(row => row.Cells["Column10"].Value.ToString() == "Present");
                var absent = dataGridViewStudentReport.Rows.Cast<DataGridViewRow>()
                                .Count(row => row.Cells["Column10"].Value.ToString() == "Absent");

                ktReport1.Clear();
                ktReport1.AddImage(Resources._4_teknikbilimler, "width=100,style='float:right'");
                ktReport1.AddString("<h1>Uludag University</h1>");
                ktReport1.AddString("<h2><i>" + comboBoxClass.SelectedItem.ToString() + "</i></h2>");
                ktReport1.AddLineBreak();
                ktReport1.AddDatagridView(dataGridViewStudentReport);
                ktReport1.AddLineBreak();
                ktReport1.AddString("Total Student: " + dataGridViewStudentReport.Rows.Count.ToString());
                ktReport1.AddLineBreak();
                ktReport1.AddString("Present : " + present.ToString());
                ktReport1.AddLineBreak();
                ktReport1.AddString("Absent : " + absent.ToString());
                ktReport1.ShowPrintPreviewDialog();
            }
        }
    }
}
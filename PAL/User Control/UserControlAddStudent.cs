using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.User_Control
{
    public partial class UserControlAddStudent : UserControl
    {
        private readonly Baglanti _baglanti;  // Baglanti sınıfından bir örnek
        private string SID = "", gender = "";

        public UserControlAddStudent()
        {
            InitializeComponent();
            _baglanti = new Baglanti();  // Baglanti sınıfını başlat
        }

        public void ClearTextBox()
        {
            textBoxName.Clear();
            textBoxRegNo.Clear();
            comboBoxClass.SelectedIndex = -1;
            radioButtonMale.Checked = false;
            radioButtonFemale.Checked = false;
            tabControlAddStudent.SelectedTab = tabPageAddStudent;
        }

        private void ClearTextBox1()
        {
            textBoxName1.Clear();
            textBoxRegNo1.Clear();
            comboBoxClass1.SelectedIndex = -1;
            radioButtonMale1.Checked = false;
            radioButtonFemale1.Checked = false;
            SID = "";
        }

        private void pictureBoxSearch_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxSearch, "Search");
        }

        private void tabPageSearchStudent_Enter(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            comboBoxSearchBy.SelectedIndex = -1;
            Attendance.Attendance.DisplayAndSearchAllData(
                "SELECT Student_ID, Student_Name, Student_Reg, Student_Gender, Class_Name " +
                "FROM Student_Table INNER JOIN Class_Table ON Student_Table.Class_ID = Class_Table.Class_ID;",
                dataGridViewStudent, _baglanti.ConnectionString
            );
            dataGridViewStudent.Columns[0].Visible = false;
            labelCountStudent.Text = dataGridViewStudent.Rows.Count.ToString();
        }

        private void tabPageAddStudent_Enter(object sender, EventArgs e)
        {
            ClearTextBox1();
        }

        private void tabPageAddStudent_Leave(object sender, EventArgs e)
        {
            ClearTextBox();
        }

        private void tabPageUPStudent_Leave(object sender, EventArgs e)
        {
            ClearTextBox1();
        }

        private void comboBoxClass_Click(object sender, EventArgs e)
        {
            comboBoxClass.Items.Clear();
            Attendance.Attendance.FillComboBox("SELECT DISTINCT(Class_Name) FROM Class_Table;", comboBoxClass, _baglanti.ConnectionString);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string gender = "";
            if (radioButtonMale.Checked)
                gender = "Male";
            if (radioButtonFemale.Checked)
                gender = "Female";

            if (textBoxName.Text.Trim() == string.Empty || textBoxRegNo.Text.Trim() == string.Empty || comboBoxClass.SelectedIndex == -1)
            {
                MessageBox.Show("First fill out all fields", "Required all fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (radioButtonMale.Checked == false && radioButtonFemale.Checked == false)
            {
                MessageBox.Show("First fill out all fields", "Required all fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                bool check = Attendance.Attendance.AddStudent(
                    textBoxName.Text.Trim(),
                    textBoxRegNo.Text.Trim(),
                    comboBoxClass.SelectedItem.ToString(),
                    gender,
                    _baglanti.ConnectionString
                );

                if (check)
                {
                    // Loglama işlemi
                    LogHelper.LogAction("Öğrenci Ekleme", "Admin", $"Ad: {textBoxName.Text}, Kayıt No: {textBoxRegNo.Text}, Sınıf: {comboBoxClass.SelectedItem}", DateTime.Now);
                    ClearTextBox();
                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (comboBoxSearchBy.SelectedIndex == 0)
                Attendance.Attendance.DisplayAndSearchAllData(
                    "SELECT Student_ID, Student_Name, Student_Reg, Student_Gender, Class_Name " +
                    "FROM Student_Table INNER JOIN Class_Table ON Student_Table.Class_ID = Class_Table.Class_ID " +
                    "WHERE Student_Name LIKE '%" + textBoxSearch.Text.Trim() + "%';",
                    dataGridViewStudent, _baglanti.ConnectionString
                );
            if (comboBoxSearchBy.SelectedIndex == 1)
                Attendance.Attendance.DisplayAndSearchAllData(
                    "SELECT Student_ID, Student_Name, Student_Reg, Student_Gender, Class_Name " +
                    "FROM Student_Table INNER JOIN Class_Table ON Student_Table.Class_ID = Class_Table.Class_ID " +
                    "WHERE Student_Reg LIKE '%" + textBoxSearch.Text.Trim() + "%';",
                    dataGridViewStudent, _baglanti.ConnectionString
                );
            if (comboBoxSearchBy.SelectedIndex == 2)
                Attendance.Attendance.DisplayAndSearchAllData(
                    "SELECT Student_ID, Student_Name, Student_Reg, Student_Gender, Class_Name " +
                    "FROM Student_Table INNER JOIN Class_Table ON Student_Table.Class_ID = Class_Table.Class_ID " +
                    "WHERE Class_Name LIKE '%" + textBoxSearch.Text.Trim() + "%';",
                    dataGridViewStudent, _baglanti.ConnectionString
                );
        }

        private void dataGridViewStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridViewStudent.Rows[e.RowIndex];
                SID = row.Cells["Column1"].Value.ToString();  // Doğru sütun adıyla değiştirin
                textBoxName1.Text = row.Cells["Column2"].Value.ToString();
                textBoxRegNo1.Text = row.Cells["Column3"].Value.ToString();

                comboBoxClass1.Items.Clear();
                Attendance.Attendance.FillComboBox("SELECT DISTINCT(Class_Name) FROM Class_Table;", comboBoxClass1, _baglanti.ConnectionString);
                comboBoxClass1.SelectedItem = row.Cells["Column4"].Value.ToString();

                if (row.Cells["Column5"] != null && row.Cells["Column5"].Value != null)
                {
                    if (row.Cells["Column5"].Value.ToString() == "Male")
                    {
                        radioButtonMale1.Checked = true;
                    }
                    else if (row.Cells["Column5"].Value.ToString() == "Female")
                    {
                        radioButtonFemale1.Checked = true;
                    }
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (SID != "")
            {
                string gender = "";
                if (radioButtonMale1.Checked)
                    gender = "Male";
                if (radioButtonFemale1.Checked)
                    gender = "Female";

                if (textBoxName1.Text.Trim() == string.Empty || textBoxRegNo1.Text.Trim() == string.Empty || comboBoxClass1.SelectedIndex == -1)
                {
                    MessageBox.Show("First fill out all fields", "Required all fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (radioButtonMale1.Checked == false && radioButtonFemale1.Checked == false)
                {
                    MessageBox.Show("First fill out all fields", "Required all fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    bool check = Attendance.Attendance.UpdateStudent(
                        SID,
                        textBoxName1.Text.Trim(),
                        textBoxRegNo1.Text.Trim(),
                        comboBoxClass1.SelectedItem.ToString(),
                        gender,
                        _baglanti.ConnectionString
                    );

                    if (check)
                    {
                        // Loglama işlemi
                        LogHelper.LogAction("Öğrenci Güncelleme", "Admin", $"Öğrenci ID: {SID}, Yeni Ad: {textBoxName1.Text}, Yeni Kayıt No: {textBoxRegNo1.Text}, Yeni Sınıf: {comboBoxClass1.SelectedItem}", DateTime.Now);
                        ClearTextBox1();
                    }
                }
            }
            else
            {
                MessageBox.Show("First select row from table", "Select row", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (SID != "")
            {
                DialogResult dialogResult = MessageBox.Show("Are you want to delete this Student?", "Delete Student", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    bool check = Attendance.Attendance.DeleteStudent(SID, _baglanti.ConnectionString);

                    if (check)
                    {
                        // Loglama işlemi
                        LogHelper.LogAction("Öğrenci Silme", "Admin", $"Öğrenci ID: {SID} silindi", DateTime.Now);
                        ClearTextBox1();
                    }
                }
            }
            else
            {
                MessageBox.Show("First select row from table", "Select row", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}

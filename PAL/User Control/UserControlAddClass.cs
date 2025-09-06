using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.User_Control
{
    public partial class UserControlAddClass : UserControl
    {
        private readonly Baglanti _baglanti;
        private string CID = "";

        public UserControlAddClass()
        {
            InitializeComponent();
            _baglanti = new Baglanti();
        }

        private void IntegerType(KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back))
                e.Handled = true;
        }

        public void ClearTextBox()
        {
            textBoxName.Clear();
            textBoxHmStudent.Clear();
            textBoxMale.Clear();
            textBoxFemale.Clear();
            tabControlAddClass.SelectedTab = tabPageAddClass;
            LogHelper.LogScreenChange("Admin", "Add Class", DateTime.Now); // Ekran değişimi loglanıyor.
        }

        private void ClearTextBox1()
        {
            textBoxName1.Clear();
            textBoxHmStudent1.Clear();
            textBoxMale1.Clear();
            textBoxFemale1.Clear();
            CID = "";
        }

        private void pictureBoxSearch_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxSearch, "Search ");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || string.IsNullOrWhiteSpace(textBoxHmStudent.Text) || string.IsNullOrWhiteSpace(textBoxMale.Text) || string.IsNullOrWhiteSpace(textBoxFemale.Text))
            {
                MessageBox.Show("Please fill out all fields.", "Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                bool check = Attendance.Attendance.AddClass(textBoxName.Text.Trim(), textBoxHmStudent.Text.Trim(), textBoxMale.Text.Trim(), textBoxFemale.Text.Trim(), _baglanti.ConnectionString);

                if (check)
                {
                    LogHelper.LogProcessAction("Admin", "Add Class", DateTime.Now); // Sınıf ekleme işlemi loglanıyor.
                    ClearTextBox();
                }
            }
        }

        private void tabPageUPClass_Leave(object sender, EventArgs e)
        {
            ClearTextBox1();
        }

        private void tabPageSearchClass_Enter(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            Attendance.Attendance.DisplayAndSearchAllData("SELECT * FROM Class_Table;", dataGridViewClass, _baglanti.ConnectionString);
            dataGridViewClass.Columns[0].Visible = false;
            labelCountClass.Text = dataGridViewClass.Rows.Count.ToString();
            LogHelper.LogScreenChange("Admin", "Search Class", DateTime.Now); // Search Class sekmesine geçiş loglanıyor.
        }

        private void tabControlAddClass_Enter(object sender, EventArgs e)
        {
            ClearTextBox1();
        }

        private void tabControlAddClass_Leave(object sender, EventArgs e)
        {
            ClearTextBox();
        }

        private void textBoxHmStudent_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxMale_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxFemale_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxHmStudent1_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxMale1_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxFemale1_KeyPress(object sender, KeyPressEventArgs e)
        {
            IntegerType(e);
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            Attendance.Attendance.DisplayAndSearchAllData("SELECT * FROM Class_Table WHERE Class_Name LIKE '%" + textBoxSearch.Text + "%';", dataGridViewClass, _baglanti.ConnectionString);
            LogHelper.LogProcessAction("Admin", "Search Class", DateTime.Now); // Search işlemi loglanıyor.
        }

        private void dataGridViewClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridViewClass.Rows[e.RowIndex];
                CID = row.Cells[0].Value.ToString();
                textBoxName1.Text = row.Cells[1].Value.ToString();
                textBoxHmStudent1.Text = row.Cells[2].Value.ToString();
                textBoxMale1.Text = row.Cells[3].Value.ToString();
                textBoxFemale1.Text = row.Cells[4].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (CID != "")
            {
                if (string.IsNullOrWhiteSpace(textBoxName1.Text) || string.IsNullOrWhiteSpace(textBoxHmStudent1.Text) || string.IsNullOrWhiteSpace(textBoxMale1.Text) || string.IsNullOrWhiteSpace(textBoxFemale1.Text))
                {
                    MessageBox.Show("Please fill out all fields.", "Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    bool check = Attendance.Attendance.UpdateClass(CID, textBoxName1.Text.Trim(), textBoxHmStudent1.Text.Trim(), textBoxMale1.Text.Trim(), textBoxFemale1.Text.Trim(), _baglanti.ConnectionString);

                    if (check)
                    {
                        LogHelper.LogProcessAction("Admin", "Update Class", DateTime.Now); // Sınıf güncelleme işlemi loglanıyor.
                        ClearTextBox1();
                    }
                }
            }
            else
                MessageBox.Show("Please select a row from the table.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (CID != "")
            {
                if (string.IsNullOrWhiteSpace(textBoxName1.Text) || string.IsNullOrWhiteSpace(textBoxHmStudent1.Text) || string.IsNullOrWhiteSpace(textBoxMale1.Text) || string.IsNullOrWhiteSpace(textBoxFemale1.Text))
                {
                    MessageBox.Show("Please fill out all fields.", "Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show("Do you want to delete this class?", "Delete Class", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResult == DialogResult.Yes)
                    {
                        bool check = Attendance.Attendance.DeleteClass(CID, _baglanti.ConnectionString);

                        if (check)
                        {
                            LogHelper.LogProcessAction("Admin", "Delete Class", DateTime.Now); // Sınıf silme işlemi loglanıyor.
                            ClearTextBox1();
                        }
                    }
                }
            }
            else
                MessageBox.Show("Please select a row from the table.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

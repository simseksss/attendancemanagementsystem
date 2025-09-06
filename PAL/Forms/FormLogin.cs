using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.Forms
{
    public partial class FormLogin : Form
    {
        private Baglanti _baglanti;
        private DateTime loginTime;

        public FormLogin()
        {
            InitializeComponent();
            // Dinamik bağlantı dizesi ile Baglanti nesnesi oluşturma
            _baglanti = new Baglanti("localhost", "Attendance_Management_System", true);
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string Check = Attendance.Attendance.IsValidNamePass(textBoxName.Text.Trim(), textBoxPassword.Text.Trim(), _baglanti.ConnectionString);
            loginTime = DateTime.Now; // Giriş zamanını alıyoruz

            if (textBoxName.Text.Trim() != string.Empty && textBoxPassword.Text.Trim() != string.Empty)
            {
                if (Check != "")
                {
                    // Başarılı giriş
                    FormMain formMain = new FormMain();
                    formMain.Username = textBoxName.Text;
                    formMain.Role = Check;
                    textBoxName.Clear();
                    textBoxPassword.Clear();
                    pictureBoxHide_Click(sender, e);
                    textBoxName.Focus();
                    pictureBoxError.Hide();
                    labelError.Hide();
                    formMain.ShowDialog();

                    // Log kaydını tutalım
                    LogHelper.Log("Başarılı giriş. Kullanıcı: " + textBoxName.Text + " Rol: " + Check + " Zaman: " + loginTime.ToString("dd.MM.yyyy HH:mm:ss"));
                }
                else
                {
                    // Başarısız giriş
                    pictureBoxError.Show();
                    labelError.Show();
                    MessageBox.Show("Giriş Yapılamadı: " + loginTime.ToString("dd.MM.yyyy HH:mm:ss"), "Giriş Başarısız");

                    // Hata log kaydını tutalım
                    LogHelper.Log("Başarısız giriş. Kullanıcı: " + textBoxName.Text + " Zaman: " + loginTime.ToString("dd.MM.yyyy HH:mm:ss") + " Hata: " + "Geçersiz kullanıcı adı veya şifre.");
                }
            }
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            pictureBoxHide.Hide();
            pictureBoxError.Hide();
            labelError.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void pictureBoxShow_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxShow, "Show Password");
        }

        private void pictureBoxHide_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxHide, "Hide Password");
        }

        private void pictureBoxShow_Click(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = false;
            pictureBoxShow.Hide();
            pictureBoxHide.Show();
        }

        private void pictureBoxHide_Click(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = true;
            pictureBoxShow.Show();
            pictureBoxHide.Hide();
        }

        private void pictureBoxClose_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxHide, "Close");
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            toolTip.SetToolTip(pictureBoxMinimize, "Minimize");
        }

        private void textBoxName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                e.SuppressKeyPress = true;
        }

        private void textBoxName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SelectNextControl(ActiveControl, true, true, true, true);
                e.Handled = true;
            }
        }

        private void textBoxPassword_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                e.SuppressKeyPress = true;
        }

        private void textBoxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                buttonLogin.PerformClick();
                e.Handled |= true;
            }
        }

        private void labelFP_Click(object sender, EventArgs e)
        {
            FormForgotPassword FormForgotPassword = new FormForgotPassword();
            FormForgotPassword.ShowDialog();
        }
    }
}

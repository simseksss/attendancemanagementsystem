using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Windows.Forms;
using System.Drawing;
using System.Data;

namespace attendancemanagementsystem.PAL.Forms
{
    public partial class FormForgotPassword : Form
    {
        private readonly Baglanti _baglanti;  // Baglanti sınıfından bir örnek

        public FormForgotPassword()
        {
            InitializeComponent();
            _baglanti = new Baglanti();  // Baglanti sınıfını başlat
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pictureBoxClose_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxClose, "Close");
        }

        private void textBoxEmail_Enter(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "trump@gmail.com")
            {
                textBoxEmail.Clear();
                textBoxEmail.ForeColor = Color.Black;
            }
            if (!IsValidEmail(textBoxEmail.Text.Trim()) || textBoxEmail.Text.Trim() == "trump@gmail.com")
                pictureBoxError.Show();
            else
                pictureBoxError.Hide();
        }

        private void textBoxEmail_Leave(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == string.Empty)
            {
                textBoxEmail.Text = "trump@gmail.com";
                textBoxEmail.ForeColor = Color.DarkGray;
            }

            if (!IsValidEmail(textBoxEmail.Text.Trim()) || textBoxEmail.Text.Trim() == "trump@gmail.com")
                pictureBoxError.Show();
            else
                pictureBoxError.Hide();
        }

        private void pictureBoxError_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxError, "Invalid Email!");
        }

        private void buttonVerify_Click(object sender, EventArgs e)
        {
            if (IsValidEmail(textBoxEmail.Text.Trim()))
            {
                // Email doğrulandı, log kaydını ekleyelim
                LogHelper.LogAction("Email doğrulandı", "System", "Geçerli email: " + textBoxEmail.Text.Trim(), DateTime.Now);

                string userName = GetUserInfo("SELECT User_Name FROM User_Table WHERE User_Email = @Email");
                string password = GetUserInfo("SELECT User_Pass FROM User_Table WHERE User_Email = @Email");

                if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password))
                {
                    // Kullanıcı bilgileri bulundu, log kaydını ekleyelim
                    LogHelper.LogAction("Kullanıcı bilgisi bulundu", "System", "Kullanıcı adı: " + userName, DateTime.Now);

                    MessageBox.Show("Your Username is " + userName + " and Password is " + password + ".", "System Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Kullanıcı bulunamadı, log kaydını ekleyelim
                    LogHelper.LogError("System", "No user found with email: " + textBoxEmail.Text.Trim(), DateTime.Now);

                    MessageBox.Show("No user found with this email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Geçersiz email, log kaydını ekleyelim
                LogHelper.LogError("System", "Invalid email entered: " + textBoxEmail.Text.Trim(), DateTime.Now);

                MessageBox.Show("Invalid email format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetUserInfo(string query)
        {
            string result = string.Empty;

            // Bağlantıyı alıyoruz
            using (SqlConnection connection = _baglanti.GetConnection())
            {
                try
                {
                    // Sorguyu çalıştırıyoruz
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        string email = textBoxEmail.Text.Trim().ToLower();  // Küçük harfe dönüştürme
                        LogHelper.LogAction("Query: " + query, "System", "Email parameter: " + email, DateTime.Now);
                        command.Parameters.AddWithValue("@Email", email);  // Parametreyi ekleyelim
                        var data = command.ExecuteScalar();  // Tek bir değeri döndüren sorgu
                        if (data != null)
                        {
                            result = data.ToString();  // Veriyi döndür
                            LogHelper.LogAction("User info found", "System", "User info: " + result, DateTime.Now);
                        }
                        else
                        {
                            LogHelper.LogError("System", "No user found with email: " + email, DateTime.Now);  // Loglama
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.LogError("System", "Error fetching data for email: " + textBoxEmail.Text.Trim() + " - " + ex.Message, DateTime.Now);  // Hata loglama
                }
                finally
                {
                    // Bağlantıyı kapatıyoruz
                    _baglanti.CloseConnection(connection);
                }
            }

            return result;
        }

        private void FormForgotPassword_Load(object sender, EventArgs e)
        {
            pictureBoxError.Hide();
        }
    }
}

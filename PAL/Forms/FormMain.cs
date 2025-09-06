using attendancemanagementsystem.PAL.User_Control;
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
    public partial class FormMain : Form
    {
        private Baglanti _baglanti;
        private DateTime logoutTime;
        private DateTime loginTime;

        public string Username { get; internal set; }
        public string Role { get; internal set; }

        public FormMain()
        {
            InitializeComponent();
            timerDateAndTime.Start();
            _baglanti = new Baglanti();  // Baglanti sınıfından bir örnek oluşturuyoruz.
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            loginTime = DateTime.Now;
            panelExpand.Hide();
            labelUsername.Text = Username;
            labelRole.Text = Role;

            SetRolePermissions(Role);

            // Dashboard'u başlangıçta gösteriyoruz
            ShowControl(userControlDashboard11);

            // Dashboard bilgilerini yüklüyoruz
            userControlDashboard11.Count(); // Bilgileri yükle (Mevcut metoda göre ad değişebilir)

            LogHelper.LogScreenChange(Username, "Ana Ekran", loginTime); // Ana ekran yüklenirken log ekliyoruz.
        }

        private void SetRolePermissions(string role)
        {
            // Tüm butonları önce gizle
            buttonDashboard.Hide();
            buttonAddClass.Hide();
            buttonAddStudent.Hide();
            buttonRegister.Hide();
            buttonAttendance.Hide();
            buttonReport.Hide();

            // Eğer admin rolündeyse, tüm butonları göster
            if (role == "Admin")
            {
                buttonDashboard.Show();
                buttonAddClass.Show();
                buttonAddStudent.Show();
                buttonRegister.Show();
                buttonAttendance.Show();
                buttonReport.Show();
            }
            // Eğer kullanıcı rolündeyse, sadece Dashboard ve Report butonlarını göster
            else if (role == "User")
            {
                buttonDashboard.Show();
                buttonReport.Show();
            }
            else
            {
                // Eğer rol bilinmiyorsa, hata veya varsayılan bir durum ekleyebilirsiniz.
                MessageBox.Show("Bilinmeyen rol.");
            }
        }




        private void ShowControl(UserControl controlToShow)
        {
            // Tüm UserControl'leri gizleyelim
            userControlDashboard11.Visible = false;
            userControlAttendance1.Visible = false;
            userControlAddClass1.Visible = false;
            userControlAddStudent1.Visible = false;
            userControlReport1.Visible = false;
            userControlRegister1.Visible = false;

            // Gösterilen UserControl'ü görünür yapalım
            controlToShow.Visible = true;
        }

        private void MoveSidePanel(Control button)
        {
            panelSlide.Location = new Point(button.Location.X - button.Location.X, button.Location.Y - 180);
        }

        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you want to Log Out?", " Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                timerDateAndTime.Stop();
                LogHelper.LogAction("Çıkış Yapma", Username, "Çıkış yapılmıştır.", DateTime.Now); // Çıkış işlemi loglanıyor.
                Close();
            }
            else
            {
                panelExpand.Hide();
            }

            logoutTime = DateTime.Now; // Çıkış zamanını alıyoruz

            // Geçirilen süreyi hesaplıyoruz
            TimeSpan duration = logoutTime - loginTime;

            // Log bilgilerini ekrana yazdırıyoruz
            string logMessage = $"Çıkış Yapıldı: {logoutTime.ToString("dd.MM.yyyy HH:mm:ss")}\n" +
                                $"Giriş Zamanı: {loginTime.ToString("dd.MM.yyyy HH:mm:ss")}\n" +
                                $"Çıkış Zamanı: {logoutTime.ToString("dd.MM.yyyy HH:mm:ss")}\n" +
                                $"Geçirilen Süre: {duration.Hours} saat {duration.Minutes} dakika {duration.Seconds} saniye";

            // Log bilgilerini gösteren bir mesaj penceresi açıyoruz
            MessageBox.Show(logMessage, "Çıkış Başarılı");
        }

        private void buttonMinimize_Click(object sender, EventArgs e)
        {
            panelExpand.Hide();
            WindowState = FormWindowState.Minimized;
        }

        private void timerDateAndTime_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            labelTime.Text = now.ToString("F");
        }

        private void buttonDashboard_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonDashboard);
            userControlDashboard11.Count();
            LogHelper.LogScreenChange(Username, "Dashboard", DateTime.Now); // Dashboard ekranına geçiş loglanıyor.
            ShowControl(userControlDashboard11);
        }

        private void buttonAttendance_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonAttendance);
            LogHelper.LogScreenChange(Username, "Attendance", DateTime.Now); // Attendance ekranına geçiş loglanıyor.
            ShowControl(userControlAttendance1);
        }

        private void buttonAddClass_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonAddClass);
            userControlAddClass1.ClearTextBox();
            LogHelper.LogProcessAction(Username, "Yeni Ders Ekleme", DateTime.Now); // Ders ekleme işlemi loglanıyor.
            ShowControl(userControlAddClass1);
        }

        private void buttonAddStudent_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonAddStudent);
            userControlAddStudent1.ClearTextBox();
            LogHelper.LogProcessAction(Username, "Yeni Öğrenci Ekleme", DateTime.Now); // Öğrenci ekleme işlemi loglanıyor.
            ShowControl(userControlAddStudent1);
        }

        private void buttonReport_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonReport);
            userControlReport1.FirstTab();
            LogHelper.LogScreenChange(Username, "Raporlar", DateTime.Now); // Raporlar ekranına geçiş loglanıyor.
            ShowControl(userControlReport1);
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            MoveSidePanel(buttonRegister);
            userControlRegister1.ClearTextBox();
            LogHelper.LogProcessAction(Username, "Yeni Kayıt", DateTime.Now); // Kayıt işlemi loglanıyor.
            ShowControl(userControlRegister1);
        }

        private void pictureBoxExpand_Click(object sender, EventArgs e)
        {
            if (panelExpand.Visible)
                panelExpand.Visible = false;
            else panelExpand.Visible = true;
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerDateAndTime.Stop();  // Timer'ı durduruyoruz.
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace attendancemanagementsystem.PAL.User_Control
{
    public partial class UserControlDashboard1 : UserControl
    {
        private Baglanti _baglanti; // Baglanti sınıfını kullanıyoruz

        public UserControlDashboard1()
        {
            InitializeComponent();
            _baglanti = new Baglanti(); // Baglanti sınıfından nesne oluşturuluyor
        }

        public void Count()
        {
            // Sql bağlantısını Baglanti sınıfından alıyoruz
            string connectionString = _baglanti.ConnectionString;

            labelTotalClasses.Text = Attendance.Attendance.Count("SELECT COUNT(*) FROM Class_Table;", connectionString).ToString();
            labelTotelStudent.Text = Attendance.Attendance.Count("SELECT COUNT(*) FROM Student_Table;", connectionString).ToString();
            labelTotalRole.Text = Attendance.Attendance.Count("SELECT COUNT(*) FROM User_Table;", connectionString).ToString();
        }

        private void UserControlDashboard_load(object sender, EventArgs e)
        {
            Count();
        }
    }
}

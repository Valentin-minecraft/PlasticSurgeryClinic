using PlasticSurgeryClinic.Views.Pages;
using System.Windows;

namespace PlasticSurgeryClinic.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void LoadAdminPage()
        {
            Title = "Клиника - Администратор";
            var adminPage = new AdminPage();
            MainFrame.Navigate(adminPage);
            txtUserInfo.Text = "admin (Администратор)";
        }

        public void LoadDoctorPage()
        {
            Title = "Клиника - Врач";
            var doctorPage = new DoctorPage();
            MainFrame.Navigate(doctorPage);
            txtUserInfo.Text = "doctor (Врач)";
        }

        public void LoadClientPage()
        {
            Title = "Клиника - Клиент";
            var clientPage = new ClientPage();
            MainFrame.Navigate(clientPage);
            txtUserInfo.Text = "user (Клиент)";
        }

        public void LoadGuestPage()
        {
            Title = "Клиника - Гость";
            var guestPage = new GuestPage();
            MainFrame.Navigate(guestPage);
            txtUserInfo.Text = "Гость";
        }
    }
}
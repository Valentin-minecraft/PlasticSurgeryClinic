using System;
using System.Windows;
using PlasticSurgeryClinic.Services;

namespace PlasticSurgeryClinic.Views.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка");
                return;
            }

          
            try
            {
                if (App.DatabaseService.AuthenticateUser(username, password))
                {
                    string role = App.DatabaseService.GetUserRole(username);
                    OpenMainWindow(role);
                }
                else
                {
                    MessageBox.Show("Неверные данные", "Ошибка");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch
            {
               
                HandleFallbackLogin(username, password);
            }
        }

        private void HandleFallbackLogin(string username, string password)
        {
       
            if (username == "admin" && password == "admin123")
            {
                OpenMainWindow("Admin");
            }
            else if (username == "doctor" && password == "doctor123")
            {
                OpenMainWindow("Doctor");
            }
            else if (username == "user" && password == "user123")
            {
                OpenMainWindow("Client");
            }
            else
            {
                MessageBox.Show("Неверные данные", "Ошибка");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            OpenMainWindowAsGuest();
        }


        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            
            try
            {
                var newUser = new User
                {
                    Username = "testuser_" + DateTime.Now.ToString("HHmmss"),
                    Password = "test123",
                    FullName = "Тестовый Пользователь",
                    Role = "Client",
                    Phone = "+7 (999) 999-99-99",
                    Email = "test@example.com",
                    IsActive = true
                };

                bool success = App.DatabaseService.AddUser(newUser);

                if (success)
                {

                    string username = "testuser_" + DateTime.Now.ToString("HHmmss");
                    MessageBox.Show("Регестрация успешно завершена\nВаши данные:\nUsername: testuser\nPassword: test123", "Успех");
        
                }
                else
                {
                    MessageBox.Show("Не удалось добавить пользователя", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void OpenMainWindow(string role)
        {
            var mainWindow = new MainWindow();

            switch (role)
            {
                case "Admin":
                    mainWindow.LoadAdminPage();
                    break;
                case "Doctor":
                    mainWindow.LoadDoctorPage();
                    break;
                case "Client":
                    mainWindow.LoadClientPage();
                    break;
                default:
                    mainWindow.LoadGuestPage();
                    break;
            }

            mainWindow.Show();
           
        }

        private void OpenMainWindowAsGuest()
        {
            var mainWindow = new MainWindow();
            mainWindow.LoadGuestPage();
            mainWindow.Show();
            //this.Close();
        }

        private void ShowRegistrationWindow()
        {
            // Пока просто сообщение, потом можно сделать окно регистрации
            MessageBox.Show("Регистрация нового пациента\n\n" +
                "В будущей версии здесь будет форма регистрации.\n" +
                "Пока вы можете использовать тестовый аккаунт:\n" +
                "Логин: user\nПароль: user123",
                "Регистрация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
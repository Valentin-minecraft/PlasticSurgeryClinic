using PlasticSurgeryClinic.Services;
using PlasticSurgeryClinic.Views.Windows;
using System;
using System.Windows;

namespace PlasticSurgeryClinic
{
    public partial class App : Application
    {
        public static DatabaseService DatabaseService { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {

                DatabaseService = new DatabaseService();
                Console.WriteLine("Сервис БД инициализирован");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
                MessageBox.Show("База данных не доступна. Приложение будет работать в ограниченном режиме.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
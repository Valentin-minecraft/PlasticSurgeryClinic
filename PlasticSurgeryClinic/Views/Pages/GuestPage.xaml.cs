using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PlasticSurgeryClinic.Views.Pages
{
    public partial class GuestPage : Page
    {
        public GuestPage()
        {
            InitializeComponent();
        }

        private void btnViewDoctors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var doctors = App.DatabaseService?.GetAllDoctors();

                if (doctors == null || doctors.Count == 0)
                {
                    ShowFallbackDoctors();
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("👨‍⚕️ НАШИ ВРАЧИ");
                sb.AppendLine();

                foreach (var doctor in doctors)
                {
                    sb.AppendLine($"• {doctor.FullName}");
                    sb.AppendLine($"  Специализация: {doctor.Specialization}");
                    sb.AppendLine($"  Телефон: {doctor.Phone}");
                    sb.AppendLine($"  Кабинет: {doctor.Office}");
                    sb.AppendLine();
                }

                MessageBox.Show(sb.ToString(), "Наши врачи", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                ShowFallbackDoctors();
            }
        }

        private void ShowFallbackDoctors()
        {
            string message = "👨‍⚕️ НАШИ ВРАЧИ\n\n" +
                "1. Смирнов Алексей Петрович\n" +
                "   • Пластический хирург\n" +
                "   • Стаж: 15 лет\n\n" +
                "2. Кузнецова Мария Владимировна\n" +
                "   • Косметолог\n" +
                "   • Стаж: 10 лет\n\n" +
                "3. Петров Дмитрий Сергеевич\n" +
                "   • Хирург\n" +
                "   • Стаж: 12 лет";

            MessageBox.Show(message, "Наши врачи", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnViewPrices_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var services = App.DatabaseService?.GetAllServices();

                if (services == null || services.Count == 0)
                {
                    ShowFallbackPrices();
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("💰 ПРАЙС-ЛИСТ");
                sb.AppendLine();

                // Группируем по категориям
                var groups = services.GroupBy(s => s.Category);

                foreach (var group in groups)
                {
                    sb.AppendLine($"{group.Key?.ToUpper() ?? "УСЛУГИ"}:");
                    foreach (var service in group)
                    {
                        sb.AppendLine($"  • {service.Name}: {service.PriceFormatted}");
                        if (!string.IsNullOrEmpty(service.Description))
                            sb.AppendLine($"    {service.Description}");
                    }
                    sb.AppendLine();
                }

                MessageBox.Show(sb.ToString(), "Прайс-лист", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                ShowFallbackPrices();
            }
        }

        private void ShowFallbackPrices()
        {
            string message = "💰 ПРАЙС-ЛИСТ\n\n" +
                "КОНСУЛЬТАЦИИ:\n" +
                "• Первичная консультация: 5,000 ₽\n\n" +
                "ОПЕРАЦИИ:\n" +
                "• Ринопластика: от 250,000 ₽\n" +
                "• Блефаропластика: от 180,000 ₽\n\n" +
                "ПРОЦЕДУРЫ:\n" +
                "• Ботокс: от 15,000 ₽";

            MessageBox.Show(message, "Прайс-лист", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        private void btnViewServices_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🏥 УСЛУГИ КЛИНИКИ\n\n" +
                "ПЛАСТИЧЕСКАЯ ХИРУРГИЯ:\n" +
                "• Ринопластика (коррекция носа)\n" +
                "• Блефаропластика (веки)\n\n" +
                "КОСМЕТОЛОГИЯ:\n" +
                "• Инъекционные методики\n" +
                "• Аппаратная косметология\n\n" +
                "ДИАГНОСТИКА:\n" +
                "• Комплексное обследование",
                "Услуги клиники", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnViewContacts_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("📞 КОНТАКТЫ КЛИНИКИ\n\n" +
                "📍 АДРЕС:\n" +
                "г. Новосибирск, Красный проспект 86\n\n" +
                "📞 ТЕЛЕФОНЫ:\n" +
                "• Регистратура: +7 (495) 123-45-67\n\n" +
                "✉️ EMAIL:\n" +
                "• info@plasticsurgery.ru\n\n" +
                "🕒 РАБОЧЕЕ ВРЕМЯ:\n" +
                "• Пн-Пт: 9:00 - 21:00",
                "Контакты", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnRegisterFromGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("📝 РЕГИСТРАЦИЯ\n\n" +
                "Для регистрации нажмите 'Зарегистрироваться' на экране входа.",
                "Регистрация пациента", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnLoginFromGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🔐 ВХОД В СИСТЕМУ\n\n" +
                "Для входа используйте:\n" +
                "• Админ: admin / admin123\n" +
                "• Врач: doctor / doctor123\n" +
                "• Пациент: user / user123",
                "Вход в систему", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
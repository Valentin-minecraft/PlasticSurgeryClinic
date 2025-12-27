using PlasticSurgeryClinic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;


namespace PlasticSurgeryClinic.Views.Pages
{
    public partial class ClientPage : Page
    {

        private const int TEST_PATIENT_ID = 3; 

        public ClientPage()
        {
            InitializeComponent();
            LoadInitialData();
        }

        private void LoadInitialData()
        {
            try
            {

                var doctors = App.DatabaseService.GetAllDoctors();
                if (doctors != null && doctors.Count > 0)
                {
                    cmbDoctors.ItemsSource = doctors;
                    cmbDoctors.DisplayMemberPath = "FullName";
                    cmbDoctors.SelectedIndex = 0;
                }


                var services = App.DatabaseService.GetAllServices();
                if (services != null && services.Count > 0)
                {
                    cmbServices.ItemsSource = services;
                    cmbServices.DisplayMemberPath = "Name";
                    cmbServices.SelectedIndex = 0;
                }


                LoadMyAppointments();


                dpAppointmentDate.SelectedDate = DateTime.Today.AddDays(1);
                cmbTime.SelectedIndex = 4; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadMyAppointments()
        {
            try
            {
                var appointments = App.DatabaseService.GetPatientAppointments(TEST_PATIENT_ID);

                if (appointments != null && appointments.Count > 0)
                {
                    UpdateAppointmentsList(appointments);
                    UpdateStatistics(appointments);
                }
                else
                {
                    txtAppointmentsInfo.Text = "У вас пока нет записей на прием";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки записей: {ex.Message}");
                txtAppointmentsInfo.Text = "Ошибка загрузки данных";
            }
        }

        private void UpdateAppointmentsList(List<Appointment> appointments)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📅 ВАШИ ЗАПИСИ НА ПРИЕМ:");
            sb.AppendLine();

            var orderedAppointments = appointments.OrderBy(a => a.AppointmentDate);

            foreach (var app in orderedAppointments)
            {
                string statusIcon = app.Status == "Scheduled" ? "⏳" :
                                  app.Status == "Completed" ? "✅" : "❌";

                sb.AppendLine($"{statusIcon} {app.AppointmentDateFormatted}");
                sb.AppendLine($"   Врач: {app.DoctorName}");
                sb.AppendLine($"   Услуга: {app.ServiceType}");
                sb.AppendLine($"   Статус: {app.StatusText}");
                sb.AppendLine($"   Стоимость: {app.PriceFormatted}");
                sb.AppendLine($"   Оплачено: {(app.IsPaid ? "✅ Да" : "❌ Нет")}");

                if (!string.IsNullOrEmpty(app.Notes))
                    sb.AppendLine($"   Примечания: {app.Notes}");

                sb.AppendLine();
            }

            txtAppointmentsInfo.Text = sb.ToString();
        }

        private void UpdateStatistics(List<Appointment> appointments)
        {
            int total = appointments.Count;
            int upcoming = appointments.Count(a => a.Status == "Scheduled");
            int completed = appointments.Count(a => a.Status == "Completed");
            decimal totalSpent = appointments.Where(a => a.IsPaid).Sum(a => a.Price);

            txtStatsTotal.Text = total.ToString();
            txtStatsUpcoming.Text = upcoming.ToString();
            txtStatsCompleted.Text = completed.ToString();
            txtStatsSpent.Text = totalSpent.ToString("C");
        }



        private void btnCreateAppointment_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (cmbDoctors.SelectedItem == null)
                {
                    MessageBox.Show("Выберите врача", "Ошибка");
                    return;
                }

                if (cmbServices.SelectedItem == null)
                {
                    MessageBox.Show("Выберите услугу", "Ошибка");
                    return;
                }

                if (!dpAppointmentDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату", "Ошибка");
                    return;
                }


                DateTime selectedDate = dpAppointmentDate.SelectedDate.Value;


                TimeSpan[] times = new TimeSpan[]
                {
            new TimeSpan(9, 0, 0),  
            new TimeSpan(9, 30, 0),  
            new TimeSpan(10, 0, 0),  
            new TimeSpan(10, 30, 0), 
            new TimeSpan(11, 0, 0),  
            new TimeSpan(11, 30, 0), 
            new TimeSpan(12, 0, 0),  
            new TimeSpan(14, 0, 0),  
            new TimeSpan(14, 30, 0), 
            new TimeSpan(15, 0, 0),  
            new TimeSpan(15, 30, 0), 
            new TimeSpan(16, 0, 0)   
                };

                int selectedIndex = cmbTime.SelectedIndex;
                if (selectedIndex >= 0 && selectedIndex < times.Length)
                {
                    selectedDate = selectedDate.Date.Add(times[selectedIndex]);
                    Console.WriteLine($"✅ Выбрано время по индексу {selectedIndex}: {times[selectedIndex]}");
                }
                else
                {
                    selectedDate = selectedDate.Date.AddHours(10);
                    Console.WriteLine($"⚠️ Индекс {selectedIndex} вне диапазона, используем 10:00");
                }

                Console.WriteLine($"📅 Итоговая дата для записи: {selectedDate:dd.MM.yyyy HH:mm:ss}");


                if (selectedDate <= DateTime.Now)
                {
                    MessageBox.Show("Дата приема должна быть в будущем", "Ошибка");
                    return;
                }


                var selectedDoctor = cmbDoctors.SelectedItem as Doctor;
                var selectedService = cmbServices.SelectedItem as Service;

                Console.WriteLine($"👨‍⚕️ Врач: {selectedDoctor.FullName}");
                Console.WriteLine($"🏥 Услуга: {selectedService.Name}");

 
                var newAppointment = new Appointment
                {
                    PatientId = TEST_PATIENT_ID,
                    DoctorId = selectedDoctor.Id,
                    AppointmentDate = selectedDate,
                    ServiceType = selectedService.Name,
                    Notes = txtNotes.Text,
                    Price = selectedService.Price,
                    IsPaid = chkIsPaid.IsChecked == true,
                    Status = "Scheduled"
                };

                Console.WriteLine($"💾 Создан объект Appointment:");
                Console.WriteLine($"   Дата: {newAppointment.AppointmentDate:dd.MM.yyyy HH:mm:ss}");
                Console.WriteLine($"   Врач ID: {newAppointment.DoctorId}");
                Console.WriteLine($"   Пациент ID: {newAppointment.PatientId}");


                bool success = App.DatabaseService.AddAppointment(newAppointment);

                if (success)
                {
                    MessageBox.Show(
                        $"✅ Запись успешно создана!\n\n" +
                        $"👨‍⚕️ Врач: {selectedDoctor.FullName}\n" +
                        $"📅 Дата: {selectedDate:dd.MM.yyyy HH:mm}\n" +
                        $"🏥 Услуга: {selectedService.Name}\n" +
                        $"💰 Стоимость: {selectedService.PriceFormatted}",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);


                    txtNotes.Clear();
                    chkIsPaid.IsChecked = false;


                    LoadMyAppointments();

                    Console.WriteLine($"🔄 Список записей обновлен");
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении записи", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    Console.WriteLine($"❌ Ошибка при сохранении в БД");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Исключение в btnCreateAppointment_Click: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка создания записи");
            }
        }

        private void btnViewServices_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var services = App.DatabaseService.GetAllServices();

                if (services == null || services.Count == 0)
                {
                    MessageBox.Show("Нет доступных услуг", "Информация");
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("🏥 ВСЕ УСЛУГИ КЛИНИКИ");
                sb.AppendLine();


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

                MessageBox.Show(sb.ToString(), "Услуги клиники",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnViewDoctors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var doctors = App.DatabaseService.GetAllDoctors();

                if (doctors == null || doctors.Count == 0)
                {
                    MessageBox.Show("Нет данных о врачах", "Информация");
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
                    if (!string.IsNullOrEmpty(doctor.Email))
                        sb.AppendLine($"  Email: {doctor.Email}");
                    sb.AppendLine();
                }

                MessageBox.Show(sb.ToString(), "Наши врачи",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMyAppointments();
            MessageBox.Show("Данные обновлены", "Обновление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }


        private void btnMedicalCard_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🏥 МЕДИЦИНСКАЯ КАРТА\n\n" +
                "Ваша медицинская история будет доступна здесь.\n" +
                "В текущей версии функционал в разработке.",
                "Медицинская карта", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("👤 МОЙ ПРОФИЛЬ\n\n" +
                "Здесь будет ваша личная информация:\n" +
                "• ФИО\n• Дата рождения\n• Контакты\n• История обращений",
                "Мой профиль", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnContacts_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("📞 КОНТАКТЫ\n\n" +
                "📍 Адрес: г. Новосибирск, Красный проспект 86\n" +
                "📞 Телефон: +7 (495) 123-45-67\n" +
                "✉️ Email: info@clinic.ru\n\n" +
                "🕒 Рабочее время:\n" +
                "• Пн-Пт: 9:00-21:00\n" +
                "• Сб-Вс: 10:00-18:00",
                "Контакты", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void cmbServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
            if (cmbServices.SelectedItem is Service selectedService)
            {
                txtSelectedPrice.Text = selectedService.PriceFormatted;
            }
        }
    }
}
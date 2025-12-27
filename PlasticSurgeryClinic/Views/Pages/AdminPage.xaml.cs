using PlasticSurgeryClinic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PlasticSurgeryClinic.Views.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                var stats = App.DatabaseService.GetClinicStatistics();


                txtStatsUsers.Text = stats.TotalUsers.ToString();
                txtStatsDoctors.Text = stats.TotalDoctors.ToString();
                txtStatsPatients.Text = stats.TotalPatients.ToString();
                txtStatsAppointments.Text = stats.TotalAppointments.ToString();
                txtStatsRevenue.Text = stats.TotalRevenueFormatted;


                ShowDetailedStatistics(stats);
            }
            catch (Exception ex)
            {
                txtStatsInfo.Text = $"Ошибка загрузки статистики: {ex.Message}";
            }
        }

        private void ShowDetailedStatistics(ClinicStatistics stats)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📊 СТАТИСТИКА КЛИНИКИ");
            sb.AppendLine();
            sb.AppendLine($"👥 Пользователи: {stats.TotalUsers}");
            sb.AppendLine($"   • Администраторы: {GetRoleCount("Admin")}");
            sb.AppendLine($"   • Врачи: {GetRoleCount("Doctor")}");
            sb.AppendLine($"   • Пациенты: {stats.TotalPatients}");
            sb.AppendLine();
            sb.AppendLine($"👨‍⚕️ Врачи: {stats.TotalDoctors}");
            sb.AppendLine($"📅 Всего записей: {stats.TotalAppointments}");
            sb.AppendLine($"📅 На сегодня: {stats.TodayAppointments}");
            sb.AppendLine($"💰 Общая выручка: {stats.TotalRevenueFormatted}");
            sb.AppendLine();
            sb.AppendLine($"💾 Файл БД: {System.IO.Path.GetFullPath("clinic.db")}");

            txtStatsInfo.Text = sb.ToString();
        }

        private int GetRoleCount(string role)
        {
            try
            {
                var users = App.DatabaseService.GetAllUsers();
                return users.Count(u => u.Role == role && u.IsActive);
            }
            catch
            {
                return 0;
            }
        }


        private void btnRefreshStats_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
            MessageBox.Show("Статистика обновлена", "Обновление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnViewAllAppointments_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var appointments = App.DatabaseService.GetAllAppointments();

                if (appointments.Count == 0)
                {
                    txtStatsInfo.Text = "В базе данных нет записей";
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("📅 ВСЕ ЗАПИСИ В СИСТЕМЕ");
                sb.AppendLine($"Всего: {appointments.Count}");
                sb.AppendLine();

                foreach (var app in appointments.Take(20)) 
                {
                    string statusIcon = app.Status == "Scheduled" ? "⏳" :
                                      app.Status == "Completed" ? "✅" : "❌";

                    sb.AppendLine($"{statusIcon} #{app.Id} - {app.AppointmentDateFormatted}");
                    sb.AppendLine($"   Пациент: {app.PatientName ?? $"ID: {app.PatientId}"}");
                    sb.AppendLine($"   Врач: {app.DoctorName ?? $"ID: {app.DoctorId}"}");
                    sb.AppendLine($"   Услуга: {app.ServiceType}");
                    sb.AppendLine($"   Статус: {app.StatusText}");
                    sb.AppendLine($"   Стоимость: {app.PriceFormatted}");
                    sb.AppendLine();
                }

                if (appointments.Count > 20)
                {
                    sb.AppendLine($"... и еще {appointments.Count - 20} записей");
                }

                txtStatsInfo.Text = sb.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnViewAllUsers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var users = App.DatabaseService.GetAllUsers();

                if (users.Count == 0)
                {
                    txtStatsInfo.Text = "В базе данных нет пользователей";
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("👥 ВСЕ ПОЛЬЗОВАТЕЛИ СИСТЕМЫ");
                sb.AppendLine($"Всего: {users.Count}");
                sb.AppendLine();

                foreach (var user in users)
                {
                    string activeIcon = user.IsActive ? "✅" : "❌";
                    sb.AppendLine($"{activeIcon} {user.Username} ({user.FullName})");
                    sb.AppendLine($"   Роль: {user.Role}");
                    sb.AppendLine($"   Телефон: {user.Phone}");
                    sb.AppendLine($"   Email: {user.Email}");
                    sb.AppendLine();
                }

                txtStatsInfo.Text = sb.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnRefreshAppointments_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var appointments = App.DatabaseService.GetAllAppointments();
                DisplayAppointmentsList(appointments);
            }
            catch (Exception ex)
            {
                txtAppointmentsList.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DisplayAppointmentsList(List<Appointment> appointments)
        {
            if (appointments.Count == 0)
            {
                txtAppointmentsList.Text = "Нет записей в системе";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📅 ВСЕ ЗАПИСИ (последние 50):");
            sb.AppendLine();

            int counter = 0;
            foreach (var app in appointments.Take(50))
            {
                counter++;
                string statusIcon = app.Status == "Scheduled" ? "⏳" :
                                  app.Status == "Completed" ? "✅" : "❌";

                sb.AppendLine($"{counter}. {statusIcon} ID: {app.Id}");
                sb.AppendLine($"   Дата: {app.AppointmentDateFormatted}");
                sb.AppendLine($"   Пациент: {app.PatientName ?? $"ID: {app.PatientId}"}");
                sb.AppendLine($"   Врач: {app.DoctorName ?? $"ID: {app.DoctorId}"}");
                sb.AppendLine($"   Услуга: {app.ServiceType}");
                sb.AppendLine($"   Статус: {app.StatusText}");
                sb.AppendLine($"   Цена: {app.PriceFormatted}");
                sb.AppendLine($"   Оплачено: {(app.IsPaid ? "Да" : "Нет")}");
                sb.AppendLine();
            }

            if (appointments.Count > 50)
            {
                sb.AppendLine($"... и еще {appointments.Count - 50} записей");
            }

            txtAppointmentsList.Text = sb.ToString();
        }

        private void btnDeleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtAppointmentId.Text, out int appointmentId))
                {
                    MessageBox.Show("Введите корректный ID записи", "Ошибка");
                    return;
                }

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить запись #{appointmentId}?\n\n" +
                    "Это действие нельзя отменить!",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = App.DatabaseService.DeleteAppointment(appointmentId);

                    if (success)
                    {
                        MessageBox.Show($"Запись #{appointmentId} удалена", "Успех");
                        txtAppointmentId.Clear();
                        btnRefreshAppointments_Click(null, null); 
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить запись", "Ошибка");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnAddTestUser_Click(object sender, RoutedEventArgs e)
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
                    MessageBox.Show("Тестовый пользователь добавлен", "Успех");
                    LoadStatistics();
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

        private void btnAddTestDoctor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newDoctor = new Doctor
                {
                    FullName = "Тестовый Врач",
                    Specialization = "Тестовая специализация",
                    Phone = "+7 (888) 888-88-88",
                    Email = "doctor_test@clinic.ru",
                    Office = "Кабинет 999",
                    IsActive = true
                };

                bool success = App.DatabaseService.AddDoctor(newDoctor);

                if (success)
                {
                    MessageBox.Show("Тестовый врач добавлен", "Успех");
                    LoadStatistics();
                }
                else
                {
                    MessageBox.Show("Не удалось добавить врача", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnAddTestService_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newService = new Service
                {
                    Name = "Тестовая услуга",
                    Description = "Описание тестовой услуги",
                    Price = 10000,
                    Category = "Тест"
                };

                bool success = App.DatabaseService.AddService(newService);

                if (success)
                {
                    MessageBox.Show("Тестовая услуга добавлена", "Успех");
                }
                else
                {
                    MessageBox.Show("Не удалось добавить услугу", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
    }
}
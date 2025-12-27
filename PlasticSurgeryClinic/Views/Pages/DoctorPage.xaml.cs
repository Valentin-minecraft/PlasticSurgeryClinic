using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

using PlasticSurgeryClinic.Services;

namespace PlasticSurgeryClinic.Views.Pages
{
    public partial class DoctorPage : Page
    {
      
        private const int DOCTOR_ID = 1;
        private List<Appointment> _doctorAppointments;

        public DoctorPage()
        {
            InitializeComponent();
        }

        private void LoadDoctorAppointments()
        {
            try
            {
                _doctorAppointments = App.DatabaseService.GetDoctorAppointments(DOCTOR_ID);
                DisplayAppointments(_doctorAppointments);
            }
            catch (Exception ex)
            {
                txtAppointmentsInfo.Text = $"Ошибка загрузки данных: {ex.Message}";
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private void DisplayAppointments(List<Appointment> appointments)
        {
            if (appointments == null || appointments.Count == 0)
            {
                txtAppointmentsInfo.Text = "У вас пока нет записей на прием";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📅 ВАШИ ЗАПИСИ НА ПРИЕМ:");
            sb.AppendLine();

            var orderedAppointments = appointments.OrderBy(a => a.AppointmentDate);

            foreach (var appointment in orderedAppointments)
            {
                string statusIcon = appointment.Status == "Scheduled" ? "⏳" :
                                  appointment.Status == "Completed" ? "✅" : "❌";

                sb.AppendLine($"{statusIcon} {appointment.AppointmentDate:dd.MM.yyyy HH:mm}");
                sb.AppendLine($"   Пациент: {appointment.PatientName ?? "Неизвестный"}");
                sb.AppendLine($"   Услуга: {appointment.ServiceType}");
                sb.AppendLine($"   Статус: {appointment.StatusText}");
                sb.AppendLine($"   Стоимость: {appointment.Price:C}");
                sb.AppendLine($"   Оплачено: {(appointment.IsPaid ? "Да" : "Нет")}");

                if (!string.IsNullOrEmpty(appointment.Notes))
                    sb.AppendLine($"   Примечания: {appointment.Notes}");

                sb.AppendLine();
            }

            sb.AppendLine($"Всего записей: {appointments.Count}");
            txtAppointmentsInfo.Text = sb.ToString();
        }

     

        private void btnMyAppointments_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctorAppointments();
        }

        private void btnTodaySchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_doctorAppointments == null)
                {
                    _doctorAppointments = App.DatabaseService.GetDoctorAppointments(DOCTOR_ID);
                }

                var todayAppointments = _doctorAppointments
                    .Where(a => a.AppointmentDate.Date == DateTime.Today && a.Status == "Scheduled")
                    .OrderBy(a => a.AppointmentDate)
                    .ToList();

                if (todayAppointments.Count == 0)
                {
                    txtAppointmentsInfo.Text = "На сегодня записей нет";
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("📅 РАСПИСАНИЕ НА СЕГОДНЯ:");
                sb.AppendLine();

                foreach (var appointment in todayAppointments)
                {
                    sb.AppendLine($"⏰ {appointment.AppointmentDate:HH:mm}");
                    sb.AppendLine($"   Пациент: {appointment.PatientName}");
                    sb.AppendLine($"   Услуга: {appointment.ServiceType}");

                    if (!string.IsNullOrEmpty(appointment.Notes))
                        sb.AppendLine($"   Примечания: {appointment.Notes}");

                    sb.AppendLine();
                }

                txtAppointmentsInfo.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                txtAppointmentsInfo.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void btnMyPatients_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_doctorAppointments == null)
                {
                    _doctorAppointments = App.DatabaseService.GetDoctorAppointments(DOCTOR_ID);
                }

        
                var patientIds = _doctorAppointments
                    .Select(a => a.PatientId)
                    .Distinct()
                    .ToList();

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("👥 МОИ ПАЦИЕНТЫ");
                sb.AppendLine($"Всего уникальных пациентов: {patientIds.Count}");
                sb.AppendLine();

                foreach (var patientId in patientIds)
                {
                    var patientAppointments = _doctorAppointments
                        .Where(a => a.PatientId == patientId)
                        .OrderByDescending(a => a.AppointmentDate)
                        .ToList();

                    if (patientAppointments.Count > 0)
                    {
                        var lastAppointment = patientAppointments.First();
                        sb.AppendLine($"• Пациент ID: {patientId}");
                        sb.AppendLine($"  Последний визит: {lastAppointment.AppointmentDate:dd.MM.yyyy HH:mm}");
                        sb.AppendLine($"  Последняя услуга: {lastAppointment.ServiceType}");
                        sb.AppendLine($"  Всего визитов: {patientAppointments.Count}");
                        sb.AppendLine();
                    }
                }

                MessageBox.Show(sb.ToString(), "Мои пациенты",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnStatistics_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_doctorAppointments == null)
                {
                    _doctorAppointments = App.DatabaseService.GetDoctorAppointments(DOCTOR_ID);
                }

                int total = _doctorAppointments.Count;
                int scheduled = _doctorAppointments.Count(a => a.Status == "Scheduled");
                int completed = _doctorAppointments.Count(a => a.Status == "Completed");
                int cancelled = _doctorAppointments.Count(a => a.Status == "Cancelled");
                decimal totalRevenue = _doctorAppointments.Where(a => a.IsPaid).Sum(a => a.Price);

                string stats = $"📊 СТАТИСТИКА ВРАЧА\n\n" +
                    $"• Всего записей: {total}\n" +
                    $"• Запланировано: {scheduled}\n" +
                    $"• Завершено: {completed}\n" +
                    $"• Отменено: {cancelled}\n" +
                    $"• Общая выручка: {totalRevenue:C}\n\n" +
                    $"• На сегодня: {_doctorAppointments.Count(a => a.AppointmentDate.Date == DateTime.Today)}";

                MessageBox.Show(stats, "Статистика врача",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;


namespace PlasticSurgeryClinic.Services
{
    public class DatabaseService
    {
        private string _dbPath;
        private string _connectionString;

        public DatabaseService()
        {
            // База данных будет рядом с исполняемым файлом
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clinic.db");
            _connectionString = $"Data Source={_dbPath};Version=3;";

            Console.WriteLine($"Путь к БД: {_dbPath}");
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                // Создаем базу данных, если ее нет
                if (!File.Exists(_dbPath))
                {
                    SQLiteConnection.CreateFile(_dbPath);
                    Console.WriteLine("Файл БД создан");
                }

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    // 1. Таблица пользователей
                    string createUsers = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT UNIQUE NOT NULL,
                            Password TEXT NOT NULL,
                            FullName TEXT NOT NULL,
                            Role TEXT NOT NULL,
                            Phone TEXT,
                            Email TEXT,
                            IsActive BOOLEAN DEFAULT 1
                        )";

                    ExecuteNonQuery(createUsers, connection);

                    // 2. Таблица врачей
                    string createDoctors = @"
                        CREATE TABLE IF NOT EXISTS Doctors (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FullName TEXT NOT NULL,
                            Specialization TEXT,
                            Phone TEXT,
                            Email TEXT,
                            Office TEXT,
                            IsActive BOOLEAN DEFAULT 1
                        )";

                    ExecuteNonQuery(createDoctors, connection);

                   
                    string createServices = @"
                        CREATE TABLE IF NOT EXISTS Services (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Description TEXT,
                            Price REAL NOT NULL,
                            Category TEXT
                        )";

                    ExecuteNonQuery(createServices, connection);

                 
                    string createAppointments = @"
                        CREATE TABLE IF NOT EXISTS Appointments (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            PatientId INTEGER NOT NULL,
                            DoctorId INTEGER NOT NULL,
                            AppointmentDate TEXT NOT NULL,
                            ServiceType TEXT,
                            Notes TEXT,
                            Status TEXT DEFAULT 'Scheduled',
                            Price REAL DEFAULT 0,
                            IsPaid BOOLEAN DEFAULT 0,
                            CreatedDate TEXT DEFAULT CURRENT_TIMESTAMP
                        )";

                    ExecuteNonQuery(createAppointments, connection);

                   
                    AddTestDataIfNeeded(connection);

                    connection.Close();
                    Console.WriteLine("База данных инициализирована");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
            }
        }

        private void ExecuteNonQuery(string sql, SQLiteConnection connection)
        {
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private void AddTestDataIfNeeded(SQLiteConnection connection)
        {
         
            string checkUsers = "SELECT COUNT(*) FROM Users";
            using (var cmd = new SQLiteCommand(checkUsers, connection))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    Console.WriteLine("Добавляем тестовые данные...");
                    AddTestData(connection);
                }
            }
        }

        private void AddTestData(SQLiteConnection connection)
        {
          
            string insertUsers = @"
                INSERT INTO Users (Username, Password, FullName, Role, Phone, Email) VALUES
                ('admin', 'admin123', 'Иванов Иван Иванович', 'Admin', '+7 (999) 111-11-11', 'admin@clinic.ru'),
                ('doctor', 'doctor123', 'Смирнов Алексей Петрович', 'Doctor', '+7 (999) 222-22-22', 'smirnov@clinic.ru'),
                ('user', 'user123', 'Анна Сергеева', 'Client', '+7 (999) 333-33-33', 'anna@mail.ru')";

            ExecuteNonQuery(insertUsers, connection);

        
            string insertDoctors = @"
                INSERT INTO Doctors (FullName, Specialization, Phone, Email, Office) VALUES
                ('Смирнов Алексей Петрович', 'Пластический хирург', '+7 (999) 222-22-22', 'smirnov@clinic.ru', '101'),
                ('Кузнецова Мария Владимировна', 'Косметолог', '+7 (999) 444-44-44', 'kuznetsova@clinic.ru', '102'),
                ('Петров Дмитрий Сергеевич', 'Хирург', '+7 (999) 555-55-55', 'petrov@clinic.ru', '103')";

            ExecuteNonQuery(insertDoctors, connection);

      
            string insertServices = @"
                INSERT INTO Services (Name, Description, Price, Category) VALUES
                ('Консультация', 'Первичная консультация врача', 5000.00, 'Консультации'),
                ('Ринопластика', 'Коррекция формы носа', 250000.00, 'Операции'),
                ('Блефаропластика', 'Коррекция век', 180000.00, 'Операции'),
                ('Ботокс', 'Инъекции ботокса', 15000.00, 'Процедуры'),
                ('Липосакция', 'Удаление жировых отложений', 200000.00, 'Операции')";

            ExecuteNonQuery(insertServices, connection);

            
            string insertAppointments = @"
                INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, ServiceType, Price, IsPaid) VALUES
                (3, 1, '2024-12-25 10:00:00', 'Консультация', 5000, 1),
                (3, 2, '2024-12-26 14:00:00', 'Ботокс', 15000, 1),
                (3, 1, '2025-01-15 11:00:00', 'Ринопластика', 250000, 0)";

            ExecuteNonQuery(insertAppointments, connection);

            Console.WriteLine("Тестовые данные добавлены");
        }

   



        public bool AuthenticateUser(string username, string password)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM Users WHERE Username = @username AND Password = @password AND IsActive = 1";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        long count = (long)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка аутентификации: {ex.Message}");
                return false;
            }
        }

        public string GetUserRole(string username)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Role FROM Users WHERE Username = @username";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        var result = command.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения роли: {ex.Message}");
                return "";
            }
        }


        public List<Doctor> GetAllDoctors()
        {
            var doctors = new List<Doctor>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Doctors WHERE IsActive = 1 ORDER BY FullName";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new Doctor
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString(),
                                Specialization = reader["Specialization"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Office = reader["Office"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения врачей: {ex.Message}");
            }

            return doctors;
        }

        public List<Service> GetAllServices()
        {
            var services = new List<Service>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Services ORDER BY Category, Name";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(new Service
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Category = reader["Category"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения услуг: {ex.Message}");
            }

            return services;
        }


        public List<Appointment> GetPatientAppointments(int patientId)
        {
            var appointments = new List<Appointment>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                        SELECT a.*, d.FullName as DoctorName 
                        FROM Appointments a
                        LEFT JOIN Doctors d ON a.DoctorId = d.Id
                        WHERE a.PatientId = @patientId
                        ORDER BY a.AppointmentDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@patientId", patientId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                appointments.Add(new Appointment
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    PatientId = Convert.ToInt32(reader["PatientId"]),
                                    DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                    AppointmentDate = DateTime.Parse(reader["AppointmentDate"].ToString()),
                                    ServiceType = reader["ServiceType"].ToString(),
                                    Notes = reader["Notes"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    IsPaid = Convert.ToBoolean(reader["IsPaid"]),
                                    DoctorName = reader["DoctorName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения записей: {ex.Message}");
            }

            return appointments;
        }




        public bool AddAppointment(Appointment appointment)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Appointments 
                (PatientId, DoctorId, AppointmentDate, ServiceType, Notes, Status, Price, IsPaid) 
                VALUES 
                (@patientId, @doctorId, @appointmentDate, @serviceType, @notes, @status, @price, @isPaid)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@patientId", appointment.PatientId);
                        command.Parameters.AddWithValue("@doctorId", appointment.DoctorId);

                     
                        command.Parameters.AddWithValue("@appointmentDate",
                            appointment.AppointmentDate.ToString("yyyy-MM-dd HH:mm:ss"));

                        command.Parameters.AddWithValue("@serviceType", appointment.ServiceType ?? "");
                        command.Parameters.AddWithValue("@notes", appointment.Notes ?? "");
                        command.Parameters.AddWithValue("@status", appointment.Status ?? "Scheduled");
                        command.Parameters.AddWithValue("@price", appointment.Price);
                        command.Parameters.AddWithValue("@isPaid", appointment.IsPaid);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления записи: {ex.Message}");
                return false;
            }
        }

     

   
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Users ORDER BY Role, Username";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Role = reader["Role"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения пользователей: {ex.Message}");
            }

            return users;
        }

   
        public List<Appointment> GetAllAppointments()
        {
            var appointments = new List<Appointment>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                SELECT a.*, 
                       d.FullName as DoctorName,
                       u.FullName as PatientName
                FROM Appointments a
                LEFT JOIN Doctors d ON a.DoctorId = d.Id
                LEFT JOIN Users u ON a.PatientId = u.Id
                ORDER BY a.AppointmentDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appointments.Add(new Appointment
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                AppointmentDate = DateTime.Parse(reader["AppointmentDate"].ToString()),
                                ServiceType = reader["ServiceType"].ToString(),
                                Notes = reader["Notes"].ToString(),
                                Status = reader["Status"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                IsPaid = Convert.ToBoolean(reader["IsPaid"]),
                                DoctorName = reader["DoctorName"].ToString(),
                                PatientName = reader["PatientName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения всех записей: {ex.Message}");
            }

            return appointments;
        }

  
        public ClinicStatistics GetClinicStatistics()
        {
            var stats = new ClinicStatistics();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    
                    string sqlUsers = "SELECT COUNT(*) FROM Users";
                    using (var cmd = new SQLiteCommand(sqlUsers, connection))
                    {
                        stats.TotalUsers = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                  
                    string sqlDoctors = "SELECT COUNT(*) FROM Doctors WHERE IsActive = 1";
                    using (var cmd = new SQLiteCommand(sqlDoctors, connection))
                    {
                        stats.TotalDoctors = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    
                    string sqlPatients = "SELECT COUNT(*) FROM Users WHERE Role = 'Client' AND IsActive = 1";
                    using (var cmd = new SQLiteCommand(sqlPatients, connection))
                    {
                        stats.TotalPatients = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                  
                    string sqlAppointments = "SELECT COUNT(*) FROM Appointments";
                    using (var cmd = new SQLiteCommand(sqlAppointments, connection))
                    {
                        stats.TotalAppointments = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                 
                    string sqlRevenue = "SELECT SUM(Price) FROM Appointments WHERE IsPaid = 1";
                    using (var cmd = new SQLiteCommand(sqlRevenue, connection))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            stats.TotalRevenue = Convert.ToDecimal(result);
                        }
                    }

                    
                    string sqlToday = "SELECT COUNT(*) FROM Appointments WHERE DATE(AppointmentDate) = DATE('now')";
                    using (var cmd = new SQLiteCommand(sqlToday, connection))
                    {
                        stats.TodayAppointments = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения статистики: {ex.Message}");
            }

            return stats;
        }

       
        public bool DeleteAppointment(int appointmentId)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Appointments WHERE Id = @appointmentId";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@appointmentId", appointmentId);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления записи: {ex.Message}");
                return false;
            }
        }

        
        public bool AddUser(User user)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Users (Username, Password, FullName, Role, Phone, Email, IsActive)
                VALUES (@username, @password, @fullName, @role, @phone, @email, @isActive)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", user.Username);
                        command.Parameters.AddWithValue("@password", user.Password);
                        command.Parameters.AddWithValue("@fullName", user.FullName);
                        command.Parameters.AddWithValue("@role", user.Role);
                        command.Parameters.AddWithValue("@phone", user.Phone ?? "");
                        command.Parameters.AddWithValue("@email", user.Email ?? "");
                        command.Parameters.AddWithValue("@isActive", user.IsActive);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления пользователя: {ex.Message}");
                return false;
            }
        }

     
        public bool AddDoctor(Doctor doctor)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Doctors (FullName, Specialization, Phone, Email, Office, IsActive)
                VALUES (@fullName, @specialization, @phone, @email, @office, @isActive)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@fullName", doctor.FullName);
                        command.Parameters.AddWithValue("@specialization", doctor.Specialization ?? "");
                        command.Parameters.AddWithValue("@phone", doctor.Phone ?? "");
                        command.Parameters.AddWithValue("@email", doctor.Email ?? "");
                        command.Parameters.AddWithValue("@office", doctor.Office ?? "");
                        command.Parameters.AddWithValue("@isActive", doctor.IsActive);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления врача: {ex.Message}");
                return false;
            }
        }

        
        public bool AddService(Service service)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Services (Name, Description, Price, Category)
                VALUES (@name, @description, @price, @category)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", service.Name);
                        command.Parameters.AddWithValue("@description", service.Description ?? "");
                        command.Parameters.AddWithValue("@price", service.Price);
                        command.Parameters.AddWithValue("@category", service.Category ?? "");

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления услуги: {ex.Message}");
                return false;
            }
        }






        public List<Appointment> GetDoctorAppointments(int doctorId)
        {
            var appointments = new List<Appointment>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string sql = @"
                SELECT a.*, 
                       d.FullName as DoctorName,
                       u.FullName as PatientName
                FROM Appointments a
                LEFT JOIN Doctors d ON a.DoctorId = d.Id
                LEFT JOIN Users u ON a.PatientId = u.Id
                WHERE a.DoctorId = @doctorId
                ORDER BY a.AppointmentDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doctorId", doctorId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                appointments.Add(new Appointment
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    PatientId = Convert.ToInt32(reader["PatientId"]),
                                    DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                    AppointmentDate = DateTime.Parse(reader["AppointmentDate"].ToString()),
                                    ServiceType = reader["ServiceType"].ToString(),
                                    Notes = reader["Notes"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    IsPaid = Convert.ToBoolean(reader["IsPaid"]),
                                    DoctorName = reader["DoctorName"].ToString(),
                                    PatientName = reader["PatientName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения записей врача: {ex.Message}");
            }

            return appointments;
        }


   





    }



    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }

    public class ClinicStatistics
    {
        public int TotalUsers { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public int TotalAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public decimal TotalRevenue { get; set; }

        public string TotalRevenueFormatted => TotalRevenue.ToString("C");
    }

    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Office { get; set; }
        public bool IsActive { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public string PriceFormatted => Price.ToString("C");
    }

    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string ServiceType { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
        public bool IsPaid { get; set; }

   
        public string DoctorName { get; set; }
        public string PatientName { get; set; }

        public string AppointmentDateFormatted => AppointmentDate.ToString("dd.MM.yyyy HH:mm");
        public string PriceFormatted => Price.ToString("C");
        public string StatusText
        {
            get
            {
                return Status switch
                {
                    "Scheduled" => "Запланировано",
                    "Completed" => "Завершено",
                    "Cancelled" => "Отменено",
                    _ => Status
                };
            }
        }
    }

}



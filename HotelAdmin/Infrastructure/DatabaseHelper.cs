using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using HotelAdmin.Model;

namespace HotelAdmin.Infrastructure
{
    public class DatabaseHelper
    {
        //подключение к локальному файлу бд
        private static string connectionString = "Data Source=hotel.db;Version=3;";

        //создание таблиц и стартовых данных при первом запуске
        public static void InitializeDatabase()
        {
            bool isNew = !File.Exists("hotel.db");

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                //1. таблица категорий номеров
                string sqlCategories = @"CREATE TABLE IF NOT EXISTS RoomCategories (
                                         Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                         Name TEXT,
                                         PricePerNight REAL)";

                //2. таблица номеров
                string sqlRooms = @"CREATE TABLE IF NOT EXISTS Rooms (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    RoomNumber TEXT,
                                    Capacity INTEGER,
                                    Status TEXT,
                                    RoomCategoryId INTEGER)";

                //3. таблица гостей
                string sqlGuests = @"CREATE TABLE IF NOT EXISTS Guests (
                                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                     FullName TEXT,
                                     Phone TEXT,
                                     Passport TEXT,
                                     VisitsCount INTEGER)";

                //4. таблица бронирований
                string sqlBookings = @"CREATE TABLE IF NOT EXISTS Bookings (
                                       Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       RoomId INTEGER,
                                       GuestId INTEGER,
                                       CheckInDate TEXT,
                                       CheckOutDate TEXT,
                                       TotalPrice REAL,
                                       Status TEXT)";

                //отправляем команлы в sqlite чтобы таблицы появились внутри файла
                new SQLiteCommand(sqlCategories, conn).ExecuteNonQuery();
                new SQLiteCommand(sqlRooms, conn).ExecuteNonQuery();
                new SQLiteCommand(sqlGuests, conn).ExecuteNonQuery();
                new SQLiteCommand(sqlBookings, conn).ExecuteNonQuery();

                //если база создана впервые, добавляем тестовые записи
                if (isNew)
                {
                    //категории
                    new SQLiteCommand("INSERT INTO RoomCategories (Name, PricePerNight) VALUES ('Эконом', 2500)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO RoomCategories (Name, PricePerNight) VALUES ('Стандарт', 4000)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO RoomCategories (Name, PricePerNight) VALUES ('Люкс', 8000)", conn).ExecuteNonQuery();

                    //номера
                    new SQLiteCommand("INSERT INTO Rooms (RoomNumber, Capacity, Status, RoomCategoryId) VALUES ('101', 1, 'Свободен', 1)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Rooms (RoomNumber, Capacity, Status, RoomCategoryId) VALUES ('102', 2, 'Свободен', 1)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Rooms (RoomNumber, Capacity, Status, RoomCategoryId) VALUES ('201', 2, 'Занят', 2)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Rooms (RoomNumber, Capacity, Status, RoomCategoryId) VALUES ('202', 2, 'Уборка', 2)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Rooms (RoomNumber, Capacity, Status, RoomCategoryId) VALUES ('301', 3, 'Свободен', 3)", conn).ExecuteNonQuery();

                    //гости
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Ковалев Дмитрий Сергеевич', '+79834784522', '5019 482731', 3)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Соколова Елена Андреевна', '+79136428917', '5017 839104', 6)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Морозов Артем Владимирович', '+79231947605', '5021 317492', 0)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Белова Наталья Игоревна', '+79528031469', '4518 674285', 2)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Громов Алексей Николаевич', '+79609415823', '5416 290518', 8)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Тихонова Ольга Викторовна', '+79162749038', '4619 741820', 1)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Зайцев Кирилл Павлович', '+79053816294', '5020 528943', 4)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Мельникова Дарья Дмитриевна', '+79994172856', '5023 196407', 0)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Волков Роман Олегович', '+79267350914', '4515 803269', 5)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Крылова Анна Михайловна', '+79815623480', '4018 395174', 2)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Федоров Илья Александрович', '+79148290361', '5016 947312', 1)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Павлова Марина Евгеньевна', '+79532167489', '5022 614829', 7)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Степанов Никита Юрьевич', '+79036948152', '4520 273618', 0)", conn).ExecuteNonQuery();
                    new SQLiteCommand("INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('Орлова Виктория Константиновна', '+79294058731', '5018 762940', 3)", conn).ExecuteNonQuery();

                    //одна текущая бронь 
                    string d1 = DateTime.Today.ToString("yyyy-MM-dd");
                    string d2 = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");
                    new SQLiteCommand($"INSERT INTO Bookings (RoomId, GuestId, CheckInDate, CheckOutDate, TotalPrice, Status) VALUES (3, 1, '{d1}', '{d2}', 11400, 'Проживает')", conn).ExecuteNonQuery();
                }
            }
        }

        //КАТЕГОРИИ

        public static List<RoomCategory> GetCategories()
        {
            List<RoomCategory> list = new List<RoomCategory>();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand("SELECT * FROM RoomCategories", conn);
                SQLiteDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    RoomCategory c = new RoomCategory();
                    c.Id = Convert.ToInt32(reader["Id"]);
                    c.Name = reader["Name"].ToString();
                    c.PricePerNight = Convert.ToDecimal(reader["PricePerNight"]);
                    list.Add(c);
                }
            }
            return list;
        }

        //НОМЕРА

        public static List<Room> GetRooms()
        {
            List<Room> list = new List<Room>();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                //берем данные номера и подтягиваем название и цену из таблицы категорий
                string sql = @"SELECT Rooms.*, RoomCategories.Name, RoomCategories.PricePerNight 
                               FROM Rooms 
                               JOIN RoomCategories ON Rooms.RoomCategoryId = RoomCategories.Id
                               ORDER BY Rooms.RoomNumber";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Room r = new Room();
                    r.Id = Convert.ToInt32(reader["Id"]);
                    r.RoomNumber = reader["RoomNumber"].ToString();
                    r.Capacity = Convert.ToInt32(reader["Capacity"]);
                    r.Status = reader["Status"].ToString();
                    r.RoomCategoryId = Convert.ToInt32(reader["RoomCategoryId"]);
                    r.CategoryName = reader["Name"].ToString();
                    r.PricePerNight = Convert.ToDecimal(reader["PricePerNight"]);
                    list.Add(r);
                }
            }
            return list;
        }

        //обновить статус номера (Свободен / Занят / Уборка)
        public static void UpdateRoomStatus(int roomId, string newStatus)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = $"UPDATE Rooms SET Status = '{newStatus}' WHERE Id = {roomId}";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        //ГОСТИ

        public static List<Guest> GetGuests()
        {
            List<Guest> list = new List<Guest>();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand("SELECT * FROM Guests ORDER BY FullName", conn);
                SQLiteDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Guest g = new Guest();
                    g.Id = Convert.ToInt32(reader["Id"]);
                    g.FullName = reader["FullName"].ToString();
                    g.Phone = reader["Phone"].ToString();
                    g.Passport = reader["Passport"].ToString();
                    g.VisitsCount = Convert.ToInt32(reader["VisitsCount"]);
                    list.Add(g);
                }
            }
            return list;
        }

        public static void AddGuest(Guest g)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = $"INSERT INTO Guests (FullName, Phone, Passport, VisitsCount) VALUES ('{g.FullName}', '{g.Phone}', '{g.Passport}', {g.VisitsCount})";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        public static void UpdateGuest(Guest g)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = $"UPDATE Guests SET FullName = '{g.FullName}', Phone = '{g.Phone}', Passport = '{g.Passport}', VisitsCount = {g.VisitsCount} WHERE Id = {g.Id}";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        public static void DeleteGuest(int guestId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                new SQLiteCommand($"DELETE FROM Guests WHERE Id = {guestId}", conn).ExecuteNonQuery();
            }
        }

        //увеличить счетчик визитов при выселении гостя (для программы лояльности)
        public static void IncrementGuestVisits(int guestId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                new SQLiteCommand($"UPDATE Guests SET VisitsCount = VisitsCount + 1 WHERE Id = {guestId}", conn).ExecuteNonQuery();
            }
        }

        //БРОНИРОВАНИЯ

        public static List<Booking> GetBookings()
        {
            List<Booking> list = new List<Booking>();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                //подтягиваем номер комнаты, фио и телефон гостя для таблицы заездов
                string sql = @"SELECT Bookings.*, Rooms.RoomNumber, Guests.FullName, Guests.Phone 
                               FROM Bookings 
                               JOIN Rooms ON Bookings.RoomId = Rooms.Id 
                               JOIN Guests ON Bookings.GuestId = Guests.Id
                               ORDER BY Bookings.Id DESC";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Booking b = new Booking();
                    b.Id = Convert.ToInt32(reader["Id"]);
                    b.RoomId = Convert.ToInt32(reader["RoomId"]);
                    b.GuestId = Convert.ToInt32(reader["GuestId"]);
                    b.CheckInDate = reader["CheckInDate"].ToString();
                    b.CheckOutDate = reader["CheckOutDate"].ToString();
                    b.TotalPrice = Convert.ToDecimal(reader["TotalPrice"]);
                    b.Status = reader["Status"].ToString();
                    b.RoomNumber = reader["RoomNumber"].ToString();
                    b.GuestName = reader["FullName"].ToString();
                    b.GuestPhone = reader["Phone"].ToString();
                    list.Add(b);
                }
            }
            return list;
        }

        //проверка свободен ли номер на выбранные даты (формат гггг-мм-дд)
        public static bool IsRoomFree(int roomId, string checkInDate, string checkOutDate, int excludeBookingId = 0)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = $@"SELECT COUNT(*) FROM Bookings 
                                WHERE RoomId = {roomId} 
                                AND Id != {excludeBookingId}
                                AND Status != 'Отменена' AND Status != 'Завершена'
                                AND ('{checkInDate}' < CheckOutDate AND '{checkOutDate}' > CheckInDate)";
                int count = Convert.ToInt32(new SQLiteCommand(sql, conn).ExecuteScalar());
                return count == 0;
            }
        }

        public static void AddBooking(Booking b)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                //переводим сумму в строку с точкой, чтобы sqlite корректно сохранил число
                string price = b.TotalPrice.ToString(CultureInfo.InvariantCulture);
                string sql = $"INSERT INTO Bookings (RoomId, GuestId, CheckInDate, CheckOutDate, TotalPrice, Status) VALUES ({b.RoomId}, {b.GuestId}, '{b.CheckInDate}', '{b.CheckOutDate}', {price}, '{b.Status}')";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        //редактирование бронирования (даты, номер, гость, цена, статус)
        public static void UpdateBooking(Booking b)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                //переводим сумму в строку с точкой, чтобы sqlite корректно сохранил число
                string price = b.TotalPrice.ToString(CultureInfo.InvariantCulture);
                string sql = $"UPDATE Bookings SET RoomId = {b.RoomId}, GuestId = {b.GuestId}, CheckInDate = '{b.CheckInDate}', CheckOutDate = '{b.CheckOutDate}', TotalPrice = {price}, Status = '{b.Status}' WHERE Id = {b.Id}";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        //удаление бронирования из бд
        public static void DeleteBooking(int bookingId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                new SQLiteCommand($"DELETE FROM Bookings WHERE Id = {bookingId}", conn).ExecuteNonQuery();
            }
        }

        public static void UpdateBookingStatus(int bookingId, string newStatus)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                new SQLiteCommand($"UPDATE Bookings SET Status = '{newStatus}' WHERE Id = {bookingId}", conn).ExecuteNonQuery();
            }
        }
    }
}
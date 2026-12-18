using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using HotelAdmin.Infrastructure;
using HotelAdmin.Model;

namespace HotelAdmin.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        //списки данных для отображения на экране
        public ObservableCollection<Room> Rooms { get; set; }
        public ObservableCollection<Room> CleaningRooms { get; set; }
        public ObservableCollection<RoomCategory> Categories { get; set; }
        public ObservableCollection<Guest> AllGuests { get; set; }
        public ObservableCollection<Guest> Guests { get; set; }
        public ObservableCollection<Booking> Bookings { get; set; }

        //список статусов для выпадающего списка бронирования
        public List<string> BookingStatuses { get; set; }

        //выбранный номер на вкладке номеров
        private Room selectedRoom;
        public Room SelectedRoom
        {
            get { return selectedRoom; }
            set { selectedRoom = value; OnPropertyChanged(); }
        }

        //выбранный номер в очереди на уборку
        private Room selectedCleaningRoom;
        public Room SelectedCleaningRoom
        {
            get { return selectedCleaningRoom; }
            set { selectedCleaningRoom = value; OnPropertyChanged(); }
        }

        //выбранная бронь в таблице
        private Booking selectedBooking;
        public Booking SelectedBooking
        {
            get { return selectedBooking; }
            set
            {
                selectedBooking = value;
                OnPropertyChanged();
                //если выбрали бронь в таблице, подставляем ее данные в форму
                if (selectedBooking != null)
                {
                    FillBookingForm(selectedBooking);
                }
            }
        }

        //выбранный гость в форме бронирования
        private Guest bookingGuest;
        public Guest BookingGuest
        {
            get { return bookingGuest; }
            set
            {
                bookingGuest = value;
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        //выбранный номер в форме бронирования
        private Room bookingRoom;
        public Room BookingRoom
        {
            get { return bookingRoom; }
            set
            {
                bookingRoom = value;
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        //дата заезда
        private DateTime checkInDate;
        public DateTime CheckInDate
        {
            get { return checkInDate; }
            set
            {
                checkInDate = value;
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        //дата выезда
        private DateTime checkOutDate;
        public DateTime CheckOutDate
        {
            get { return checkOutDate; }
            set
            {
                checkOutDate = value;
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        //статус брони для редактирования
        private string bookingStatus;
        public string BookingStatus
        {
            get { return bookingStatus; }
            set { bookingStatus = value; OnPropertyChanged(); }
        }

        //количество ночей проживания
        private int nightsCount;
        public int NightsCount
        {
            get { return nightsCount; }
            set { nightsCount = value; OnPropertyChanged(); }
        }

        //процент скидки выбранного гостя
        private int guestDiscountPercent;
        public int GuestDiscountPercent
        {
            get { return guestDiscountPercent; }
            set { guestDiscountPercent = value; OnPropertyChanged(); }
        }

        //итоговая цена со скидкой
        private decimal calculatedTotalPrice;
        public decimal CalculatedTotalPrice
        {
            get { return calculatedTotalPrice; }
            set { calculatedTotalPrice = value; OnPropertyChanged(); }
        }

        //строка поиска гостей по фио
        private string guestSearchText;
        public string GuestSearchText
        {
            get { return guestSearchText; }
            set
            {
                guestSearchText = value;
                OnPropertyChanged();
                FilterGuests();
            }
        }

        //выбранный гость в таблице гостей
        private Guest selectedGuest;
        public Guest SelectedGuest
        {
            get { return selectedGuest; }
            set
            {
                selectedGuest = value;
                OnPropertyChanged();
                //подставляем данные гостя в поля редактирования
                if (selectedGuest != null)
                {
                    GuestFullName = selectedGuest.FullName;
                    GuestPhone = selectedGuest.Phone;
                    GuestPassport = selectedGuest.Passport;
                }
            }
        }

        //поля формы гостя
        private string guestFullName;
        public string GuestFullName
        {
            get { return guestFullName; }
            set { guestFullName = value; OnPropertyChanged(); }
        }

        private string guestPhone;
        public string GuestPhone
        {
            get { return guestPhone; }
            set { guestPhone = value; OnPropertyChanged(); }
        }

        private string guestPassport;
        public string GuestPassport
        {
            get { return guestPassport; }
            set { guestPassport = value; OnPropertyChanged(); }
        }

        //текст уведомления или ошибки для строки статуса внизу окна
        private string statusMessage;
        public string StatusMessage
        {
            get { return statusMessage; }
            set { statusMessage = value; OnPropertyChanged(); }
        }

        //команды для кнопок
        public RelayCommand SendToCleaningCommand { get; set; }
        public RelayCommand FinishCleaningCommand { get; set; }
        public RelayCommand AddBookingCommand { get; set; }
        public RelayCommand UpdateBookingCommand { get; set; }
        public RelayCommand DeleteBookingCommand { get; set; }
        public RelayCommand ClearBookingFormCommand { get; set; }
        public RelayCommand CheckInCommand { get; set; }
        public RelayCommand CheckOutCommand { get; set; }
        public RelayCommand AddGuestCommand { get; set; }
        public RelayCommand UpdateGuestCommand { get; set; }
        public RelayCommand DeleteGuestCommand { get; set; }
        public RelayCommand ClearGuestFormCommand { get; set; }

        public MainViewModel()
        {
            Rooms = new ObservableCollection<Room>();
            CleaningRooms = new ObservableCollection<Room>();
            Categories = new ObservableCollection<RoomCategory>();
            AllGuests = new ObservableCollection<Guest>();
            Guests = new ObservableCollection<Guest>();
            Bookings = new ObservableCollection<Booking>();

            BookingStatuses = new List<string> { "Активна", "Проживает", "Завершена", "Отменена" };

            //значения по умолчанию для полей ввода
            checkInDate = DateTime.Today;
            checkOutDate = DateTime.Today.AddDays(1);
            bookingStatus = "Активна";
            guestSearchText = "";
            guestFullName = "";
            guestPhone = "";
            guestPassport = "";
            statusMessage = "Готово к работе.";

            //связываем команды с методами
            SendToCleaningCommand = new RelayCommand(SendToCleaning, obj => SelectedRoom != null);
            FinishCleaningCommand = new RelayCommand(FinishCleaning, obj => SelectedCleaningRoom != null);
            AddBookingCommand = new RelayCommand(AddBooking);
            UpdateBookingCommand = new RelayCommand(UpdateBooking, obj => SelectedBooking != null);
            DeleteBookingCommand = new RelayCommand(DeleteBooking, obj => SelectedBooking != null);
            ClearBookingFormCommand = new RelayCommand(obj => ClearBookingForm());
            CheckInCommand = new RelayCommand(CheckIn, obj => SelectedBooking != null);
            CheckOutCommand = new RelayCommand(CheckOut, obj => SelectedBooking != null);
            AddGuestCommand = new RelayCommand(AddGuest);
            UpdateGuestCommand = new RelayCommand(UpdateGuest, obj => SelectedGuest != null);
            DeleteGuestCommand = new RelayCommand(DeleteGuest, obj => SelectedGuest != null);
            ClearGuestFormCommand = new RelayCommand(obj => ClearGuestForm());

            //загружаем все таблицы из бд
            LoadData();
            RecalculatePrice();
        }

        //загрузка всех списков из бд
        private void LoadData()
        {
            Categories.Clear();
            foreach (RoomCategory c in DatabaseHelper.GetCategories())
            {
                Categories.Add(c);
            }

            Rooms.Clear();
            CleaningRooms.Clear();
            foreach (Room r in DatabaseHelper.GetRooms())
            {
                Rooms.Add(r);
                //номера со статусом уборка сразу добавляем в очередь на уборку
                if (r.Status == "Уборка")
                {
                    CleaningRooms.Add(r);
                }
            }

            AllGuests.Clear();
            foreach (Guest g in DatabaseHelper.GetGuests())
            {
                AllGuests.Add(g);
            }
            FilterGuests();

            Bookings.Clear();
            foreach (Booking b in DatabaseHelper.GetBookings())
            {
                Bookings.Add(b);
            }
        }

        //фильтрация списка гостей по введенному тексту поиска
        private void FilterGuests()
        {
            Guests.Clear();
            string search = "";
            if (GuestSearchText != null)
            {
                search = GuestSearchText.Trim().ToLower();
            }

            foreach (Guest g in AllGuests)
            {
                if (search == "" || g.FullName.ToLower().Contains(search))
                {
                    Guests.Add(g);
                }
            }
        }

        //отправка выбранного номера на уборку
        private void SendToCleaning(object obj)
        {
            if (SelectedRoom == null)
            {
                return;
            }
            if (SelectedRoom.Status == "Уборка")
            {
                StatusMessage = "Этот номер уже находится в очереди на уборку.";
                return;
            }
            if (SelectedRoom.Status == "Занят")
            {
                StatusMessage = "Нельзя отправить занятый номер на уборку. Сначала выселите гостя.";
                return;
            }

            string roomNumber = SelectedRoom.RoomNumber;
            DatabaseHelper.UpdateRoomStatus(SelectedRoom.Id, "Уборка");
            LoadData();
            StatusMessage = "Номер №" + roomNumber + " отправлен в очередь на уборку.";
        }

        //завершение уборки и возврат номера в статус свободен
        private void FinishCleaning(object obj)
        {
            if (SelectedCleaningRoom == null)
            {
                return;
            }

            string roomNumber = SelectedCleaningRoom.RoomNumber;
            DatabaseHelper.UpdateRoomStatus(SelectedCleaningRoom.Id, "Свободен");
            SelectedCleaningRoom = null;
            LoadData();
            StatusMessage = "Уборка номера №" + roomNumber + " завершена.";
        }

        //подстановка данных выбранной брони в поля формы
        private void FillBookingForm(Booking b)
        {
            BookingGuest = null;
            foreach (Guest g in AllGuests)
            {
                if (g.Id == b.GuestId)
                {
                    BookingGuest = g;
                    break;
                }
            }

            BookingRoom = null;
            foreach (Room r in Rooms)
            {
                if (r.Id == b.RoomId)
                {
                    BookingRoom = r;
                    break;
                }
            }

            DateTime dtIn;
            if (DateTime.TryParse(b.CheckInDate, out dtIn))
            {
                CheckInDate = dtIn;
            }

            DateTime dtOut;
            if (DateTime.TryParse(b.CheckOutDate, out dtOut))
            {
                CheckOutDate = dtOut;
            }

            BookingStatus = b.Status;
            RecalculatePrice();
        }

        //расчет количества ночей и итоговой цены со скидкой
        private void RecalculatePrice()
        {
            int nights = (CheckOutDate.Date - CheckInDate.Date).Days;
            if (nights < 0)
            {
                nights = 0;
            }
            NightsCount = nights;

            int discount = 0;
            if (BookingGuest != null)
            {
                discount = BookingGuest.DiscountPercent;
            }
            GuestDiscountPercent = discount;

            if (BookingRoom != null && nights > 0)
            {
                decimal basePrice = BookingRoom.PricePerNight * nights;
                decimal discountSum = basePrice * discount / 100;
                CalculatedTotalPrice = basePrice - discountSum;
            }
            else
            {
                CalculatedTotalPrice = 0;
            }
        }

        //создание новой брони
        private void AddBooking(object obj)
        {
            if (BookingGuest == null || BookingRoom == null)
            {
                StatusMessage = "Выберите гостя и номер для бронирования.";
                return;
            }
            if (CheckOutDate.Date <= CheckInDate.Date)
            {
                StatusMessage = "Дата выезда должна быть позже даты заезда!";
                return;
            }

            string inStr = CheckInDate.ToString("yyyy-MM-dd");
            string outStr = CheckOutDate.ToString("yyyy-MM-dd");

            //проверяем свободен ли номер на выбранные даты
            if (!DatabaseHelper.IsRoomFree(BookingRoom.Id, inStr, outStr))
            {
                StatusMessage = "Номер №" + BookingRoom.RoomNumber + " уже занят на выбранные даты! Бронирование запрещено.";
                return;
            }

            RecalculatePrice();

            Booking b = new Booking();
            b.RoomId = BookingRoom.Id;
            b.GuestId = BookingGuest.Id;
            b.CheckInDate = inStr;
            b.CheckOutDate = outStr;
            b.TotalPrice = CalculatedTotalPrice;
            b.Status = "Активна";

            DatabaseHelper.AddBooking(b);
            LoadData();
            ClearBookingForm();
            StatusMessage = "Бронирование успешно создано!";
        }

        //сохранение изменений выбранной брони
        private void UpdateBooking(object obj)
        {
            if (SelectedBooking == null)
            {
                return;
            }
            if (BookingGuest == null || BookingRoom == null)
            {
                StatusMessage = "Выберите гостя и номер.";
                return;
            }
            if (CheckOutDate.Date <= CheckInDate.Date)
            {
                StatusMessage = "Дата выезда должна быть позже даты заезда!";
                return;
            }

            string inStr = CheckInDate.ToString("yyyy-MM-dd");
            string outStr = CheckOutDate.ToString("yyyy-MM-dd");
            string status = BookingStatus;
            if (string.IsNullOrEmpty(status))
            {
                status = SelectedBooking.Status;
            }

            //проверяем даты, исключая саму редактируемую бронь
            if (status != "Отменена" && status != "Завершена")
            {
                if (!DatabaseHelper.IsRoomFree(BookingRoom.Id, inStr, outStr, SelectedBooking.Id))
                {
                    StatusMessage = "Номер №" + BookingRoom.RoomNumber + " занят на выбранные даты!";
                    return;
                }
            }

            RecalculatePrice();

            Booking b = new Booking();
            b.Id = SelectedBooking.Id;
            b.RoomId = BookingRoom.Id;
            b.GuestId = BookingGuest.Id;
            b.CheckInDate = inStr;
            b.CheckOutDate = outStr;
            b.TotalPrice = CalculatedTotalPrice;
            b.Status = status;

            DatabaseHelper.UpdateBooking(b);
            LoadData();
            ClearBookingForm();
            StatusMessage = "Изменения брони сохранены!";
        }

        //удаление выбранной брони
        private void DeleteBooking(object obj)
        {
            if (SelectedBooking == null)
            {
                return;
            }

            //если гость проживал по этой брони, освобождаем номер
            if (SelectedBooking.Status == "Проживает")
            {
                DatabaseHelper.UpdateRoomStatus(SelectedBooking.RoomId, "Свободен");
            }

            DatabaseHelper.DeleteBooking(SelectedBooking.Id);
            LoadData();
            ClearBookingForm();
            StatusMessage = "Бронь удалена.";
        }

        //сброс полей формы бронирования
        private void ClearBookingForm()
        {
            SelectedBooking = null;
            BookingGuest = null;
            BookingRoom = null;
            CheckInDate = DateTime.Today;
            CheckOutDate = DateTime.Today.AddDays(1);
            BookingStatus = "Активна";
            RecalculatePrice();
        }

        //заселение гостя по выбранной брони
        private void CheckIn(object obj)
        {
            if (SelectedBooking == null)
            {
                return;
            }
            if (SelectedBooking.Status != "Активна")
            {
                StatusMessage = "Заселить можно только бронь со статусом «Активна»!";
                return;
            }

            //проверяем, не занят ли номер и не на уборке ли он
            foreach (Room r in Rooms)
            {
                if (r.Id == SelectedBooking.RoomId)
                {
                    if (r.Status == "Уборка")
                    {
                        StatusMessage = "Номер №" + r.RoomNumber + " сейчас на уборке! Сначала завершите уборку.";
                        return;
                    }
                    if (r.Status == "Занят")
                    {
                        StatusMessage = "Номер №" + r.RoomNumber + " сейчас занят!";
                        return;
                    }
                    break;
                }
            }

            DatabaseHelper.UpdateBookingStatus(SelectedBooking.Id, "Проживает");
            DatabaseHelper.UpdateRoomStatus(SelectedBooking.RoomId, "Занят");
            LoadData();
            ClearBookingForm();
            StatusMessage = "Гость заселен!";
        }

        //выселение гостя, отправка номера на уборку и увеличение визитов гостя
        private void CheckOut(object obj)
        {
            if (SelectedBooking == null)
            {
                return;
            }
            if (SelectedBooking.Status != "Проживает")
            {
                StatusMessage = "Выселить можно только проживающего гостя!";
                return;
            }

            DatabaseHelper.UpdateBookingStatus(SelectedBooking.Id, "Завершена");
            DatabaseHelper.UpdateRoomStatus(SelectedBooking.RoomId, "Уборка");
            DatabaseHelper.IncrementGuestVisits(SelectedBooking.GuestId);
            LoadData();
            ClearBookingForm();
            StatusMessage = "Гость выселен! Номер отправлен на уборку, визит добавлен в программу лояльности.";
        }

        //добавление нового гостя
        private void AddGuest(object obj)
        {
            if (string.IsNullOrWhiteSpace(GuestFullName))
            {
                StatusMessage = "Введите ФИО гостя!";
                return;
            }

            Guest g = new Guest();
            g.FullName = GuestFullName.Trim();
            g.Phone = GuestPhone.Trim();
            g.Passport = GuestPassport.Trim();
            g.VisitsCount = 0;

            DatabaseHelper.AddGuest(g);
            LoadData();
            ClearGuestForm();
            StatusMessage = "Гость добавлен!";
        }

        //редактирование выбранного гостя
        private void UpdateGuest(object obj)
        {
            if (SelectedGuest == null)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(GuestFullName))
            {
                StatusMessage = "Введите ФИО гостя!";
                return;
            }

            Guest g = new Guest();
            g.Id = SelectedGuest.Id;
            g.FullName = GuestFullName.Trim();
            g.Phone = GuestPhone.Trim();
            g.Passport = GuestPassport.Trim();
            g.VisitsCount = SelectedGuest.VisitsCount;

            DatabaseHelper.UpdateGuest(g);
            LoadData();
            ClearGuestForm();
            StatusMessage = "Данные гостя обновлены!";
        }

        //удаление выбранного гостя
        private void DeleteGuest(object obj)
        {
            if (SelectedGuest == null)
            {
                return;
            }

            //проверяем, есть ли у гостя бронирования
            foreach (Booking b in Bookings)
            {
                if (b.GuestId == SelectedGuest.Id)
                {
                    StatusMessage = "Нельзя удалить гостя, у которого есть бронирования!";
                    return;
                }
            }

            DatabaseHelper.DeleteGuest(SelectedGuest.Id);
            LoadData();
            ClearGuestForm();
            StatusMessage = "Гость удален.";
        }

        //сброс полей формы гостя
        private void ClearGuestForm()
        {
            SelectedGuest = null;
            GuestFullName = "";
            GuestPhone = "";
            GuestPassport = "";
        }
    }
}

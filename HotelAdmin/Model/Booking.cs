using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelAdmin.Model
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int GuestId { get; set; }
        //дата заезда (гггг-мм-дд)
        public string CheckInDate { get; set; }
        //дата выезда (гггг-мм-дд)
        public string CheckOutDate { get; set; }
        //итоговая цена с учетом скидки
        public decimal TotalPrice { get; set; }
        //(активна, проживает, завершена, отменена)
        public string Status { get; set; }
        public string RoomNumber { get; set; }
        public string GuestName { get; set; }
        public string GuestPhone { get; set; }
    }
}

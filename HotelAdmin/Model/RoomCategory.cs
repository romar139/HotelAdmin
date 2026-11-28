using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelAdmin.Model
{
    public class RoomCategory
    {
        public int Id { get; set; }
        // (эконом, стандарт, люкс)
        public string Name { get; set; }
        public decimal PricePerNight { get; set; }
        public string DisplayInfo
        {
            get { return Name + " (" + PricePerNight + " руб./сут.)"; }
        }
    }
}

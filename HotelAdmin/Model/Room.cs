using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelAdmin.Model
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        //кол во спальных мест 
        public int Capacity { get; set; }
        //(свободен, занят, уборка)
        public string Status { get; set; }
        //айди категории номера
        public int RoomCategoryId { get; set; }

        //поля из связанной таблицы категорий для удобного вывода
        public string CategoryName { get; set; }
        public decimal PricePerNight { get; set; }

        //цвет карточки номера 
        public string StatusColor
        {
            get
            {
                if (Status == "Свободен")
                {
                    return "#D4EDDA"; //зеленый
                }
                if (Status == "Занят")
                {
                    return "#F8D7DA"; //красный
                }
                return "#FFF3CD"; //желтый (очередь на уборку)
            }
        }

        public string DisplayTitle
        {
            get { return "№" + RoomNumber + " — " + CategoryName + " (" + PricePerNight + " руб.)"; }
        }
    }
}

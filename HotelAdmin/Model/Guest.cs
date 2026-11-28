using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelAdmin.Model
{
    public class Guest
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        //серия и номер
        public string Passport { get; set; }
        //количество завершенных проживаний (для программы лояльности)
        public int VisitsCount { get; set; }

        //автоматический расчет скидки по программе лояльности
        public int DiscountPercent
        {
            get
            {
                if (VisitsCount >= 5)
                {
                    return 10; //вип гость скидка 10%
                }
                if (VisitsCount >= 2)
                {
                    return 5; //постоянный гость скидка 5%
                }
                return 0; //новый гость без скидки
            }
        }

        //статус гостя в программе лояльности для отображения в таблице
        public string LoyaltyStatus
        {
            get
            {
                if (DiscountPercent == 10)
                {
                    return "VIP (10%)";
                }
                if (DiscountPercent == 5)
                {
                    return "Постоянный (5%)";
                }
                return "Базовый (0%)";
            }
        }

        public string DisplayInfo
        {
            get { return FullName + " (тел: " + Phone + ", скидка: " + DiscountPercent + "%)"; }
        }
    }
}


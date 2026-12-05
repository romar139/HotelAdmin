using System.Windows;
using HotelAdmin.Infrastructure;

namespace HotelAdmin
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //создаем базу данных hotel.db при запуске программы
            DatabaseHelper.InitializeDatabase();
        }
    }
}
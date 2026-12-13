using System.Windows;
using HotelAdmin.ViewModel;

namespace HotelAdmin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //привязываем главную модель представления к окну
            DataContext = new MainViewModel();
        }
    }
}

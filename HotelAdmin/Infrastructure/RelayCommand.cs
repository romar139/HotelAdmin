using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HotelAdmin.Infrastructure
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> execute;
        private readonly Func<object, bool> canExecute;

        //событие для перепроверки активности кнопок
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        //конструктор команды
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            this.execute = execute; //действие при нажатии на кнопку
            this.canExecute = canExecute; //условие активности кнопки
        }

        //проверка можно ли нажать кнопку
        public bool CanExecute(object parameter)
        {
            if (canExecute == null)
            {
                return true;
            }
            return canExecute(parameter);
        }

        //выполнение действия
        public void Execute(object parameter)
        {
            execute(parameter);
        }
    }
}


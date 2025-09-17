using System.Windows;

namespace PracticalWork6
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// Главный класс приложения WPF
    /// </summary>
    public partial class App : Application
    {
        // Конструктор приложения - выполняется при запуске
        public App()
        {
            // Здесь можно инициализировать глобальные настройки приложения
        }

        // Метод вызывается при запуске приложения
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Дополнительная логика инициализации
        }
    }
}
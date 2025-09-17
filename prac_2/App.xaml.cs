using System.Windows;

namespace WpfLayoutDemo
{
  public partial class App : Application
  {
    protected override void OnStartup(StartupEventArgs e)
    {
      try
      {
        base.OnStartup(e);

        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
      }
      catch (System.Exception ex)
      {
        MessageBox.Show($"Критическая ошибка при запуске приложения: {ex.Message}",
                       "Ошибка запуска",
                       MessageBoxButton.OK,
                       MessageBoxImage.Error);

        Shutdown(1);
      }
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
      MessageBox.Show($"Произошла необработанная ошибка: {e.Exception.Message}",
                     "Системная ошибка",
                     MessageBoxButton.OK,
                     MessageBoxImage.Error);
      e.Handled = true;
    }
  }
}

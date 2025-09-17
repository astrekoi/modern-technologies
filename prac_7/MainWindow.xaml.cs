using System;
using System.Windows;
using System.Windows.Threading;

namespace prac_7
{
  public partial class MainWindow : Window
  {
    private DispatcherTimer timer;

    public MainWindow()
    {
      InitializeComponent();

      // Инициализация таймера для отображения времени в статусной панели
      InitializeTimer();

      // Настройка обработчиков событий
      SetupEventHandlers();
    }

    private void InitializeTimer()
    {
      timer = new DispatcherTimer();
      timer.Interval = TimeSpan.FromSeconds(1);
      timer.Tick += Timer_Tick;
      timer.Start();
    }
    private void SetupEventHandlers()
    {
      // Обработчик для обычной кнопки
      btnNormal.Click += (sender, e) =>
      {
        MessageBox.Show("Нажата обычная кнопка!", "Информация",
                  MessageBoxButton.OK, MessageBoxImage.Information);
      };

      // Обработчик для кнопки с шаблоном
      btnCustom.Click += (sender, e) =>
      {
        MessageBox.Show("Нажата кнопка с пользовательским шаблоном!", "Информация",
                  MessageBoxButton.OK, MessageBoxImage.Information);
      };

      // Обработчик для чекбокса
      check.Checked += (sender, e) =>
      {
        MessageBox.Show("Показ деталей включен", "Статус");
      };

      check.Unchecked += (sender, e) =>
      {
        MessageBox.Show("Показ деталей выключен", "Статус");
      };
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
      txtTime.Text = $"Время: {DateTime.Now:HH:mm:ss}";
    }

    private void btnOpenSecondWindow_Click(object sender, RoutedEventArgs e)
    {
      try
      {
        SecondWindow secondWindow = new SecondWindow();
        secondWindow.Show();
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Ошибка при открытии второго окна: {ex.Message}", "Ошибка",
            MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    protected override void OnClosed(EventArgs e)
    {
      timer?.Stop();
      base.OnClosed(e);
    }
  }
}

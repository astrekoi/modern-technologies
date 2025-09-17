using System;
using System.Windows;

namespace prac_7
{
  public partial class SecondWindow : Window
  {
    public SecondWindow()
    {
      InitializeComponent();

      // Настройка дополнительных обработчиков
      SetupEventHandlers();
    }

    private void SetupEventHandlers()
    {
      btnTemplated.Click += (sender, e) =>
      {
        MessageBox.Show(
                  "Эта кнопка использует шаблон из словаря ресурсов MyDictionary.xaml!" +
                  "Наведите на неё мышь, чтобы увидеть анимацию.",
                  "Демонстрация шаблона",
                  MessageBoxButton.OK,
                  MessageBoxImage.Information);
      };

      // Демонстрация работы с ресурсами программно
      this.Loaded += (sender, e) =>
      {
        try
        {
          // Получаем ресурс градиентной кисти из словаря
          var gradientBrush = this.FindResource("gradientStyle");
          if (gradientBrush != null)
          {
            Console.WriteLine("Ресурс gradientStyle успешно найден и применен");
          }
        }
        catch (Exception ex)
        {
          MessageBox.Show($"Ошибка при работе с ресурсами: {ex.Message}");
        }
      };

      // Дополнительная демонстрация - изменение содержимого текстового поля
      txtSecondWindow.GotFocus += (sender, e) =>
      {
        txtSecondWindow.Text = "Фокус установлен! Стиль изменился согласно настройкам словаря.";
      };

      txtSecondWindow.LostFocus += (sender, e) =>
      {
        txtSecondWindow.Text = "Фокус потерян. Стиль возвращен к исходному.";
      };
    }

    private void btnClose_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
      MessageBoxResult result = MessageBox.Show(
          "Вы действительно хотите закрыть второе окно?",
          "Подтверждение",
          MessageBoxButton.YesNo,
          MessageBoxImage.Question);

      if (result == MessageBoxResult.No)
      {
        e.Cancel = true; // Отменяем закрытие
      }

      base.OnClosing(e);
    }
  }
}

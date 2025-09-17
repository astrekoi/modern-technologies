using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WpfLayoutDemo
{
  public partial class MainWindow : Window
  {
    string nameFile = "username.txt";
    private bool isDataDirty = false;
    private string storedName = string.Empty;

    public MainWindow()
    {
      InitializeComponent();
      InitializeControls(nameFile);
    }

    private void InitializeControls()
    {
      stb3.Content = new TextBlock { Text = DateTime.Now.ToString("HH:mm:ss") };
      txtBlock.Text = "Добро пожаловать в демонстрацию макетов WPF с маршрутизированными событиями!\n" +
                     "Используйте элементы управления для взаимодействия.";
      setText.Text = "Введите ваше имя...";
    }

    private void SetBut()
    {
      System.IO.StreamWriter sw = new System.IO.StreamWriter(nameFile);
      sw.WriteLine(setText.Text);
      sw.Close();
      retBut.IsEnabled = true;
      isDataDirty = false;

      storedName = setText.Text.Trim();
      lbl.Content = $"Привет, {storedName}!";
      txtBlock.Text = $"Имя '{storedName}' успешно сохранено в файл {nameFile}!\n" +
                     "Теперь вы можете нажать 'Ret Name' для загрузки из файла.";
      UpdateStatusBar("Имя сохранено в файл");
      setText.Clear();
    }

    private void RetBut()
    {
      System.IO.StreamReader sr = new System.IO.StreamReader(nameFile);
      string loadedName = sr.ReadToEnd().Trim();
      sr.Close();

      retLabel.Content = $"Загружено из файла: {loadedName}";
      txtBlock.Text = $"Имя '{loadedName}' загружено из файла {nameFile}\n" +
                     $"Время загрузки: {DateTime.Now:HH:mm:ss}";
      UpdateStatusBar("Имя загружено из файла");
    }

    private void Grid_Click(object sender, RoutedEventArgs e)
    {
      FrameworkElement feSource = e.Source as FrameworkElement;
      try
      {
        switch (feSource.Name)
        {
          case "setBut":
            if (!string.IsNullOrWhiteSpace(setText.Text) && setText.Text != "Введите ваше имя...")
            {
              SetBut();
            }
            else
            {
              MessageBox.Show("Пожалуйста, введите корректное имя!",
                            "Ошибка ввода",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
            }
            break;
          case "retBut":
            if (File.Exists(nameFile))
            {
              RetBut();
            }
            else
            {
              MessageBox.Show($"Файл {nameFile} не найден. Сначала сохраните имя!",
                            "Файл не найден",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
            }
            break;
        }
        e.Handled = true;
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Произошла ошибка: {ex.Message}",
                      "Системная ошибка",
                      MessageBoxButton.OK,
                      MessageBoxImage.Error);
      }
    }

    private void setText_TextChanged(object sender, TextChangedEventArgs e)
    {
      try
      {
        var textBox = sender as TextBox;
        if (textBox != null)
        {
          int charCount = textBox.Text.Length;
          stb3.Content = new TextBlock { Text = $"Символов: {charCount}" };
          isDataDirty = true;

          if (charCount > 0 && textBox.Text != "Введите ваше имя...")
          {
            txtBlock.Text = $"Вы вводите: '{textBox.Text}'\n" +
                           $"Количество символов: {charCount}\n" +
                           "Нажмите 'Set Name' для сохранения в файл.";
          }
          else if (charCount == 0)
          {
            txtBlock.Text = "Текстовое поле очищено. Введите новое имя.";
            isDataDirty = false;
          }
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Ошибка в setText_TextChanged: {ex.Message}");
      }
    }

    private void New_Win_Click_1(object sender, RoutedEventArgs e)
    {
      try
      {
        var newWindow = new Window
        {
          Title = "Новое окно",
          Width = 400,
          Height = 300,
          WindowStartupLocation = WindowStartupLocation.CenterScreen,
          Owner = this
        };

        var stackPanel = new StackPanel
        {
          Margin = new Thickness(20)
        };

        var titleLabel = new Label
        {
          Content = "Дочернее окно",
          FontSize = 16,
          FontWeight = FontWeights.Bold,
          HorizontalAlignment = HorizontalAlignment.Center
        };

        var infoTextBlock = new TextBlock
        {
          Text = $"Это новое окно было создано из главного окна.\n" +
                   $"Время создания: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n" +
                   $"Сохраненное имя: {(string.IsNullOrEmpty(storedName) ? "не установлено" : storedName)}\n" +
                   $"Файл данных: {nameFile}\n" +
                   $"Файл существует: {(File.Exists(nameFile) ? "Да" : "Нет")}",
          TextWrapping = TextWrapping.Wrap,
          Margin = new Thickness(0, 10, 0, 20)
        };

        var closeButton = new Button
        {
          Content = "Закрыть окно",
          Width = 120,
          Height = 30,
          HorizontalAlignment = HorizontalAlignment.Center
        };

        closeButton.Click += (closeSender, closeArgs) =>
        {
          newWindow.Close();
        };

        stackPanel.Children.Add(titleLabel);
        stackPanel.Children.Add(infoTextBlock);
        stackPanel.Children.Add(closeButton);
        newWindow.Content = stackPanel;
        newWindow.Show();

        txtBlock.Text = $"Создано новое дочернее окно в {DateTime.Now:HH:mm:ss}\n" +
                       "Окно отображается поверх главного окна с информацией о файле.";
        UpdateStatusBar("Окно создано");
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Ошибка при создании нового окна: {ex.Message}",
                      "Ошибка создания окна",
                      MessageBoxButton.OK,
                      MessageBoxImage.Error);
      }
    }

    private void MenuItem_Click_1(object sender, RoutedEventArgs e)
    {
      try
      {
        var result = MessageBox.Show("Вы действительно хотите выйти из приложения?",
                                   "Подтверждение выхода",
                                   MessageBoxButton.YesNo,
                                   MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
          UpdateStatusBar("Закрытие приложения...");
          Application.Current.Shutdown();
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Критическая ошибка при закрытии: {ex.Message}\n" +
                       "Приложение будет закрыто принудительно.",
                       "Критическая ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Error);
        Environment.Exit(1);
      }
    }

    private void UpdateStatusBar(string status)
    {
      try
      {
        var statusTextBlock = stb1.Content as TextBlock;
        if (statusTextBlock != null)
        {
          statusTextBlock.Text = status;
        }

        var timeTextBlock = stb3.Content as TextBlock;
        if (timeTextBlock != null)
        {
          timeTextBlock.Text = DateTime.Now.ToString("HH:mm:ss");
        }
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Ошибка обновления статусной панели: {ex.Message}");
      }
    }

    protected override void OnClosed(EventArgs e)
    {
      try
      {
        base.OnClosed(e);
        storedName = null;
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"Ошибка при закрытии окна: {ex.Message}");
      }
    }
  }
}

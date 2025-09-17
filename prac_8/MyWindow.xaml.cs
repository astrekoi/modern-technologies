using System;
using System.Windows;
using System.Windows.Controls;

namespace PracticalWork6
{
  public partial class MyWindow : Window
  {
    private Student selectedStudent;

    public MyWindow()
    {
      InitializeComponent();
      InitializeAnimationDemonstration();
    }

    private void InitializeAnimationDemonstration()
    {
      System.Diagnostics.Debug.WriteLine("MyWindow инициализировано - готово к демонстрации привязки данных");
      DateTime now = DateTime.Now;
      this.Title += $" - Запущено {now:HH:mm:ss}";
    }

    private void SimpleListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (simpleListBox.SelectedItem is Student student)
      {
        selectedStudent = student;
        simpleSelectedInfo.Text = $"Студент: {student.StudentName}\n" +
                                 $"Регистрация: {(student.IsEnrolled ? "Да" : "Нет")}\n" +
                                 $"Полные данные: {student.FullStudentData}";
      }
      else
      {
        selectedStudent = null;
        simpleSelectedInfo.Text = "Выберите элемент";
      }
    }

    private void DetailedListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (detailedListBox.SelectedItem is Student student)
      {
        selectedStudent = student;
        detailedSelectedInfo.Text = $"Подробная информация:\n\n" +
                                  $"Имя студента: {student.StudentName}\n" +
                                  $"Статус регистрации: {(student.IsEnrolled ? "✓ Зарегистрирован" : "✗ Не зарегистрирован")}\n" +
                                  $"Объект ToString(): {student.ToString()}\n" +
                                  $"Свойство FullStudentData: {student.FullStudentData}\n" +
                                  $"Тип объекта: {student.GetType().Name}";
      }
      else
      {
        selectedStudent = null;
        detailedSelectedInfo.Text = "Информация о выбранном студенте";
      }
    }

    private void TransferToMainWindow_Click(object sender, RoutedEventArgs e)
    {
      if (selectedStudent != null)
      {
        string comment = commentInput.Text?.Trim();
        if (string.IsNullOrEmpty(comment) || comment == "Введите комментарий")
        {
          comment = "Без комментария";
        }

        foreach (Window window in Application.Current.Windows)
        {
          if (window is MainWindow mainWindow)
          {
            try
            {
              var listBox = mainWindow.FindName("listBox1") as ListBox;
              var selectedText = mainWindow.FindName("selectedStudentText") as System.Windows.Controls.TextBlock;
              var commentsHistory = mainWindow.FindName("commentsHistory") as System.Windows.Controls.TextBlock;

              if (listBox != null)
              {
                listBox.SelectedItem = selectedStudent;

                if (selectedText != null)
                {
                  selectedText.Text = $"Данные переданы из второго окна:\n" +
                                    $"Студент: {selectedStudent.StudentName}\n" +
                                    $"Статус: {(selectedStudent.IsEnrolled ? "Зарегистрирован" : "Не зарегистрирован")}\n" +
                                    $"Комментарий: {comment}";
                }

                if (commentsHistory != null)
                {
                  string timestamp = DateTime.Now.ToString("HH:mm:ss");
                  string newEntry = $"[{timestamp}] Из второго окна - {selectedStudent.StudentName}: {comment}\n";

                  if (commentsHistory.Text == "История комментариев будет отображаться здесь")
                  {
                    commentsHistory.Text = newEntry;
                  }
                  else
                  {
                    commentsHistory.Text += newEntry;
                  }
                }

                MessageBox.Show($"Данные успешно переданы в главное окно!\n\n" +
                              $"Студент: {selectedStudent.StudentName}\n" +
                              $"Комментарий: {comment}",
                              "Передача данных",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                commentInput.Text = "Введите комментарий";
                break;
              }
            }
            catch (Exception ex)
            {
              MessageBox.Show($"Ошибка при передаче данных: {ex.Message}",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
            }
            break;
          }
        }
      }
      else
      {
        MessageBox.Show("Пожалуйста, выберите студента из одного из списков",
                       "Ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Warning);
      }
    }

    private void ReturnToMainWindow_Click(object sender, RoutedEventArgs e)
    {
      try
      {
        this.Close();
      }
      catch (System.Exception ex)
      {
        MessageBox.Show($"Ошибка при возврате к главному окну: {ex.Message}",
                       "Ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Error);
      }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
      ShowWelcomeMessage();
    }

    private void ShowWelcomeMessage()
    {
      MessageBox.Show("Добро пожаловать в расширенную демонстрацию!\n\n" +
                     "Функциональность:\n" +
                     "• Привязка данных (Data Binding)\n" +
                     "• Шаблоны данных (DataTemplate)\n" +
                     "• Преобразователи значений (Value Converter)\n" +
                     "• Анимационные эффекты\n" +
                     "• Передача данных между окнами\n\n" +
                     "Выберите студента и протестируйте функции!",
                     "Практическое занятие 8",
                     MessageBoxButton.OK,
                     MessageBoxImage.Information);
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
      System.Diagnostics.Debug.WriteLine("MyWindow закрывается");
      base.OnClosing(e);
    }
  }
}

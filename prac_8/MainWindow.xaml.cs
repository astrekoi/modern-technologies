using System;
using System.Windows;
using System.Windows.Controls;

namespace PracticalWork6
{
  public partial class MainWindow : Window
  {
    private string commentsHistoryText = "";

    public MainWindow()
    {
      InitializeComponent();
      setText.Focus();
      InitializeEventHandlers();
    }

    private void InitializeEventHandlers()
    {
      setText.GotFocus += (sender, e) =>
      {
        System.Diagnostics.Debug.WriteLine("TextBox получил фокус - IsFocused = True");
      };

      setText.LostFocus += (sender, e) =>
      {
        System.Diagnostics.Debug.WriteLine("TextBox потерял фокус - IsFocused = False");
      };

      setText.MouseEnter += (sender, e) =>
      {
        System.Diagnostics.Debug.WriteLine("Мышь вошла в область TextBox - IsMouseOver = True");
      };

      setText.MouseLeave += (sender, e) =>
      {
        System.Diagnostics.Debug.WriteLine("Мышь покинула область TextBox - IsMouseOver = False");
      };
    }

    private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (listBox1.SelectedItem is Student selectedStudent)
      {
        selectedStudentText.Text = $"Имя: {selectedStudent.StudentName}\n" +
                                 $"Статус: {(selectedStudent.IsEnrolled ? "Зарегистрирован" : "Не зарегистрирован")}\n" +
                                 $"Полные данные: {selectedStudent.FullStudentData}";
      }
      else
      {
        selectedStudentText.Text = "Выберите студента из списка";
      }
    }

    private void AddComment_Click(object sender, RoutedEventArgs e)
    {
      if (listBox1.SelectedItem is Student selectedStudent && !string.IsNullOrWhiteSpace(commentTextBox.Text))
      {
        string comment = commentTextBox.Text.Trim();
        string timestamp = DateTime.Now.ToString("HH:mm:ss");

        string newComment = $"[{timestamp}] {selectedStudent.StudentName}: {comment}\n";
        commentsHistoryText += newComment;

        commentsHistory.Text = string.IsNullOrEmpty(commentsHistoryText)
            ? "История комментариев будет отображаться здесь"
            : commentsHistoryText;

        commentTextBox.Text = "Введите комментарий";

        MessageBox.Show($"Комментарий добавлен для студента: {selectedStudent.StudentName}",
                       "Успешно",
                       MessageBoxButton.OK,
                       MessageBoxImage.Information);
      }
      else if (listBox1.SelectedItem == null)
      {
        MessageBox.Show("Пожалуйста, выберите студента из списка",
                       "Ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Warning);
      }
      else
      {
        MessageBox.Show("Пожалуйста, введите комментарий",
                       "Ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Warning);
      }
    }

    private void OpenMyWindow_Click(object sender, RoutedEventArgs e)
    {
      try
      {
        MyWindow secondWindow = new MyWindow();
        secondWindow.Show();
      }
      catch (System.Exception ex)
      {
        MessageBox.Show($"Ошибка при открытии окна: {ex.Message}",
                       "Ошибка",
                       MessageBoxButton.OK,
                       MessageBoxImage.Error);
      }
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
      var result = MessageBox.Show("Вы действительно хотите закрыть приложение?",
                                  "Подтверждение закрытия",
                                  MessageBoxButton.YesNo,
                                  MessageBoxImage.Question);
      if (result == MessageBoxResult.No)
      {
        e.Cancel = true;
        return;
      }

      base.OnClosing(e);
    }
  }
}

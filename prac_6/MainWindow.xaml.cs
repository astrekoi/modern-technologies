using System.Windows;

namespace PracticalWork6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// Главное окно демонстрирующее Упражнение 1: Использование триггеров
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Установка начального фокуса на первое текстовое поле
            setText.Focus();
            
            // Дополнительная инициализация если необходимо
            InitializeEventHandlers();
        }
        
        /// <summary>
        /// Инициализация дополнительных обработчиков событий
        /// </summary>
        private void InitializeEventHandlers()
        {
            // Можно добавить дополнительные обработчики событий
            // для демонстрации работы триггеров
            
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
        
        /// <summary>
        /// Обработчик события нажатия кнопки для перехода к упражнению 2
        /// </summary>
        /// <param name="sender">Кнопка-отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void OpenMyWindow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Создание и отображение второго окна с упражнением 2
                MyWindow secondWindow = new MyWindow();
                secondWindow.Show();
                
                // Опционально: можно скрыть текущее окно
                // this.Hide();
            }
            catch (System.Exception ex)
            {
                // Обработка возможных ошибок при открытии окна
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}", 
                              "Ошибка", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }
        
        /// <summary>
        /// Обработчик события закрытия окна
        /// </summary>
        /// <param name="e">Аргументы события отмены</param>
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Можно добавить логику подтверждения закрытия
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
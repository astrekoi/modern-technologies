using System.Windows;

namespace PracticalWork6
{
    /// <summary>
    /// Логика взаимодействия для MyWindow.xaml
    /// Второе окно демонстрирующее Упражнение 2: Применение анимационных эффектов
    /// </summary>
    public partial class MyWindow : Window
    {
        public MyWindow()
        {
            InitializeComponent();
            
            // Дополнительная инициализация
            InitializeAnimationDemonstration();
        }
        
        /// <summary>
        /// Инициализация демонстрации анимации
        /// </summary>
        private void InitializeAnimationDemonstration()
        {
            // Можно добавить дополнительную логику для демонстрации анимаций
            // Например, логирование событий анимации
            
            System.Diagnostics.Debug.WriteLine("MyWindow инициализировано - готово к демонстрации анимаций");
            
            // Установка заголовка окна с текущим временем
            DateTime now = DateTime.Now;
            this.Title += $" - Запущено {now:HH:mm:ss}";
        }
        
        /// <summary>
        /// Обработчик события для возврата к главному окну
        /// </summary>
        /// <param name="sender">Кнопка-отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void ReturnToMainWindow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Закрытие текущего окна для возврата к главному
                this.Close();
                
                // Альтернативно: можно создать новое главное окно если оно было закрыто
                // MainWindow mainWindow = new MainWindow();
                // mainWindow.Show();
            }
            catch (System.Exception ex)
            {
                // Обработка возможных ошибок
                MessageBox.Show($"Ошибка при возврате к главному окну: {ex.Message}", 
                              "Ошибка", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }
        
        /// <summary>
        /// Обработчик события загрузки окна
        /// </summary>
        /// <param name="sender">Окно-отправитель события</param>
        /// <param name="e">Аргументы события</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Дополнительная логика после полной загрузки окна
            ShowWelcomeMessage();
        }
        
        /// <summary>
        /// Показать приветственное сообщение
        /// </summary>
        private void ShowWelcomeMessage()
        {
            MessageBox.Show("Добро пожаловать в Упражнение 2!\n\n" +
                          "Наведите мышь на кнопки чтобы увидеть различные виды анимации:\n" +
                          "• Property Trigger - автоматическое обращение\n" +
                          "• Event Trigger - ручное управление\n" +
                          "• Complex Animation - множественные эффекты",
                          "Инструкции по использованию",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }
        
        /// <summary>
        /// Обработчик события закрытия окна
        /// </summary>
        /// <param name="e">Аргументы события отмены</param>
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Логирование закрытия окна
            System.Diagnostics.Debug.WriteLine("MyWindow закрывается");
            
            base.OnClosing(e);
        }
    }
}
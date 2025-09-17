using System.Windows;

namespace WpfNav
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainFrame.Navigate(new Page1());
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (mainFrame.CanGoBack)
                mainFrame.GoBack();
        }

        private void btnForward_Click(object sender, RoutedEventArgs e)
        {
            if (mainFrame.CanGoForward)
                mainFrame.GoForward();
        }

        private void btnPage1_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.Navigate(new Page1());
        }

        private void btnPage2_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.Navigate(new Page2());
        }
    }
}
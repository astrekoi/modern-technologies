using System.Windows;

namespace lab_2
{
  public partial class App : Application
  {
    public App()
    {
      var mw = new MainWindow
      {
        DataContext = new MainViewModel()
      };

      mw.Show();
    }
  }
}

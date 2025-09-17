using System;
using System.Windows;
using System.Windows.Input;

namespace lab_2
{
  public class MainViewModel
  {
    public PeopleModel People { get; set; }
    public ICommand ClickCommand { get; set; }

    public MainViewModel()
    {
      People = new PeopleModel
      {
        FirstName = "First name",
        LastName = "Last name"
      };

      ClickCommand = new Command(param => ClickMethod());
    }

    private void ClickMethod()
    {
      MessageBox.Show($"Person - {People.FirstName} {People.LastName}");
    }
  }
}

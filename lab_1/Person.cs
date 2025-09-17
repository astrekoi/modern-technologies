using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1
{
  /// <summary>
  /// Класс представляющий человека с данными о расходах
  /// </summary>
  public class Person
  {
    /// <summary>
    /// Имя человека
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Отдел/департамент
    /// </summary>
    public string Department { get; set; }

    /// <summary>
    /// Коллекция расходов
    /// </summary>
    public ObservableCollection<Expense> Expenses { get; set; }

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public Person()
    {
      Expenses = new ObservableCollection<Expense>();
    }
  }
}

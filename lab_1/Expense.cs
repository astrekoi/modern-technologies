using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1
{
  /// <summary>
  /// Класс представляющий расход/трату
  /// </summary>
  public class Expense
  {
    /// <summary>
    /// Тип расхода (обед, транспорт и т.д.)
    /// </summary>
    public string ExpenseType { get; set; }

    /// <summary>
    /// Сумма расхода
    /// </summary>
    public double ExpenseAmount { get; set; }

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public Expense()
    {
    }

    /// <summary>
    /// Конструктор с параметрами
    /// </summary>
    /// <param name="expenseType">Тип расхода</param>
    /// <param name="expenseAmount">Сумма расхода</param>
    public Expense(string expenseType, double expenseAmount)
    {
      ExpenseType = expenseType;
      ExpenseAmount = expenseAmount;
    }
  }
}

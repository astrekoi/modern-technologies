using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Перечисление типов банковских счетов для демонстрации работы с enum
  /// </summary>
  public enum AccountType
  {
    Checking,   // Расчетный счет
    Deposit     // Депозитный счет
  }

  /// <summary>
  /// Структура банковского счета для демонстрации работы со структурами
  /// </summary>
  public struct BankAccount
  {
    public long accNo;              // Номер счета
    public decimal accBal;          // Баланс счета
    public AccountType accType;     // Тип счета

    /// <summary>
    /// Переопределение ToString для красивого отображения информации о счете
    /// </summary>
    /// <returns>Строковое представление банковского счета</returns>
    public override readonly string ToString()
    {
      return $"Номер счета: {accNo}, Баланс: {accBal:C}, Тип: {(accType == AccountType.Checking ? "Расчетный" : "Депозитный")}";
    }
  }

  /// <summary>
  /// Класс для демонстрации различных возможностей языка C#
  /// </summary>
  public class StudyCsharp
  {
    /// <summary>
    /// Демонстрация работы с перечислениями (enum)
    /// </summary>
    /// <returns>Строка с информацией о типах банковских счетов</returns>
    public static string ExeEnum()
    {
      AccountType goldAccount = AccountType.Checking;
      AccountType platinumAccount = AccountType.Deposit;

      string res1 = string.Format("Золотой аккаунт - тип банковского счета: {0} ({1})",
          goldAccount, (int)goldAccount);
      string res2 = string.Format("Платиновый аккаунт - тип банковского счета: {0} ({1})",
          platinumAccount, (int)platinumAccount);

      return $"{res1}<br>{res2}";
    }

    /// <summary>
    /// Демонстрация работы со структурами (struct)
    /// </summary>
    /// <returns>Строка с информацией о банковском счете</returns>
    public static string ExeStruct()
    {
      BankAccount goldBankAccount = new BankAccount
      {
        accType = AccountType.Checking,
        accBal = 3200.00m,
        accNo = 123456789
      };

      BankAccount platinumBankAccount = new BankAccount
      {
        accType = AccountType.Deposit,
        accBal = 15000.50m,
        accNo = 987654321
      };

      return $"<div style='margin: 10px;'>" +
             $"<h4>Информация о банковских счетах:</h4>" +
             $"<p><strong>Золотой аккаунт:</strong> {goldBankAccount}</p>" +
             $"<p><strong>Платиновый аккаунт:</strong> {platinumBankAccount}</p>" +
             $"</div>";
    }

    /// <summary>
    /// Демонстрация условных конструкций if-else
    /// </summary>
    /// <param name="age">Возраст в годах</param>
    /// <returns>Статус разработчика в зависимости от опыта</returns>
    public static string SetStatus(int age)
    {
      string status;

      if (age <= 2)
        status = "junior developer";
      else if (age > 2 && age <= 7)
        status = "middle developer";
      else if (age > 7 && age <= 15)
        status = "senior developer";
      else if (age > 15)
        status = "sensei developer";
      else
        status = "неопределенный уровень";

      return status;
    }

    /// <summary>
    /// Демонстрация конструкции switch-case
    /// </summary>
    /// <param name="status">Статус разработчика</param>
    /// <returns>Описание уровня разработчика</returns>
    public static string ExeSwitch(string status)
    {
      return status switch
      {
        "junior developer" => "Начинающий разработчик - изучает основы",
        "middle developer" => "Опытный разработчик - самостоятельно решает задачи",
        "senior developer" => "Старший разработчик - ментор для других",
        "sensei developer" => "Мастер разработки - архитектор решений",
        _ => "Неизвестный статус разработчика"
      };
    }

    /// <summary>
    /// Демонстрация циклов do-while с вычислением функции
    /// </summary>
    /// <param name="x1">Начальное значение X</param>
    /// <param name="x2">Конечное значение X</param>
    /// <returns>HTML таблица с результатами вычислений</returns>
    public static string GetFunction(double x1, double x2)
    {
      StringBuilder str = new StringBuilder();
      str.Append("<table border='1' style='border-collapse: collapse; margin: 10px;'>");
      str.Append("<tr><th>X</th><th>Y = x³ + x</th></tr>");

      double x = x1;
      do
      {
        double y = Math.Pow(x, 3) + x;
        str.AppendFormat("<tr><td>{0:F2}</td><td>{1:F2}</td></tr>", x, y);
        x += 0.5;
      }
      while (x <= x2);

      str.Append("</table>");
      return str.ToString();
    }

    /// <summary>
    /// Демонстрация методов с параметром out и обработки исключений
    /// Вычисление факториала с защитой от переполнения
    /// </summary>
    /// <param name="n">Число для вычисления факториала</param>
    /// <param name="answer">Результат вычисления факториала</param>
    /// <returns>True если вычисление успешно, False в случае переполнения</returns>
    public static bool Factorial(int n, out long answer)
    {
      answer = 1;
      bool success = true;

      try
      {
        checked  // Включаем проверку переполнения
        {
          for (int k = 2; k <= n; k++)
          {
            answer *= k;
          }
        }
      }
      catch (OverflowException)
      {
        answer = 0;
        success = false;
      }

      return success;
    }

    /// <summary>
    /// Демонстрация работы с коллекциями и сортировкой окружностей
    /// </summary>
    /// <returns>HTML представление отсортированных окружностей</returns>
    public static string ExeCircleCollection()
    {
      List<Circle> circles = new List<Circle>
            {
                new Circle(12),
                new Circle(5),
                new Circle(15),
                new Circle(6),
                new Circle(7)
            };

      // Сортируем по площади
      circles.Sort();

      StringBuilder str = new StringBuilder();
      str.Append("<div style='margin: 10px;'>");
      str.Append("<h4>Коллекция окружностей (отсортировано по площади):</h4>");
      str.Append("<ol>");

      foreach (Circle circle in circles)
      {
        str.AppendFormat("<li>{0}</li>", circle.ToString());
      }

      str.Append("</ol>");
      str.Append("</div>");

      return str.ToString();
    }

    /// <summary>
    /// Демонстрация работы с коллекциями треугольников и сортировкой по периметру
    /// </summary>
    /// <returns>HTML представление отсортированных треугольников</returns>
    public static string ExeTriangleCollection()
    {
      List<Triangle> triangles = new List<Triangle>
            {
                new Triangle(3, 4, 5),      // Прямоугольный треугольник
                new Triangle(5, 5, 5),      // Равносторонний треугольник
                new Triangle(3, 4, 6),      // Разносторонний треугольник
                new Triangle(4, 4, 6),      // Равнобедренный треугольник
                new Triangle(6, 8, 10)      // Большой прямоугольный треугольник
            };

      // Сортируем по периметру
      triangles.Sort();

      StringBuilder str = new StringBuilder();
      str.Append("<div style='margin: 10px;'>");
      str.Append("<h4>Коллекция треугольников (отсортировано по периметру):</h4>");
      str.Append("<ol>");

      foreach (Triangle triangle in triangles)
      {
        str.AppendFormat("<li>{0}</li>", triangle.ToString());
      }

      str.Append("</ol>");
      str.Append("</div>");

      return str.ToString();
    }

    /// <summary>
    /// Демонстрация полиморфизма с различными геометрическими фигурами
    /// </summary>
    /// <returns>HTML представление различных фигур</returns>
    public static string ExePolymorphism()
    {
      List<Shape> shapes = new List<Shape>
            {
                new Triangle(1, 2, 2.5),
                new Circle(5),
                new Triangle(5, 6, 8),
                new Circle(3.5),
                new Triangle(7, 7, 7)
            };

      StringBuilder str = new StringBuilder();
      str.Append("<div style='margin: 10px;'>");
      str.Append("<h4>Демонстрация полиморфизма с геометрическими фигурами:</h4>");
      str.Append("<ul>");

      foreach (Shape shape in shapes)
      {
        str.AppendFormat("<li><strong>{0}</strong> - Площадь: {1:F2}</li>",
            shape.Name, shape.GetArea());
      }

      str.Append("</ul>");
      str.Append("</div>");

      return str.ToString();
    }

    /// <summary>
    /// Комплексная демонстрация всех возможностей C#
    /// </summary>
    /// <returns>HTML с перечнем возможностей</returns>
    public static string GetAllFeatures()
    {
      StringBuilder sb = new StringBuilder();
      sb.Append("<div style='margin:20px;'>");
      sb.Append("<h4>Все возможности C#:</h4>");
      sb.Append("<ul>");
      sb.Append("<li>Перечисления (enum)</li>");
      sb.Append("<li>Структуры (struct)</li>");
      sb.Append("<li>Классы и наследование</li>");
      sb.Append("<li>Полиморфизм</li>");
      sb.Append("<li>Коллекции и сортировка</li>");
      sb.Append("<li>Условные конструкции и циклы</li>");
      sb.Append("<li>Методы с out-параметрами и обработка исключений</li>");
      sb.Append("</ul>");
      sb.Append("</div>");
      return sb.ToString();
    }
  }
}

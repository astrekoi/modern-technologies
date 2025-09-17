using System;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Класс модели для бизнес-логики приложения
  /// </summary>
  public class ModelClass
  {
    /// <summary>
    /// Генерирует приветствие в зависимости от времени дня
    /// </summary>
    /// <returns>Строка приветствия</returns>
    public static string ModelHello()
    {
      int hour = DateTime.Now.Hour;
      string greeting = hour < 12 ? "Доброе утро" : "Добрый день";
      return greeting;
    }

    /// <summary>
    /// Генерирует расширенное приветствие с текущим временем
    /// </summary>
    /// <returns>Расширенное приветствие</returns>
    public static string ExtendedHello()
    {
      int hour = DateTime.Now.Hour;
      string timeOfDay = hour switch
      {
        >= 5 and < 12 => "утра",
        >= 12 and < 17 => "дня",
        >= 17 and < 22 => "вечера",
        _ => "ночи"
      };

      string greeting = hour switch
      {
        >= 5 and < 12 => "Доброе утро",
        >= 12 and < 17 => "Добрый день",
        >= 17 and < 22 => "Добрый вечер",
        _ => "Доброй ночи"
      };

      return $"{greeting}! Сейчас {DateTime.Now:HH:mm} {timeOfDay}, {DateTime.Now:dddd, dd MMMM yyyy} года.";
    }
  }
}

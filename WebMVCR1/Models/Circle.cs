using System;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Класс представляющий окружность, наследуется от Shape и реализует IComparable
  /// </summary>
  public class Circle : Shape, IComparable<Circle>
  {
    /// <summary>
    /// Конструктор создания окружности с заданным радиусом
    /// </summary>
    /// <param name="radius">Радиус окружности</param>
    /// <exception cref="ArgumentException">Выбрасывается при отрицательном радиусе</exception>
    public Circle(double radius)
    {
      if (radius < 0)
        throw new ArgumentException("Радиус не может быть отрицательным", nameof(radius));
      St = radius;
    }

    /// <summary>
    /// Наименование фигуры с указанием радиуса
    /// </summary>
    public override string Name => $"Окружность с радиусом {St:F2}";

    /// <summary>
    /// Площадь окружности по формуле πr²
    /// </summary>
    public override double GetArea() => Math.PI * St * St;

    /// <summary>
    /// Длина окружности по формуле 2πr
    /// </summary>
    public double Circumference => 2 * Math.PI * St;

    /// <summary>
    /// Сравнение окружностей по площади для сортировки
    /// </summary>
    /// <param name="other">Другая окружность для сравнения</param>
    /// <returns>-1, 0 или 1 в зависимости от результата сравнения</returns>
    public int CompareTo(Circle? other)
    {
      // Согласно .NET Guidelines, любой объект больше null
      if (other is null) return 1;

      // Сравниваем по площади с учетом погрешности вычислений с плавающей точкой
      const double epsilon = 1e-10;
      double diff = this.GetArea() - other.GetArea();

      if (Math.Abs(diff) < epsilon) return 0;
      return diff > 0 ? 1 : -1;
    }

    /// <summary>
    /// Переопределение ToString для красивого отображения
    /// </summary>
    /// <returns>Строковое представление окружности</returns>
    public override string ToString() =>
        $"Окружность: радиус={St:F2}, площадь={GetArea():F2}, длина={Circumference:F2}";
  }
}

using System;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Класс представляющий треугольник, наследуется от Shape и реализует IComparable
  /// </summary>
  public class Triangle : Shape, IComparable<Triangle>
  {
    /// <summary>
    /// Сторона B треугольника
    /// </summary>
    public double Stb { get; set; }

    /// <summary>
    /// Сторона C треугольника
    /// </summary>
    public double Stc { get; set; }

    /// <summary>
    /// Конструктор создания треугольника с тремя сторонами
    /// </summary>
    /// <param name="a">Сторона A</param>
    /// <param name="b">Сторона B</param>
    /// <param name="c">Сторона C</param>
    /// <exception cref="ArgumentException">Выбрасывается если треугольник невозможно построить</exception>
    public Triangle(double a, double b, double c)
    {
      if (a <= 0 || b <= 0 || c <= 0)
        throw new ArgumentException("Все стороны треугольника должны быть положительными");

      // Проверяем неравенство треугольника
      if (a + b <= c || a + c <= b || b + c <= a)
        throw new ArgumentException("Стороны не образуют треугольник (нарушено неравенство треугольника)");

      St = a;  // St = сторона A (унаследовано от Shape)
      Stb = b;
      Stc = c;
    }

    /// <summary>
    /// Наименование фигуры с указанием всех сторон
    /// </summary>
    public override string Name => $"Треугольник со сторонами {St:F2}, {Stb:F2} и {Stc:F2}";

    /// <summary>
    /// Периметр треугольника
    /// </summary>
    public double Perimeter => St + Stb + Stc;

    /// <summary>
    /// Площадь треугольника по формуле Герона
    /// </summary>
    public override double GetArea()
    {
      double p = Perimeter / 2; // Полупериметр
      return Math.Sqrt(p * (p - St) * (p - Stb) * (p - Stc));
    }

    /// <summary>
    /// Определяет тип треугольника по сторонам
    /// </summary>
    public string TriangleType
    {
      get
      {
        const double epsilon = 1e-10;
        if (Math.Abs(St - Stb) < epsilon && Math.Abs(Stb - Stc) < epsilon)
          return "Равносторонний";
        if (Math.Abs(St - Stb) < epsilon || Math.Abs(Stb - Stc) < epsilon || Math.Abs(St - Stc) < epsilon)
          return "Равнобедренный";
        return "Разносторонний";
      }
    }

    /// <summary>
    /// Сравнение треугольников по периметру
    /// </summary>
    /// <param name="other">Другой треугольник для сравнения</param>
    /// <returns>-1, 0 или 1 в зависимости от результата сравнения</returns>
    public int CompareTo(Triangle? other)
    {
      // Согласно .NET Guidelines, любой объект больше null
      if (other is null) return 1;

      // Сравниваем по периметру с учетом погрешности вычислений с плавающей точкой
      const double epsilon = 1e-10;
      double diff = this.Perimeter - other.Perimeter;

      if (Math.Abs(diff) < epsilon) return 0;
      return diff > 0 ? 1 : -1;
    }

    /// <summary>
    /// Переопределение ToString для красивого отображения
    /// </summary>
    /// <returns>Строковое представление треугольника</returns>
    public override string ToString() =>
        $"Треугольник: стороны({St:F2}, {Stb:F2}, {Stc:F2}), периметр={Perimeter:F2}, площадь={GetArea():F2}, тип={TriangleType}";
  }
}

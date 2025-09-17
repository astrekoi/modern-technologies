using System;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Базовый класс для геометрических фигур
  /// </summary>
  public abstract class Shape
  {
    /// <summary>
    /// Основной параметр фигуры (радиус для окружности, сторона для квадрата и т.д.)
    /// </summary>
    public double St { get; set; }

    /// <summary>
    /// Виртуальное свойство для названия фигуры (может быть переопределено в наследниках)
    /// </summary>
    public virtual string Name { get; set; } = "Неопределенная фигура";

    /// <summary>
    /// Абстрактный метод для расчета площади (должен быть реализован в наследниках)
    /// </summary>
    /// <returns>Площадь фигуры</returns>
    public abstract double GetArea();
  }
}

using System.ComponentModel.DataAnnotations;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Модель представляющая человека с основными свойствами
  /// </summary>
  public class Person
  {
    /// <summary>
    /// Уникальный идентификатор персоны
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Имя человека - обязательное поле
    /// </summary>
    [Required(ErrorMessage = "Имя обязательно для заполнения")]
    [Display(Name = "Имя")]
    [StringLength(50, ErrorMessage = "Имя не должно превышать 50 символов")]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия человека - обязательное поле
    /// </summary>
    [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
    [Display(Name = "Фамилия")]
    [StringLength(50, ErrorMessage = "Фамилия не должна превышать 50 символов")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Возраст человека (опциональное поле)
    /// </summary>
    [Display(Name = "Возраст")]
    [Range(1, 120, ErrorMessage = "Возраст должен быть в диапазоне от 1 до 120")]
    public int? Age { get; set; }

    /// <summary>
    /// Телефон человека (опциональное поле)
    /// </summary>
    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Неверный формат номера телефона")]
    public string? Phone { get; set; }

    /// <summary>
    /// Email человека (опциональное поле)
    /// </summary>
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Неверный формат email адреса")]
    public string? Email { get; set; }

    /// <summary>
    /// Полное имя человека (вычисляемое свойство)
    /// </summary>
    public string Name => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Возвращает строковое представление объекта
    /// </summary>
    /// <returns>Полное имя человека</returns>
    public override string ToString() => Name;
  }
}

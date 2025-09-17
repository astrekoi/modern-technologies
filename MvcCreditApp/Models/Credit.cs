using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MvcCreditApp.Models
{
  public class Credit
  {
    // ID кредита
    public virtual int CreditId { get; set; }

    // Название
    [Required(ErrorMessage = "Поле 'Название' обязательно для заполнения")]
    [DisplayName("Название кредита")]
    public virtual string Head { get; set; } = string.Empty;

    // Период, на который выдается кредит
    [Required(ErrorMessage = "Поле 'Период' обязательно для заполнения")]
    [DisplayName("Период кредитования (лет)")]
    [Range(1, 50, ErrorMessage = "Период должен быть от 1 до 50 лет")]
    public virtual int Period { get; set; }

    // Максимальная сумма кредита
    [Required(ErrorMessage = "Поле 'Сумма' обязательно для заполнения")]
    [DisplayName("Максимальная сумма")]
    [Range(1000, 100000000, ErrorMessage = "Сумма должна быть от 1000 до 100000000")]
    public virtual int Sum { get; set; }

    // Процентная ставка
    [Required(ErrorMessage = "Поле 'Процент' обязательно для заполнения")]
    [DisplayName("Процентная ставка (%)")]
    [Range(0.1, 50.0, ErrorMessage = "Процентная ставка должна быть от 0.1% до 50%")]
    public virtual int Procent { get; set; }
  }
}

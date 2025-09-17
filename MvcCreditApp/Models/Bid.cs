using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MvcCreditApp.Models
{
  public class Bid
  {
    // ID заявки
    public virtual int BidId { get; set; }

    // Имя заявителя
    [Required(ErrorMessage = "Поле 'Имя заявителя' обязательно для заполнения")]
    [DisplayName("Имя заявителя")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 100 символов")]
    public virtual string Name { get; set; } = string.Empty;

    // Название кредита
    [Required(ErrorMessage = "Поле 'Тип кредита' обязательно для заполнения")]
    [DisplayName("Тип кредита")]
    public virtual string CreditHead { get; set; } = string.Empty;

    // Дата подачи заявки
    [DisplayName("Дата подачи заявки")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = true)]
    public virtual DateTime bidDate { get; set; }
  }
}

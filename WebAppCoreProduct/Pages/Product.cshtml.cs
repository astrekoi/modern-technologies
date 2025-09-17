using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppCoreProduct.Models;

namespace WebAppCoreProduct.Pages
{
  public class ProductModel : PageModel
  {
    public Product Product { get; set; } = new Product();
    public string? MessageRezult { get; private set; }

    public void OnGet()
    {
      MessageRezult = "Введите данные товара для расчета скидки";
    }

    public void OnPost(string? name, decimal? price)
    {
      if (price == null || price <= 0 || string.IsNullOrEmpty(name))
      {
        MessageRezult = "❌ Переданы некорректные данные. Повторите ввод.";
        return;
      }

      var discountAmount = price * 0.18m;
      var finalPrice = price - discountAmount;

      Product.Price = price;
      Product.Name = name;

      MessageRezult = $"📊 Стандартная скидка для товара \"{name}\":\n" +
                    $"• Первоначальная цена: {price:C}\n" +
                    $"• Размер скидки (18%): {discountAmount:C}\n" +
                    $"• Итоговая цена: {finalPrice:C}";
    }

    public void OnPostPersonalDiscount(string? name, decimal? price, int? discount)
    {
      if (price == null || price <= 0 || string.IsNullOrEmpty(name) ||
          discount == null || discount < 0 || discount > 100)
      {
        MessageRezult = "❌ Переданы некорректные данные. Проверьте все поля.";
        return;
      }

      var discountDecimal = discount.Value / 100m;
      var discountAmount = price * discountDecimal;
      var finalPrice = price - discountAmount;

      Product.Price = price;
      Product.Name = name;

      MessageRezult = $"🎯 Персональная скидка для товара \"{name}\":\n" +
                    $"• Первоначальная цена: {price:C}\n" +
                    $"• Размер скидки ({discount}%): {discountAmount:C}\n" +
                    $"• Итоговая цена: {finalPrice:C}";
    }

    public void OnPostBulkDiscount(string? name, decimal? price, int? quantity)
    {
      if (price == null || price <= 0 || string.IsNullOrEmpty(name) ||
          quantity == null || quantity < 1)
      {
        MessageRezult = "❌ Переданы некорректные данные. Проверьте все поля.";
        return;
      }

      decimal discountPercent = quantity switch
      {
        >= 100 => 0.25m,
        >= 50 => 0.20m,
        >= 20 => 0.15m,
        >= 10 => 0.10m,
        _ => 0.05m
      };

      var totalPrice = price * quantity.Value;
      var discountAmount = totalPrice * discountPercent;
      var finalPrice = totalPrice - discountAmount;

      Product.Price = price;
      Product.Name = name;

      MessageRezult = $"📦 Оптовая скидка для товара \"{name}\":\n" +
                    $"• Цена за единицу: {price:C}\n" +
                    $"• Количество: {quantity} шт.\n" +
                    $"• Общая стоимость: {totalPrice:C}\n" +
                    $"• Размер скидки ({discountPercent * 100:F0}%): {discountAmount:C}\n" +
                    $"• Итоговая стоимость: {finalPrice:C}";
    }
  }
}

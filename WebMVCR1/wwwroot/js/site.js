// Базовая функциональность сайта
document.addEventListener('DOMContentLoaded', function () {
  console.log('WebMVCR1 загружен успешно!');

  // Добавляем интерактивность к кнопкам
  const buttons = document.querySelectorAll('.btn');
  buttons.forEach(button => {
    button.addEventListener('mouseenter', function () {
      this.style.transform = 'translateY(-2px)';
    });

    button.addEventListener('mouseleave', function () {
      this.style.transform = 'translateY(0)';
    });
  });
});

// Функция для валидации форм
function validateForm(formElement) {
  'use strict';

  if (formElement.checkValidity() === false) {
    formElement.classList.add('was-validated');
    return false;
  }

  return true;
}

// Глобальная функция для подтверждения удаления
function confirmDelete(message) {
  return confirm(message || 'Вы действительно хотите удалить этот элемент?');
}

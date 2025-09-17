using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;
using System;
using System.Text;
using WebMVCR1.Models;

namespace WebMVCR1.Controllers
{
  /// <summary>
  /// Основной контроллер приложения для работы с домашней страницей и управления персонами
  /// </summary>
  public class HomeController : Controller
  {
    /// <summary>
    /// Репозиторий для работы с данными персон
    /// </summary>
    private static readonly PersonRepository _repository = new PersonRepository();

    /// <summary>
    /// Главная страница приложения
    /// </summary>
    /// <returns>Представление с приветствием</returns>
    public ViewResult Index()
    {
      // Определяем приветствие в зависимости от времени суток
      int hour = DateTime.Now.Hour;
      ViewBag.Greeting = hour < 12 ? "Доброе утро" : "Добрый день";
      ViewData["Mes"] = "хорошего настроения";

      return View();
    }

    /// <summary>
    /// GET: Страница ввода данных о персоне
    /// </summary>
    /// <returns>Форма для ввода данных</returns>
    [HttpGet]
    public ViewResult InputData()
    {
      return View();
    }

    /// <summary>
    /// POST: Обработка данных о персоне из формы
    /// </summary>
    /// <param name="person">Данные персоны из формы</param>
    /// <returns>Страница приветствия с данными персоны</returns>
    [HttpPost]
    public ViewResult InputData(Person person)
    {
      // Валидация входящих данных
      if (person == null)
      {
        ModelState.AddModelError("", "Данные персоны не могут быть пустыми");
        return View();
      }

      if (string.IsNullOrWhiteSpace(person.FirstName))
      {
        ModelState.AddModelError(nameof(person.FirstName), "Имя обязательно для заполнения");
      }

      if (string.IsNullOrWhiteSpace(person.LastName))
      {
        ModelState.AddModelError(nameof(person.LastName), "Фамилия обязательна для заполнения");
      }

      // Если есть ошибки валидации, возвращаем форму с ошибками
      if (!ModelState.IsValid)
      {
        return View(person);
      }

      // Добавляем персону в репозиторий
      _repository.AddResponse(person);

      // Переходим к странице приветствия
      return View("Hello", person);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
      var person = _repository.GetPersonById(id);
      if (person == null)
        return NotFound();       // если нет в репозитории — 404

      return View(person);         // передаем Person в Edit.cshtml
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Person model)
    {
      if (!ModelState.IsValid)
        return View(model);       // ошибки валидации — вернуть форму

      bool updated = _repository.UpdatePerson(model);
      if (!updated)
        return NotFound();        // если вдруг не нашли — 404

      return RedirectToAction(nameof(OutputData));  // после успеха — к списку
    }


    /// <summary>
    /// Страница отображения списка всех персон
    /// </summary>
    /// <returns>Представление со списком персон</returns>
    public ViewResult OutputData()
    {
      ViewBag.Persons = _repository.GetAllResponses;
      ViewBag.Count = _repository.NumberOfPerson;
      return View("ListPerson");
    }
  }
}

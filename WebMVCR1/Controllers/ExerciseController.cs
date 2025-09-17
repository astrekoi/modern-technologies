using Microsoft.AspNetCore.Mvc;
using WebMVCR1.Models;

namespace WebMVCR1.Controllers
{
  public class ExerciseController : Controller
  {
    public IActionResult Index()
    {
      ViewBag.Title = "Все упражнения из руководства ASP.NET MVC";
      return View();
    }

    // Лабораторная работа 1
    public string Lab1Ex1()
    {
      return "Доброе утро! Это результат первого упражнения - простой контроллер возвращающий строку.";
    }

    public string Lab1Ex2(string name = "Гость")
    {
      int hour = DateTime.Now.Hour;
      string greeting = hour < 12 ? "Доброе утро" : "Добрый день";
      return $"{greeting}, {name}! Вы успешно передали параметр в контроллер.";
    }

    public string Lab1Ex3(string name = "Посетитель")
    {
      string modelGreeting = ModelClass.ModelHello();
      return $"{modelGreeting}, {name}! Приветствие сгенерировано в модели класса.";
    }

    // Лабораторная работа 2
    public ViewResult Lab2Ex1()
    {
      ViewBag.Title = "Упражнение 2.1 - Перечисления (enum)";
      ViewBag.Result = StudyCsharp.ExeEnum();
      return View("ExerciseResult");
    }

    public ViewResult Lab2Ex2()
    {
      ViewBag.Title = "Упражнение 2.2 - Структуры (struct)";
      ViewBag.Result = StudyCsharp.ExeStruct();
      return View("ExerciseResult");
    }

    public ViewResult Lab2Ex3(int experience = 5)
    {
      ViewBag.Title = "Упражнение 2.3 - Условные конструкции";
      string status = StudyCsharp.SetStatus(experience);
      string description = StudyCsharp.ExeSwitch(status);
      ViewBag.Result = $"<div><h4>Опыт: {experience} лет</h4><p>Статус: {status}</p><p>Описание: {description}</p></div>";
      return View("ExerciseResult");
    }

    public ViewResult Lab2Ex4(double start = 0, double end = 5)
    {
      ViewBag.Title = "Упражнение 2.4 - Циклы";
      ViewBag.Result = StudyCsharp.GetFunction(start, end);
      return View("ExerciseResult");
    }

    public ViewResult Lab2Ex5(int number = 10)
    {
      ViewBag.Title = "Упражнение 2.5 - Методы с out параметрами";
      bool success = StudyCsharp.Factorial(number, out long result);
      ViewBag.Result = success ?
          $"<div><h4>Факториал {number} = {result:N0}</h4></div>" :
          $"<div><h4 style='color:red'>Переполнение при вычислении факториала {number}!</h4></div>";
      return View("ExerciseResult");
    }

    // Лабораторная работа 3
    public ViewResult Lab3Ex1()
    {
      ViewBag.Title = "Упражнение 3.1 - Создание классов";
      var triangle = new Triangle(3, 4, 5);
      ViewBag.Result = $"<div><h4>Создание треугольника:</h4><p>{triangle}</p></div>";
      return View("ExerciseResult");
    }

    public ViewResult Lab3Ex2()
    {
      ViewBag.Title = "Упражнение 3.2 - Полиморфизм";
      ViewBag.Result = StudyCsharp.ExePolymorphism();
      return View("ExerciseResult");
    }

    public ViewResult Lab3Ex3()
    {
      ViewBag.Title = "Упражнение 3.3 - Коллекции окружностей";
      ViewBag.Result = StudyCsharp.ExeCircleCollection();
      return View("ExerciseResult");
    }

    public ViewResult Lab3Ex4()
    {
      ViewBag.Title = "Упражнение 3.4 - Коллекции треугольников";
      ViewBag.Result = StudyCsharp.ExeTriangleCollection();
      return View("ExerciseResult");
    }

    public ViewResult AllCSharpFeatures()
    {
      ViewBag.Title = "Все возможности C#";
      ViewBag.Result = StudyCsharp.GetAllFeatures();
      return View("ExerciseResult");
    }
  }
}

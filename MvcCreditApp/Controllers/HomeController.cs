using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCreditApp.Data;
using MvcCreditApp.Models;
using System.Diagnostics;

namespace MvcCreditApp.Controllers
{
  public class HomeController : Controller
  {
    private readonly CreditContext db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, CreditContext context)
    {
      _logger = logger;
      db = context;
    }

    public IActionResult Index()
    {
      var allCredits = db.Credits.ToList();
      ViewBag.Credits = allCredits;
      return View();
    }

    public IActionResult Privacy()
    {
      return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private void GiveCredits()
    {
      var allCredits = db.Credits.ToList();
      ViewBag.Credits = allCredits;
    }

    [HttpGet]
    public ActionResult CreateBid()
    {
      try
      {
        GiveCredits();
        ViewBag.Bids = db.Bids.ToList();
        return View();
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ошибка при загрузке страницы создания заявки");
        ViewBag.Credits = new List<Credit>();
        ViewBag.Bids = new List<Bid>();
        return View();
      }
    }

    [Authorize]
    [HttpPost]
    public string CreateBid(Bid newBid)
    {
      try
      {
        if (ModelState.IsValid)
        {
          newBid.bidDate = DateTime.Now;
          db.Bids.Add(newBid);
          db.SaveChanges();
          return $"Спасибо, {newBid.Name}, за выбор нашего банка. Ваша заявка будет рассмотрена в течение 10 дней.";
        }
        else
        {
          return "Пожалуйста, заполните все обязательные поля корректно.";
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ошибка при создании заявки");
        return "Произошла ошибка при отправке заявки. Попробуйте еще раз.";
      }
    }

    public ActionResult BidSearch(string name)
    {
      try
      {
        if (string.IsNullOrEmpty(name))
        {
          return Content("Введите название кредита для поиска");
        }

        var allBids = db.Bids.Where(a => a.CreditHead.Contains(name)).ToList();
        if (allBids.Count == 0)
        {
          return Content("Заявки по кредиту " + name + " не найдены");
        }
        return PartialView(allBids);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ошибка при поиске заявок");
        return Content("Произошла ошибка при поиске");
      }
    }
  }
}

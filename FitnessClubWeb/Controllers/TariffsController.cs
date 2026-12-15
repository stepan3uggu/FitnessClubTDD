using System.Text.Json;
using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class TariffsController : Controller
{
    private readonly FitnessClubRepository _repo;

    public TariffsController(FitnessClubRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index()
    {
        var standard = _repo.GetServices()
            .Where(s => !s.Name.StartsWith("Уникальный"))
            .ToList();

        var jsonDto = standard.Select(s => new
        {
            name = s.Name,
            price = s.BasePrice,
            days = s.DurationDays,
            visits = s.VisitsIncluded,
            workoutIds = s.IncludedWorkouts.Select(w => w.Id).OrderBy(x => x).ToList()
        });

        var vm = new TariffsViewModel
        {
            StandardServices = standard,
            AllWorkouts = _repo.GetWorkoutTypes(),
            StandardServicesJson = JsonSerializer.Serialize(jsonDto),
            CurrentUser = GetCurrentUser()
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Buy(int serviceId)
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (!id.HasValue) return RedirectToAction("Auth", "Account");

        try
        {
            _repo.SellMembership(id.Value, serviceId);
            TempData["Message"] = "Абонемент успешно оформлен! Он доступен в вашем личном кабинете.";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult BuyCustom(List<int> selectedWorkoutIds, int durationDays, int visitsIncluded)
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (!id.HasValue) return RedirectToAction("Auth", "Account");

        try
        {
            var res = _repo.SellCustomOrMatchedMembership(id.Value, selectedWorkoutIds, durationDays, visitsIncluded);
            TempData["Message"] = res.IsExisting
                ? $"Подобрался базовый тариф «{res.TariffName}» ({res.Price:N0} ₽) и успешно оформлен!"
                : $"Оформлен индивидуальный абонемент «{res.TariffName}» ({res.Price:N0} ₽)!";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult CreateBaseTariff(string name, int durationDays, int visitsIncluded, List<int> selectedWorkoutIds)
    {
        if (GetCurrentUser() is not AdministratorUser)
        {
            TempData["Message"] = "Создавать базовые тарифы может только администратор.";
            return RedirectToAction("Index");
        }

        try
        {
            var created = _repo.CreateBaseTariff(name, durationDays, visitsIncluded, selectedWorkoutIds);
            TempData["Message"] = $"Базовый тариф «{created.Name}» создан! Стоимость со скидкой 10%: {created.BasePrice:N0} ₽.";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteBaseTariff(int serviceId)
    {
        if (GetCurrentUser() is not AdministratorUser)
        {
            TempData["Message"] = "Удалять базовые тарифы может только администратор.";
            return RedirectToAction("Index");
        }

        try
        {
            _repo.DeleteBaseTariff(serviceId);
            TempData["Message"] = "Базовый тариф удален из прайс-листа.";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    private UserAccount? GetCurrentUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        return id.HasValue ? _repo.GetUserById(id.Value) : null;
    }
}
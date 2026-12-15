using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class CabinetController : Controller
{
    private readonly FitnessClubRepository _repo;

    public CabinetController(FitnessClubRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index()
    {
        var user = GetCurrentUser();
        if (user == null)
            return RedirectToAction("Auth", "Account");

        return View(new CabinetViewModel { CurrentUser = user, Repo = _repo });
    }

    [HttpPost]
    public IActionResult ToggleFreeze(int membershipId)
    {
        Execute(() =>
        {
            _repo.ToggleFreeze(membershipId);
            TempData["Message"] = "Статус заморозки абонемента изменен.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult CancelBooking(int sessionId, int seatNumber)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            Execute(() =>
            {
                _repo.CancelSeatBooking(sessionId, seatNumber, user);
                TempData["Message"] = $"Запись на место №{seatNumber} отменена.";
            });
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult MarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        Execute(() =>
        {
            _repo.MarkAttendance(sessionId, seatNumber, isPresent);
            TempData["Message"] = isPresent
                ? $"Место №{seatNumber}: присутствие подтверждено, 1 занятие списано."
                : $"Место №{seatNumber}: проставлена неявка.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminSellCustom(int clientId, List<int> selectedWorkoutIds, int durationDays, int visitsIncluded)
    {
        Execute(() =>
        {
            var res = _repo.SellCustomOrMatchedMembership(clientId, selectedWorkoutIds, durationDays, visitsIncluded);
            TempData["Message"] = res.IsExisting
                ? $"Клиенту оформлен базовый тариф «{res.TariffName}» ({res.Price:N0} ₽)."
                : $"Клиенту оформлен «{res.TariffName}» ({res.Price:N0} ₽).";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminDeleteBaseTariff(int serviceId)
    {
        Execute(() =>
        {
            _repo.DeleteBaseTariff(serviceId);
            TempData["Message"] = "Базовый тариф удален из прайс-листа.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminFillWeekSchedule()
    {
        Execute(() =>
        {
            _repo.GenerateRealisticWeekSchedule();
            TempData["Message"] = "Недельное расписание сформировано с учетом специализации и графиков тренеров.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminExtendCustom(int membershipId, int extraMonths, int extraVisits)
    {
        Execute(() =>
        {
            _repo.ExtendMembershipCustom(membershipId, extraMonths, extraVisits);
            TempData["Message"] = $"Абонемент №{membershipId} обновлен (+{extraMonths} мес., +{extraVisits} посещений).";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminToggleBlock(int membershipId, string? blockReason)
    {
        Execute(() =>
        {
            _repo.ToggleBlockMembership(membershipId, blockReason);
            TempData["Message"] = $"Статус блокировки абонемента №{membershipId} обновлен.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminApproveReview(int reviewId)
    {
        Execute(() =>
        {
            _repo.ApproveReview(reviewId);
            TempData["Message"] = "Отзыв одобрен и опубликован на сайте.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminDeleteReview(int reviewId)
    {
        Execute(() =>
        {
            _repo.DeleteReview(reviewId);
            TempData["Message"] = "Отзыв отклонен и удален.";
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AdminAddHall(string name, string description, int rows, int seatsPerRow, string inventoryName, int inventoryQty)
    {
        Execute(() =>
        {
            _repo.AddHall(name, description, rows, seatsPerRow, inventoryName, inventoryQty);
            TempData["Message"] = $"Зал «{name}» добавлен в базу данных.";
        });
        return RedirectToAction("Index");
    }

    private UserAccount? GetCurrentUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        return id.HasValue ? _repo.GetUserById(id.Value) : null;
    }

    private void Execute(Action action)
    {
        try { action(); }
        catch (Exception ex) { TempData["Message"] = ex.Message; }
    }
}
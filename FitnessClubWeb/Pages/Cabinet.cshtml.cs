using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class CabinetModel : PageModel
{
    public FitnessClubRepository Repo { get; }
    public UserAccount? CurrentUser { get; private set; }

    [TempData]
    public string? Message { get; set; }

    public CabinetModel(FitnessClubRepository repo)
    {
        Repo = repo;
    }

    public IActionResult OnGet()
    {
        LoadUser();
        if (CurrentUser == null)
            return RedirectToPage("/Auth");

        return Page();
    }

    public IActionResult OnPostToggleFreeze(int membershipId)
    {
        Execute(() =>
        {
            Repo.ToggleFreeze(membershipId);
            Message = "Статус заморозки абонемента изменен.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostCancelBooking(int sessionId, int seatNumber)
    {
        LoadUser();
        if (CurrentUser != null)
        {
            Execute(() =>
            {
                Repo.CancelSeatBooking(sessionId, seatNumber, CurrentUser);
                Message = $"Запись на место №{seatNumber} отменена.";
            });
        }
        return RedirectToPage();
    }

    public IActionResult OnPostMarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        Execute(() =>
        {
            Repo.MarkAttendance(sessionId, seatNumber, isPresent);
            Message = isPresent
                ? $"Место №{seatNumber}: присутствие подтверждено, 1 занятие списано."
                : $"Место №{seatNumber}: проставлена неявка.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminSellCustom(int clientId, List<int> selectedWorkoutIds, int durationDays, int visitsIncluded)
    {
        Execute(() =>
        {
            var res = Repo.SellCustomOrMatchedMembership(clientId, selectedWorkoutIds, durationDays, visitsIncluded);
            Message = res.IsExisting
                ? $"Клиенту оформлен базовый тариф «{res.TariffName}» ({res.Price:N0} ₽)."
                : $"Клиенту оформлен «{res.TariffName}» ({res.Price:N0} ₽).";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminCreateBaseTariff(string name, decimal price, int durationDays, int visitsIncluded, List<int> selectedWorkoutIds)
    {
        Execute(() =>
        {
            Repo.CreateBaseTariff(name, price, durationDays, visitsIncluded, selectedWorkoutIds);
            Message = $"Базовый тариф «{name}» успешно добавлен в прайс-лист.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminDeleteBaseTariff(int serviceId)
    {
        Execute(() =>
        {
            Repo.DeleteBaseTariff(serviceId);
            Message = "Базовый тариф удален из прайс-листа.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminFillWeekSchedule()
    {
        Execute(() =>
        {
            Repo.GenerateRealisticWeekSchedule();
            Message = "Недельное расписание сформировано с учетом специализации и графиков тренеров.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminExtendCustom(int membershipId, int extraMonths, int extraVisits)
    {
        Execute(() =>
        {
            Repo.ExtendMembershipCustom(membershipId, extraMonths, extraVisits);
            Message = $"Абонемент №{membershipId} обновлен (+{extraMonths} мес., +{extraVisits} посещений).";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminToggleBlock(int membershipId, string? blockReason)
    {
        Execute(() =>
        {
            Repo.ToggleBlockMembership(membershipId, blockReason);
            Message = $"Статус блокировки абонемента №{membershipId} обновлен.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminApproveReview(int reviewId)
    {
        Execute(() =>
        {
            Repo.ApproveReview(reviewId);
            Message = "Отзыв одобрен и опубликован на сайте.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminDeleteReview(int reviewId)
    {
        Execute(() =>
        {
            Repo.DeleteReview(reviewId);
            Message = "Отзыв отклонен и удален.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminAddHall(string name, string description, int rows, int seatsPerRow, string inventoryName, int inventoryQty)
    {
        Execute(() =>
        {
            Repo.AddHall(name, description, rows, seatsPerRow, inventoryName, inventoryQty);
            Message = $"Зал «{name}» добавлен в базу данных.";
        });
        return RedirectToPage();
    }

    private void LoadUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue)
            CurrentUser = Repo.GetUserById(id.Value);
    }

    private void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }
    }
}
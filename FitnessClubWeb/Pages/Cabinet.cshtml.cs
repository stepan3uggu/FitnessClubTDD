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

    [TempData]
    public bool IsError { get; set; }

    public CabinetModel(FitnessClubRepository repo)
    {
        Repo = repo;
    }

    public IActionResult OnGet()
    {
        LoadUser();
        if (CurrentUser == null)
            return RedirectToPage("/Index");

        return Page();
    }

    // --- Действия КЛИЕНТА ---
    public IActionResult OnPostBuyMyMembership(int serviceId)
    {
        LoadUser();
        if (CurrentUser is ClientUser client)
        {
            Execute(() =>
            {
                Repo.SellMembership(client.Id, serviceId);
                Message = "Новый абонемент успешно оформлен на выбранную услугу.";
            });
        }
        return RedirectToPage();
    }

    public IActionResult OnPostToggleFreeze(int membershipId)
    {
        Execute(() =>
        {
            var m = Repo.Memberships.First(x => x.Id == membershipId);
            m.IsFrozen = !m.IsFrozen;
            Message = m.IsFrozen ? "Абонемент заморожен." : "Абонемент разморожен.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostLeaveReview(int sessionId, int rating, string comment)
    {
        LoadUser();
        if (CurrentUser != null)
        {
            Execute(() =>
            {
                Repo.AddReview(CurrentUser.Id, sessionId, rating, comment);
                Message = "Спасибо! Ваш отзыв о тренировке опубликован.";
            });
        }
        return RedirectToPage();
    }

    // --- Действия ТРЕНЕРА ---
    public IActionResult OnPostMarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        Execute(() =>
        {
            Repo.MarkAttendance(sessionId, seatNumber, isPresent);
            Message = isPresent
                ? $"Место №{seatNumber}: присутствие подтверждено, 1 занятие списано с абонемента."
                : $"Место №{seatNumber}: проставлена неявка.";
        });
        return RedirectToPage();
    }

    // --- Действия АДМИНИСТРАТОРА ---
    public IActionResult OnPostAdminSellMembership(int clientId, int serviceId)
    {
        Execute(() =>
        {
            Repo.SellMembership(clientId, serviceId);
            Message = "Абонемент оформлен клиенту.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminExtendMembership(int membershipId)
    {
        Execute(() =>
        {
            var m = Repo.Memberships.First(x => x.Id == membershipId);
            m.Extend(1, m.Service.VisitsIncluded);
            Message = $"Абонемент №{m.Id} продлен на 1 месяц (+{m.Service.VisitsIncluded} занятий).";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminAddHall(string name, int rows, int seatsPerRow, string inventoryName, int inventoryQty)
    {
        Execute(() =>
        {
            Repo.AddHall(name, rows, seatsPerRow, inventoryName, inventoryQty);
            Message = $"Зал «{name}» добавлен в справочник.";
        });
        return RedirectToPage();
    }

    public IActionResult OnPostAdminAddSession(int workoutId, int trainerId, int hallId, DateTime startTime)
    {
        Execute(() =>
        {
            Repo.AddSession(workoutId, trainerId, hallId, startTime);
            Message = "Новый сеанс добавлен в расписание.";
        });
        return RedirectToPage();
    }

    private void LoadUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue)
        {
            CurrentUser = Repo.Users.FirstOrDefault(u => u.Id == id.Value);
        }
    }

    private void Execute(Action action)
    {
        try
        {
            action();
            IsError = false;
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            IsError = true;
        }
    }
}
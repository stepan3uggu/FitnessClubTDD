using System.Text.Json;
using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class TariffsModel : PageModel
{
    private readonly FitnessClubRepository _repo;
    public List<ServiceTariff> StandardServices { get; private set; } = new();
    public List<WorkoutType> AllWorkouts { get; private set; } = new();
    public UserAccount? CurrentUser { get; private set; }
    public string StandardServicesJson { get; private set; } = "[]";

    [TempData]
    public string? Message { get; set; }

    public TariffsModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet()
    {
        AllWorkouts = _repo.GetWorkoutTypes();
        StandardServices = _repo.GetServices().Where(s => !s.Name.StartsWith("Уникальный")).ToList();

        var dto = StandardServices.Select(s => new
        {
            name = s.Name,
            price = s.BasePrice,
            days = s.DurationDays,
            visits = s.VisitsIncluded,
            workoutIds = s.IncludedWorkouts.Select(w => w.Id).OrderBy(x => x).ToList()
        });
        StandardServicesJson = JsonSerializer.Serialize(dto);

        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue) CurrentUser = _repo.GetUserById(id.Value);
    }

    public IActionResult OnPostBuy(int serviceId)
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (!id.HasValue) return RedirectToPage("/Auth");

        var user = _repo.GetUserById(id.Value);
        if (user is not ClientUser)
        {
            Message = "Оформлять абонементы могут только клиенты клуба.";
            return RedirectToPage();
        }

        _repo.SellMembership(user.Id, serviceId);
        Message = "Стандартный абонемент успешно оформлен!";
        return RedirectToPage("/Cabinet");
    }

    public IActionResult OnPostBuyCustom(List<int> selectedWorkoutIds, int durationDays, int visitsIncluded)
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (!id.HasValue) return RedirectToPage("/Auth");

        var user = _repo.GetUserById(id.Value);
        if (user is not ClientUser)
        {
            Message = "Оформлять абонементы могут только клиенты клуба.";
            return RedirectToPage();
        }

        try
        {
            var result = _repo.SellCustomOrMatchedMembership(user.Id, selectedWorkoutIds, durationDays, visitsIncluded);
            Message = result.IsExisting
                ? $"Выбранная конфигурация совпала с тарифом клуба «{result.TariffName}» ({result.Price:N0} ₽). Абонемент оформлен!"
                : $"Создан и оформлен «{result.TariffName}» стоимостью {result.Price:N0} ₽!";
            return RedirectToPage("/Cabinet");
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            return RedirectToPage();
        }
    }
}